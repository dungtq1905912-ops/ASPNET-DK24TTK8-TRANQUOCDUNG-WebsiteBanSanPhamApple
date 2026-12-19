using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace OrchardTech.Models.ViewModels
{
    public class CheckoutVM
    {
        // Thông tin KH
        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(150, ErrorMessage = "Họ tên dài tối đa 150 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [StringLength(20, ErrorMessage = "Số điện thoại dài tối đa 20 ký tự.")]
        [Display(Name = "Số điện thoại")]
        public string DienThoai { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [StringLength(250, ErrorMessage = "Địa chỉ dài tối đa 250 ký tự.")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string DiaChi { get; set; } = "";

        [Display(Name = "Ghi chú")]
        [StringLength(500, ErrorMessage = "Ghi chú dài tối đa 500 ký tự.")]
        public string? GhiChu { get; set; }

        [Required(ErrorMessage = "Chỉ hỗ trợ thanh toán khi nhận hàng.")]
        [RegularExpression("^COD$", ErrorMessage = "Chỉ hỗ trợ thanh toán khi nhận hàng.")]
        [Display(Name = "Phương thức thanh toán")]
        public string PhuongThucThanhToan { get; set; } = "COD";

        // Giỏ hàng
        public List<CartItemVM> Items { get; set; } = new();

        // Tổng tiền
        public decimal SubTotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Total { get; set; }
    }
}
