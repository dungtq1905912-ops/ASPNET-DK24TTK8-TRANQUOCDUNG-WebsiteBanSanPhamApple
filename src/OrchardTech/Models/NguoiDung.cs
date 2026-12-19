using System;
using System.ComponentModel.DataAnnotations;  

namespace OrchardTech.Models
{
    public class NguoiDung
    {
        [Key]                                 
        public int MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; } = null!;
        public string? HoTen { get; set; }
        public string? Email { get; init; }
        public string? ResetTokenHash { get; set; }
        public DateTime? ResetTokenExpiresAt { get; set; }
        public byte[] MatKhauHash { get; set; } = Array.Empty<byte>();
        public byte[] MatKhauSalt { get; set; } = Array.Empty<byte>();
        public string VaiTro { get; set; } = "KhachHang";
        [MaxLength(20)] public string? Sdt { get; set; }
        [MaxLength(250)] public string? DiaChi { get; set; }
        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    }
}
