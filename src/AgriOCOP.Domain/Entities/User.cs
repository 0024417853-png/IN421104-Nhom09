using AgriOCOP.Domain.Enums;
namespace AgriOCOP.Domain.Entities;
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public string Region { get; set; } = "MienNam"; // MienBac, MienTrung, MienNam
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}