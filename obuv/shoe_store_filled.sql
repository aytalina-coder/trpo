CREATE DATABASE  IF NOT EXISTS `shoe_store` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `shoe_store`;
-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: shoe_store
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `category_id` int NOT NULL AUTO_INCREMENT,
  `category_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`category_id`),
  UNIQUE KEY `category_name` (`category_name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'Детская обувь'),(2,'Женская обувь'),(3,'Мужская обувь');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `manufacturers`
--

DROP TABLE IF EXISTS `manufacturers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `manufacturers` (
  `manufacturer_id` int NOT NULL AUTO_INCREMENT,
  `manufacturer_name` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`manufacturer_id`),
  UNIQUE KEY `manufacturer_name` (`manufacturer_name`)
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `manufacturers`
--

LOCK TABLES `manufacturers` WRITE;
/*!40000 ALTER TABLE `manufacturers` DISABLE KEYS */;
INSERT INTO `manufacturers` VALUES (12,'Азимут'),(10,'Барбари'),(11,'Берестов'),(8,'Весна'),(2,'Здоровый шаг'),(7,'Карапуз'),(16,'Кожевенные традиции'),(6,'Лапушка'),(5,'Маленький франт'),(1,'Малыш-Спорт'),(13,'Модный силуэт'),(9,'Северята'),(15,'Стиль и комфорт'),(14,'Твой комфорт'),(4,'Тёплые ножки'),(3,'Топ-Топ');
/*!40000 ALTER TABLE `manufacturers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_items`
--

DROP TABLE IF EXISTS `order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_items` (
  `order_item_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `variant_id` int NOT NULL,
  `quantity` int NOT NULL,
  `unit_price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`order_item_id`),
  KEY `fk_oi_order` (`order_id`),
  KEY `fk_oi_variant` (`variant_id`),
  CONSTRAINT `fk_oi_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_oi_variant` FOREIGN KEY (`variant_id`) REFERENCES `product_variants` (`variant_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=110 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_items`
--

LOCK TABLES `order_items` WRITE;
/*!40000 ALTER TABLE `order_items` DISABLE KEYS */;
INSERT INTO `order_items` VALUES (1,1,6,1,2190.00),(2,1,34,2,2790.00),(3,2,17,1,2490.00),(4,2,24,1,3490.00),(5,2,44,1,2390.00),(6,3,19,1,1990.00),(7,3,37,2,1690.00),(8,4,30,1,4290.00),(9,4,28,1,3190.00),(10,4,43,1,2390.00),(11,5,47,1,25000.00),(12,6,112,2,9567.00),(13,6,107,1,7890.00),(14,7,115,1,7130.00),(15,7,64,1,12340.00),(16,7,51,1,17000.00),(17,7,55,1,7500.00),(18,7,85,2,8765.00),(19,8,75,1,7550.00),(20,8,89,1,7795.00),(21,8,49,1,15000.00),(22,9,107,1,7890.00),(23,10,43,1,2390.00),(24,10,66,1,12340.00),(25,10,51,1,17000.00),(32,11,54,1,7500.00),(33,11,57,1,7500.00),(34,11,65,1,12340.00),(35,12,54,1,7500.00),(36,13,78,1,8565.00),(37,13,36,1,1690.00),(38,14,59,2,5600.00),(39,15,60,1,7130.00),(40,15,63,1,12340.00),(41,16,60,1,7130.00),(42,17,60,2,7130.00),(43,17,54,2,7500.00),(44,17,63,1,12340.00),(45,17,96,1,7890.00),(46,18,63,1,12340.00),(47,18,76,1,9450.00),(48,18,88,1,7795.00),(49,19,54,1,7500.00),(50,19,60,1,7130.00),(51,20,54,1,7500.00),(52,20,60,1,7130.00),(53,20,63,1,12340.00),(54,21,54,3,7500.00),(55,22,54,1,7500.00),(56,22,59,1,5600.00),(57,22,60,1,7130.00),(58,23,54,4,7500.00),(59,24,60,1,7130.00),(60,24,63,1,12340.00),(61,25,63,2,12340.00),(62,25,60,2,7130.00),(63,25,59,2,5600.00),(64,25,111,1,9567.00),(65,26,59,1,5600.00),(66,26,63,1,12340.00),(67,27,59,1,5600.00),(68,27,60,1,7130.00),(69,28,59,1,5600.00),(70,28,60,1,7130.00),(71,29,59,1,5600.00),(72,29,60,1,7130.00),(73,30,54,1,7500.00),(74,30,59,1,5600.00),(75,31,54,1,7500.00),(76,31,59,1,5600.00),(77,32,54,1,7500.00),(78,32,59,1,5600.00),(79,33,60,1,7130.00),(80,33,63,1,12340.00),(81,33,96,1,7890.00),(82,34,63,1,12340.00),(83,34,60,1,7130.00),(84,34,59,1,5600.00),(85,35,59,1,5600.00),(86,35,60,1,7130.00),(87,35,63,1,12340.00),(88,36,54,1,7500.00),(89,36,59,1,5600.00),(90,36,60,1,7130.00),(91,37,76,1,9450.00),(92,37,16,1,2490.00),(93,38,96,1,7890.00),(94,38,111,1,9567.00),(95,39,118,1,35000.00),(96,42,118,1,35000.00),(97,42,119,1,45000.00),(98,43,119,1,45000.00),(99,43,118,1,35000.00),(100,44,118,1,35000.00),(101,44,119,1,45000.00),(102,44,54,1,7500.00),(103,45,118,1,35000.00),(104,45,120,1,50000.00),(105,49,118,1,35000.00),(106,49,119,1,45000.00),(107,50,120,1,50000.00),(108,50,119,1,45000.00),(109,50,118,1,35000.00);
/*!40000 ALTER TABLE `order_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `order_id` int NOT NULL AUTO_INCREMENT,
  `order_number` int NOT NULL,
  `order_date` datetime NOT NULL,
  `user_id` int NOT NULL,
  PRIMARY KEY (`order_id`),
  UNIQUE KEY `order_number` (`order_number`),
  KEY `fk_order_user` (`user_id`),
  CONSTRAINT `fk_order_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,1,'2026-04-01 00:00:00',3),(2,2,'2026-04-02 00:00:00',5),(3,3,'2026-04-03 00:00:00',7),(4,4,'2026-04-03 00:00:00',9),(5,5,'2026-04-03 00:00:00',12),(6,6,'2026-05-04 00:00:00',14),(7,7,'2026-05-05 00:00:00',15),(8,8,'2026-05-07 00:00:00',17),(9,9,'2026-05-08 00:00:00',20),(10,10,'2026-05-08 00:00:00',17),(11,11,'2026-12-03 08:12:53',6),(12,12,'2026-12-03 08:13:55',6),(13,13,'2026-12-03 08:32:46',8),(14,14,'2026-12-03 08:58:10',8),(15,15,'2026-12-03 08:58:57',6),(16,16,'2026-12-03 08:59:55',5),(17,17,'2026-12-03 09:04:48',6),(18,18,'2026-12-03 09:05:34',6),(19,19,'2026-12-03 09:12:13',6),(20,20,'2026-12-03 09:13:41',6),(21,21,'2026-12-03 09:14:00',6),(22,22,'2026-12-03 09:17:18',6),(23,23,'2026-12-03 09:17:23',6),(24,24,'2026-12-10 13:01:47',5),(25,25,'2026-12-10 13:03:06',5),(26,26,'2026-12-10 13:04:10',5),(27,27,'2026-12-10 13:35:07',11),(28,28,'2026-12-10 13:35:25',11),(29,29,'2026-12-10 13:40:24',11),(30,30,'2026-12-10 13:43:11',11),(31,31,'2026-12-10 13:49:07',11),(32,32,'2026-12-10 15:17:18',8),(33,33,'2026-12-10 15:17:49',11),(34,34,'2026-12-10 15:25:31',11),(35,35,'2026-12-10 15:27:16',8),(36,36,'2026-12-10 17:26:35',11),(37,37,'2026-12-10 17:33:39',11),(38,38,'2026-12-13 19:59:31',21),(39,39,'2026-12-13 20:23:40',21),(42,40,'2026-12-13 20:59:41',21),(43,41,'2026-12-13 21:00:17',2),(44,42,'2026-12-13 21:00:35',3),(45,43,'2026-12-14 15:40:05',21),(49,44,'2026-12-14 15:40:57',2),(50,45,'2026-12-14 15:41:28',5);
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `product_variants`
--

DROP TABLE IF EXISTS `product_variants`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `product_variants` (
  `variant_id` int NOT NULL AUTO_INCREMENT,
  `product_id` int NOT NULL,
  `size` decimal(4,1) NOT NULL,
  `stock_qty` int NOT NULL DEFAULT '0',
  PRIMARY KEY (`variant_id`),
  UNIQUE KEY `uq_variant` (`product_id`,`size`),
  CONSTRAINT `fk_var_prod` FOREIGN KEY (`product_id`) REFERENCES `products` (`product_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=121 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `product_variants`
--

LOCK TABLES `product_variants` WRITE;
/*!40000 ALTER TABLE `product_variants` DISABLE KEYS */;
INSERT INTO `product_variants` VALUES (1,1,20.0,20),(2,1,21.0,20),(3,1,22.0,20),(4,1,23.0,20),(5,1,24.0,20),(6,1,25.0,20),(7,1,26.0,20),(8,1,27.0,20),(9,1,28.0,20),(10,1,29.0,20),(11,1,30.0,20),(12,1,31.0,20),(16,2,33.0,1),(17,2,34.0,1),(18,3,19.0,30),(19,3,20.0,30),(20,3,25.0,30),(21,3,26.0,30),(22,4,19.0,15),(23,4,20.0,15),(24,4,26.0,15),(25,4,30.0,15),(26,4,32.0,15),(27,5,21.0,5),(28,5,26.0,5),(29,6,27.0,4),(30,6,28.0,4),(31,6,29.0,4),(32,7,21.0,3),(33,7,22.0,3),(34,7,23.0,3),(35,7,24.0,3),(36,8,27.0,7),(37,8,28.0,7),(38,8,29.0,7),(39,8,30.0,7),(40,9,18.0,7),(41,9,19.0,7),(42,9,20.0,7),(43,9,21.0,7),(44,9,22.0,7),(45,9,23.0,7),(46,10,36.0,12),(47,10,37.0,12),(48,11,39.0,2),(49,11,40.0,2),(50,12,37.0,5),(51,12,39.0,5),(52,12,40.0,5),(53,12,41.0,5),(54,13,36.0,10),(55,13,37.0,10),(56,13,38.0,10),(57,13,39.0,10),(58,13,40.0,10),(59,14,35.0,3),(60,15,37.0,23),(61,15,39.0,23),(62,15,40.0,23),(63,16,36.0,25),(64,16,37.0,25),(65,16,38.0,25),(66,16,39.0,25),(67,16,40.0,25),(68,16,41.0,25),(69,17,36.0,2),(70,17,38.0,2),(71,17,39.0,2),(72,17,40.0,2),(73,18,35.0,9),(74,18,36.0,9),(75,18,39.0,9),(76,19,35.0,3),(77,19,36.0,3),(78,20,37.0,5),(79,20,37.5,5),(80,20,38.0,5),(81,20,38.5,5),(82,21,35.0,16),(83,21,36.0,16),(84,21,37.0,16),(85,21,38.0,16),(86,21,39.0,16),(87,21,40.0,16),(88,22,35.0,3),(89,22,38.0,3),(90,23,41.5,18),(91,23,42.0,18),(92,23,42.5,18),(93,23,43.0,18),(94,23,44.0,18),(95,23,45.0,18),(96,24,35.0,50),(97,24,36.0,50),(98,24,36.5,50),(99,24,37.0,50),(100,24,37.5,50),(101,24,38.0,50),(102,24,38.5,50),(103,24,39.0,50),(104,24,39.5,50),(105,24,40.0,50),(106,24,41.0,50),(107,24,42.0,50),(108,24,43.0,50),(109,24,44.0,50),(110,24,45.0,50),(111,25,41.0,1),(112,25,42.0,1),(113,25,44.0,1),(115,15,38.0,0),(118,49,45.0,5),(119,50,56.0,3),(120,51,36.0,13);
/*!40000 ALTER TABLE `product_variants` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `product_id` int NOT NULL AUTO_INCREMENT,
  `article` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `description` text COLLATE utf8mb4_unicode_ci,
  `composition` text COLLATE utf8mb4_unicode_ci,
  `image_path` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `category_id` int NOT NULL,
  `subcategory_id` int NOT NULL,
  `manufacturer_id` int NOT NULL,
  `price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`product_id`),
  UNIQUE KEY `article` (`article`),
  KEY `fk_prod_cat` (`category_id`),
  KEY `fk_prod_sub` (`subcategory_id`),
  KEY `fk_prod_man` (`manufacturer_id`),
  CONSTRAINT `fk_prod_cat` FOREIGN KEY (`category_id`) REFERENCES `categories` (`category_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_prod_man` FOREIGN KEY (`manufacturer_id`) REFERENCES `manufacturers` (`manufacturer_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_prod_sub` FOREIGN KEY (`subcategory_id`) REFERENCES `subcategories` (`subcategory_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,'IMG_KS_195217','Кроссовки детские «Звёздочка» экокожа','Кроссовки детские «Звёздочка» экокожа. Производитель: ООО «Малыш-Спорт», г. Смоленск','Верх — экокожа (полиуретан на хлопковой основе), подкладка — хлопок 100%, подошва — ПВХ','IMG_KS_195217.png',1,1,1,2190.00),(2,'IMG_KS_195213','Кроссовки детские «Гонщик» экокожа','Кроссовки детские «Гонщик» экокожа. Производитель: Фабрика «Топ-Топ», г. Киров','Верх — экокожа (микрофибра), подкладка — текстиль сетчатый (полиэстер), подошва — ТЭП','IMG_KS_195213.png',1,1,3,2490.00),(3,'IMG_KS_195222','Кроссовки детские «Радуга» экокожа перфорированная','Кроссовки детские «Радуга» экокожа перфорированная. Производитель: ИП Смирнова Л.В. (бренд «Лапушка»), г. Вологда','Верх — экокожа перфорированная, вставки — нейлон, стелька — ортопедическая с латексной подушкой, подошва — ЭВА','IMG_KS_195222.png',1,1,6,1990.00),(4,'IMG_KB_185501','Сапожки детские «Снежинка» зимние на меху','Сапожки детские «Снежинка» зимние на меху. Производитель: ООО «Тёплые ножки», г. Новосибирск','Верх — экокожа морозостойкая, утеплитель — искусственный мех, подкладка — флис, подошва — ТЭП','IMG_KB_185501.png',1,2,4,3490.00),(5,'IMG_KB_164816','Сапожки детские «Медвежонок» демисезонные непромокаемые','Сапожки детские «Медвежонок» демисезонные непромокаемые. Производитель: Компания «Северята», г. Архангельск','Верх — плащёвая ткань (полиэстер 100%), отделка — экокожа, подкладка — микрофибра, мембрана — AirTex, подошва — резина','IMG_KB_164816.png',1,2,9,3190.00),(6,'IMG_KB_164811','Сапожки детские «Принцесса» кожаные','Сапожки детские «Принцесса» кожаные. Производитель: Мастерская «Весна», г. Тула','Верх — натуральная кожа (КРС), подкладка — шерсть (70%), байка (30%), стелька — войлочная, подошва — полиуретан','IMG_KB_164811.png',1,2,8,4290.00),(7,'IMG_KSd_195207','Сандалии детские «Пчёлка» ортопедические летние','Сандалии детские «Пчёлка» ортопедические летние. Производитель: ООО «Здоровый шаг», г. Воронеж','Верх — нубук натуральный, подкладка — кожа растительного дубления, стелька — анатомическая, подошва — каучук','IMG_KSd_195207.png',1,3,2,2790.00),(8,'IMG_KSd_185508','Сандалии детские «Морячок» текстильные с фиксатором','Сандалии детские «Морячок» текстильные с фиксатором. Производитель: ИП Кузнецов А.Д. (бренд «Карапуз»), г. Краснодар','Верх — джинсовая ткань (хлопок 100%), окантовка — искусственная кожа, подкладка — хлопок, подошва — ЭВА','IMG_KSd_185508.png',1,3,7,1690.00),(9,'IMG_KSho_185512','Туфли детские «Бантик» лаковые праздничные','Туфли детские «Бантик» лаковые праздничные. Производитель: Дом обуви «Маленький франт», г. Москва','Верх — искусственная лаковая кожа (ПВХ), подкладка — кожа искусственная, стелька — анатомическая, подошва — полиуретан','IMG_KSho_185512.png',1,4,5,2390.00),(10,'IMG_WB_170905','Сапоги зимние натуральная кожа','Сапоги женские зимние, нескользящая подошва, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск','Верх — натуральная кожа, подкладка — евромех, натуральный мех, подошва — резина','IMG_WB_170905.png',2,5,10,25000.00),(11,'IMG_WB_170859','Сапоги осенние натуральная кожа','Сапоги женские демисезонные из натуральной кожи. Производитель: Дом обуви «Барбари», г. Новороссийск','Верх — натуральная кожа, подкладка — текстильный утеплитель, стелька — текстиль, подошва — ТПР','IMG_WB_170859.png',2,5,10,15000.00),(12,'IMG_WB_170906','Сапоги трубы демисезонные замшевые','Сапоги женские демисезонные замшевые. Производитель: ОАО «Твой комфорт», г. Ярославль','Верх — натуральная замша, стелька — байка, подошва — резина','IMG_WB_170906.png',2,5,14,17000.00),(13,'IMG_WSd_174332','Босоножки «Песчаный берег» коричневые','Кожаная модель с открытым носком, боковой пряжкой и закрытым каблуком. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург','Верх — 100% козья кожа, подкладка — 100% кожа, подошва — 100% кожа','IMG_WSd_174332.png',2,6,15,7500.00),(14,'IMG_WSd_185156','ножки «Черный кофе» со скульптурным каблуком','Открытый носок и ремешок со сборной пряжкой. Производитель: ЗАО «Кожевенные традиции», г. Вятка','Верх — кожа, подкладка — кожа, подошва — резина','IMG_WSd_185156.png',2,6,16,5600.00),(15,'IMG_WSd_185551','Босоножки женские «Летний бриз»','Босоножки женские кожаные белые. Производитель: ООО «Модный силуэт», г. Кострома','Верх — натуральная кожа, подкладка — натуральная кожа, подошва — кожа','IMG_WSd_185551.png',2,6,13,7130.00),(16,'IMG_WSho_174409','Демисезонные туфли натуральная кожа','Комфортные лаконичные лодочки. Производитель: ООО «Модный силуэт», г. Кострома','Верх — натуральная овечья кожа, подкладка и стелька — натуральная овечья кожа, подошва — резина','IMG_WSho_174409.png',2,7,13,12340.00),(17,'IMG_WSho_185202','Туфли женские натуральная кожа с металлическими вставками','Стильные туфли для весеннего и летнего сезона. Производитель: ЗАО «Кожевенные традиции», г. Вятка','Верх — натуральная телячья кожа, металлическая пряжка, подкладка и стелька — овечья кожа, подошва — резина','IMG_WSho_185202.png',2,7,16,7757.00),(18,'IMG_WSho_185545','Туфли классические лодочки натуральная кожа','Модель из натуральной кожи, классический острый носок и изящная шпилька. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург','Верх — натуральная кожа, подкладка и стелька — натуральная кожа, подошва — тунит','IMG_WSho_185545.png',2,7,15,7550.00),(19,'IMG_WS_174110','Кроссовки белые с оранжевым и красным','Многослойный верх из кожи и текстиля. Производитель: Фабрика «Топ-Топ», г. Киров','Верх — 70% кожа, 30% текстиль, подкладка — текстиль, подошва — резина','IMG_WS_174110.png',2,8,3,9450.00),(20,'IMG_WS_185528','Кроссовки летние кожаные','Уверенность на каждом шагу. Производитель: Фабрика «Топ-Топ», г. Киров','Верх — 87% кожа, 11% текстиль, 2% синтетика, подкладка — 100% текстиль, подошва — резина, пластик','IMG_WS_185528.png',2,8,3,8565.00),(21,'IMG_WS_185535','Кроссовки кожаные','Кроссовки женские из натуральной кожи. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург','Верх — натуральная кожа, подкладка — кожа, подошва — полиуретан','IMG_WS_185535.png',2,8,15,8765.00),(22,'IMG_WS_185538','Кроссовки «Стиль и комфорт»','Кроссовки женские из натуральной кожи и синтетических материалов. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург','Верх — 70% кожа, 20% полиамид, 10% полиуретан, подкладка — текстиль, подошва — ТПУ','IMG_WS_185538.png',2,8,15,7795.00),(23,'IMG_MS_185531','Кроссовки для бега «Драйв»','Сочетание стиля, комфорта и современных технологий. Производитель: Фабрика «Азимут», г. Санкт-Петербург','Верх — сетка, подкладка — текстиль, подошва — резина','IMG_MS_185531.png',3,9,12,6550.00),(24,'IMG_MS_185532','Кроссовки «Азимут Бег»','Универсальный выбор для повседневного использования. Производитель: Фабрика «Азимут», г. Санкт-Петербург','Верх — 6% кожа, 29% текстиль, 15% полимерные материалы, подкладка — 100% текстиль, подошва — полимерные материалы, резина','IMG_MS_185532.png',3,9,12,7890.00),(25,'IMG_MS_185533','Кроссовки','Кроссовки для мужчин. Производитель: Фабрика «Топ-Топ», г. Киров','Верх — 56% кожа, 29% текстиль, 15% полимерные материалы, подкладка — 100% текстиль, подошва — полимерные материалы, резина','IMG_MS_185533.png',3,9,3,9567.00),(26,'IMG_MSho_190514','Черные туфли в классическом стиле','Модель из натуральной кожи на резиновой подошве. Производитель: Дом обуви «Барбари», г. Новороссийск','Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — резина','IMG_MSho_190514.png',3,10,10,24569.00),(27,'IMG_MSho_190518','Туфли мужские светлые классика демисезонные','Туфли на низком каблуке кожаные. Производитель: Дом обуви «Берестов», г. Москва','Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — ТЭП','IMG_MSho_190518.png',3,10,11,10155.00),(28,'IMG_MSho_191612','Туфли из натуральной кожи','Модель из натуральной кожи на резиновой подошве. Производитель: Дом обуви «Берестов», г. Москва','Верх — натуральная кожа, подкладка — натуральная кожа, стелька — натуральная кожа, подошва — резина','IMG_MSho_191612.png',3,10,11,25625.00),(29,'IMG_MB_174349','Ботинки мужские демисезонные','Ботинки из натуральной кожи на шнурках. Производитель: Дом обуви «Барбари», г. Новороссийск','Верх — натуральная кожа, подкладка — текстиль, подошва — искусственный материал','IMG_MB_174349.png',3,11,10,21500.00),(30,'IMG_MB_191200','Ботинки черные из натуральной кожи','Баланс традиций и современности. Производитель: ЗАО «Кожевенные традиции», г. Вятка','Верх — натуральная кожа, подкладка — ворсин, стелька — ворсин, подошва — тунит','IMG_MB_191200.png',3,11,16,14567.00),(31,'IMG_MB_191205','Ботинки зимние классические','Натуральная кожа, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск','Верх — натуральная кожа, подкладка — натуральный мех, стелька — натуральный мех, подошва — ТЭП','IMG_MB_191205.png',3,11,10,15670.00),(49,'ART-60902','moon',NULL,NULL,'aa2f55c2-83c5-4111-b6f2-06a3f01c4d19.JPG',2,1,8,35000.00),(50,'ART-54466','qwetrr',NULL,NULL,'3f83fa57-1994-4cbb-9a78-bf2085f06ed6.JPG',1,1,9,45000.00),(51,'ART-60889','zakat',NULL,NULL,'7fe66634-5b88-4db3-8ab9-f42c20971f35.JPG',2,1,12,50000.00);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `role_name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `role_name` (`role_name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (3,'Авторизованный пользователь'),(1,'Администратор'),(2,'Менеджер');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `subcategories`
--

DROP TABLE IF EXISTS `subcategories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `subcategories` (
  `subcategory_id` int NOT NULL AUTO_INCREMENT,
  `category_id` int NOT NULL,
  `subcategory_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`subcategory_id`),
  UNIQUE KEY `uq_subcat` (`category_id`,`subcategory_name`),
  CONSTRAINT `fk_subcat_cat` FOREIGN KEY (`category_id`) REFERENCES `categories` (`category_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `subcategories`
--

LOCK TABLES `subcategories` WRITE;
/*!40000 ALTER TABLE `subcategories` DISABLE KEYS */;
INSERT INTO `subcategories` VALUES (3,1,'Босоножки'),(1,1,'Кроссовки'),(2,1,'Сапоги'),(4,1,'Туфли'),(6,2,'Босоножки'),(8,2,'Кроссовки'),(5,2,'Сапоги'),(7,2,'Туфли'),(11,3,'Ботинки'),(9,3,'Кроссовки'),(10,3,'Туфли');
/*!40000 ALTER TABLE `subcategories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `first_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `middle_name` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `login` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `role_id` int NOT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `login` (`login`),
  KEY `fk_users_role` (`role_id`),
  CONSTRAINT `fk_users_role` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=22 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Иванов','Иван','Сергеевич','isivanov',1),(2,'Петров','Пётр','Алексеевич','papetrov',2),(3,'Сидорова','Анна','Дмитриевна','asidorova',3),(4,'Кузнецова','Екатерина','Андреевна','ekuznetsova',2),(5,'Смирнов','Дмитрий','Владимирович','dsmirnov',3),(6,'Попов','Алексей','Николаевич','apopov',1),(7,'Васильева','Ольга','Игоревна','ovasileva',3),(8,'Соколов','Павел','Викторович','psokolov',2),(9,'Михайлова','Татьяна','Юрьевна','tmikhailova',3),(10,'Новикова','Наталья','Сергеевна','nnovikova',2),(11,'Фёдоров','Андрей','Максимович','afedorov',1),(12,'Морозов','Сергей','Павлович','smorozov',3),(13,'Волкова','Юлия','Александровна','jvolkova',2),(14,'Алексеев','Артём','Евгеньевич','aalekseev',3),(15,'Лебедева','Ирина','Владимировна','ilebedeva',3),(16,'Егоров','Никита','Денисович','negorov',2),(17,'Павлова','Елена','Петровна','epavlova',3),(18,'Козлов','Роман','Олегович','rkozlov',1),(19,'Степанова','Виктория','Романовна','vstepanova',2),(20,'Николаев','Владимир','Иванович','vnikolaev',3),(21,'Адамова','Айталина','Ариановна','ayta',1);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'shoe_store'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-14 16:09:49
