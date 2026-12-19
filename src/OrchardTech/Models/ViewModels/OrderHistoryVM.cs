namespace OrchardTech.Models.ViewModels;

public record OrderHistoryVM(IReadOnlyList<OrderSummaryVM> Orders, int Page, int TotalPages, int Total);

public record OrderSummaryVM(int Id, string MaDon, DateTime NgayTao, int TrangThai,
    decimal TongTien, int SoLuong, string? TenSanPham, string? HinhAnh);
