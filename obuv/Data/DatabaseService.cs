using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using obuv.Models;

namespace obuv.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // 1. Авторизация
    public async Task<bool> LoginAsync(string login)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        
        var sql = @"SELECT u.user_id, u.last_name, u.first_name, u.middle_name, r.role_name 
                    FROM users u 
                    JOIN roles r ON u.role_id = r.role_id 
                    WHERE u.login = @login";
                    
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);
        
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            UserSession.UserId = reader.GetInt32(0);
            UserSession.FullName = $"{reader.GetString(1)} {reader.GetString(2)} {reader.GetString(3)}";
            UserSession.RoleName = reader.GetString(4);
            UserSession.Login = login;
            return true;
        }
        return false;
    }

    // 2. Получение каталога
    public async Task<List<ProductDisplay>> GetProductsAsync()
    {
        var list = new List<ProductDisplay>();
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        var sql = @"SELECT 
                        p.product_id, 
                        MIN(v.variant_id) as first_variant_id,
                        p.name, 
                        m.manufacturer_name, 
                        c.category_name, 
                        p.price, 
                        IFNULL(GROUP_CONCAT(v.size ORDER BY v.size SEPARATOR ', '), 'Нет размеров') as sizes_list,
                        IFNULL(SUM(v.stock_qty), 0) as total_stock,
                        p.image_path
                    FROM products p
                    LEFT JOIN product_variants v ON p.product_id = v.product_id
                    LEFT JOIN categories c ON p.category_id = c.category_id
                    LEFT JOIN manufacturers m ON p.manufacturer_id = m.manufacturer_id
                    GROUP BY p.product_id, p.name, m.manufacturer_name, c.category_name, p.price, p.image_path
                    ORDER BY p.name";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            list.Add(new ProductDisplay
            {
                ProductId = reader.GetInt32(0),
                VariantId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                Name = reader.GetString(2),
                Manufacturer = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Category = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Price = reader.GetDecimal(5),
                SizesDisplay = reader.GetString(6),
                StockQty = reader.GetInt32(7),
                ImagePath = reader.IsDBNull(8) ? "" : reader.GetString(8)
            });
        }
        return list;
    }

    // 3. Получить размер и остаток конкретного товара (для редактирования)
    public async Task<(decimal size, int stock)> GetProductVariantAsync(int productId)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT size, stock_qty FROM product_variants WHERE product_id = @id LIMIT 1";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", productId);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return (reader.GetDecimal(0), reader.GetInt32(1));
        }
        return (40.0m, 0);
    }

    // 4. Сохранение заказа
    public async Task SaveOrderAsync(List<CartItem> cart)
    {
        if (cart.Count == 0) return;

        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        try
        {
            var maxOrderSql = "SELECT COALESCE(MAX(order_number), 0) + 1 FROM orders";
            await using var cmdMax = new MySqlCommand(maxOrderSql, conn, transaction);
            int newOrderNumber = Convert.ToInt32(await cmdMax.ExecuteScalarAsync());

            var insertOrderSql = @"INSERT INTO orders (order_number, order_date, user_id) 
                                   VALUES (@num, @date, @userId);
                                   SELECT LAST_INSERT_ID();";
            
            await using var cmdOrder = new MySqlCommand(insertOrderSql, conn, transaction);
            cmdOrder.Parameters.AddWithValue("@num", newOrderNumber);
            cmdOrder.Parameters.AddWithValue("@date", DateTime.Now);
            cmdOrder.Parameters.AddWithValue("@userId", UserSession.UserId);
            
            int orderId = Convert.ToInt32(await cmdOrder.ExecuteScalarAsync());

            foreach (var item in cart)
            {
                var insertItemSql = @"INSERT INTO order_items (order_id, variant_id, quantity, unit_price) 
                                      VALUES (@orderId, @variantId, @qty, @price)";
                await using var cmdItem = new MySqlCommand(insertItemSql, conn, transaction);
                cmdItem.Parameters.AddWithValue("@orderId", orderId);
                cmdItem.Parameters.AddWithValue("@variantId", item.VariantId);
                cmdItem.Parameters.AddWithValue("@qty", item.Quantity);
                cmdItem.Parameters.AddWithValue("@price", item.Price);
                await cmdItem.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new Exception($"ОШИБКА ПРИ СОХРАНЕНИИ ЗАКАЗА: {ex.Message}");
        }
    }

    // 5. Получение списка заказов (С ФИЛЬТРАЦИЕЙ ПО РОЛЯМ)
    public async Task<List<OrderDisplay>> GetOrdersAsync()
    {
        var list = new List<OrderDisplay>();
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        var sql = @"SELECT o.order_id, o.order_date, CONCAT(u.last_name, ' ', u.first_name, ' ', u.middle_name) AS client_name,
                           IFNULL((SELECT SUM(oi.quantity * oi.unit_price) FROM order_items oi WHERE oi.order_id = o.order_id), 0) AS total_sum
                    FROM orders o
                    JOIN users u ON o.user_id = u.user_id";

        // Если роль НЕ Админ (1) и НЕ Менеджер (2), фильтруем по user_id
        bool isStaff = UserSession.RoleName == "Администратор" || UserSession.RoleName == "Менеджер";
        
        if (!isStaff && UserSession.UserId != 0) // Обычный клиент видит только свои
        {
            sql += " WHERE o.user_id = @userId";
        }
        else if (UserSession.UserId == 0) // Гость не видит заказы
        {
            return list; 
        }

        sql += " ORDER BY o.order_date DESC";

        await using var cmd = new MySqlCommand(sql, conn);
        
        if (!isStaff && UserSession.UserId != 0)
        {
            cmd.Parameters.AddWithValue("@userId", UserSession.UserId);
        }

        await using var reader = await cmd.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            list.Add(new OrderDisplay
            {
                OrderId = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                ClientName = reader.GetString(2),
                TotalSum = reader.GetDecimal(3)
            });
        }
        return list;
    }

    // 6. Получить категории и производителей
    public async Task<List<string>> GetCategoriesAsync()
    {
        var list = new List<string>();
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT category_name FROM categories";
        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(reader.GetString(0));
        return list;
    }

    public async Task<List<string>> GetManufacturersAsync()
    {
        var list = new List<string>();
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT manufacturer_name FROM manufacturers";
        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(reader.GetString(0));
        return list;
    }

    // 7. СОХРАНЕНИЕ ТОВАРА (Добавление и Редактирование с обновлением размеров)
    public async Task SaveProductAsync(ProductDisplay product, bool isEdit, decimal size = 40.0m, int stock = 10)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        // Ищем ID категории и производителя
        int catId = 1; 
        int manId = 1;

        if (!string.IsNullOrEmpty(product.Category))
        {
            var sqlCat = "SELECT category_id FROM categories WHERE category_name = @name LIMIT 1";
            await using var cmdCat = new MySqlCommand(sqlCat, conn);
            cmdCat.Parameters.AddWithValue("@name", product.Category);
            var res = await cmdCat.ExecuteScalarAsync();
            if (res != null) catId = Convert.ToInt32(res);
        }

        if (!string.IsNullOrEmpty(product.Manufacturer))
        {
            var sqlMan = "SELECT manufacturer_id FROM manufacturers WHERE manufacturer_name = @name LIMIT 1";
            await using var cmdMan = new MySqlCommand(sqlMan, conn);
            cmdMan.Parameters.AddWithValue("@name", product.Manufacturer);
            var res = await cmdMan.ExecuteScalarAsync();
            if (res != null) manId = Convert.ToInt32(res);
        }

        if (!isEdit)
        {
            // --- ДОБАВЛЕНИЕ ---
            var random = new Random();
            string article = $"ART-{random.Next(10000, 99999)}";

            var sql = @"INSERT INTO products (name, price, category_id, manufacturer_id, subcategory_id, article, image_path) 
                        VALUES (@name, @price, @catId, @manId, 1, @article, @image)";
            
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@catId", catId);
            cmd.Parameters.AddWithValue("@manId", manId);
            cmd.Parameters.AddWithValue("@article", article);
            cmd.Parameters.AddWithValue("@image", product.ImagePath ?? "");
            
            await cmd.ExecuteNonQueryAsync();
            int newProductId = (int)cmd.LastInsertedId;

            // Добавляем размер
            var sqlVariant = @"INSERT INTO product_variants (product_id, size, stock_qty) 
                               VALUES (@pid, @size, @stock)";
            await using var cmdVar = new MySqlCommand(sqlVariant, conn);
            cmdVar.Parameters.AddWithValue("@pid", newProductId);
            cmdVar.Parameters.AddWithValue("@size", size);
            cmdVar.Parameters.AddWithValue("@stock", stock);
            await cmdVar.ExecuteNonQueryAsync();
        }
        else
        {
            // --- ОБНОВЛЕНИЕ ТОВАРА ---
            var sql = @"UPDATE products SET name = @name, price = @price, category_id = @catId, manufacturer_id = @manId, image_path = @image 
                        WHERE product_id = @id";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@catId", catId);
            cmd.Parameters.AddWithValue("@manId", manId);
            cmd.Parameters.AddWithValue("@image", product.ImagePath ?? "");
            cmd.Parameters.AddWithValue("@id", product.ProductId);
            await cmd.ExecuteNonQueryAsync();

            // --- ОБНОВЛЕНИЕ РАЗМЕРА И ОСТАТКА ---
            var checkVarSql = "SELECT variant_id FROM product_variants WHERE product_id = @pid LIMIT 1";
            await using var cmdCheck = new MySqlCommand(checkVarSql, conn);
            cmdCheck.Parameters.AddWithValue("@pid", product.ProductId);
            var varIdObj = await cmdCheck.ExecuteScalarAsync();

            if (varIdObj != null)
            {
                int varId = Convert.ToInt32(varIdObj);
                var updateVarSql = "UPDATE product_variants SET size = @size, stock_qty = @stock WHERE variant_id = @vid";
                await using var cmdVar = new MySqlCommand(updateVarSql, conn);
                cmdVar.Parameters.AddWithValue("@size", size);
                cmdVar.Parameters.AddWithValue("@stock", stock);
                cmdVar.Parameters.AddWithValue("@vid", varId);
                await cmdVar.ExecuteNonQueryAsync();
            }
            else
            {
                var insertVarSql = "INSERT INTO product_variants (product_id, size, stock_qty) VALUES (@pid, @size, @stock)";
                await using var cmdVar = new MySqlCommand(insertVarSql, conn);
                cmdVar.Parameters.AddWithValue("@pid", product.ProductId);
                cmdVar.Parameters.AddWithValue("@size", size);
                cmdVar.Parameters.AddWithValue("@stock", stock);
                await cmdVar.ExecuteNonQueryAsync();
            }
        }
    }

    // 8. Удаление товара
    public async Task DeleteProductAsync(int productId)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "DELETE FROM product_variants WHERE product_id = @id; DELETE FROM products WHERE product_id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", productId);
        await cmd.ExecuteNonQueryAsync();
    }
}