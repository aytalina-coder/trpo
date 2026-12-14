namespace obuv.Models;

public static class UserSession
{
    public static int UserId { get; set; }
    public static string Login { get; set; } = string.Empty;
    public static string FullName { get; set; } = string.Empty;
    public static string RoleName { get; set; } = string.Empty;
    
    // Проверки ролей для интерфейса
    public static bool IsAdmin => RoleName == "Администратор";
    public static bool IsManager => RoleName == "Менеджер" || IsAdmin;
    public static bool IsAuthorized => RoleName != "Неавторизованный пользователь" && !string.IsNullOrEmpty(RoleName);
}