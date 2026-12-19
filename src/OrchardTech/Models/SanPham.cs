using System.ComponentModel.DataAnnotations;

namespace OrchardTech.Models
{
    public class SanPham
    {
        public int SanPhamId { get; set; }      // cột: SanPhamId
        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm dài tối đa 200 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string Ten { get; set; } = "";   // cột: Ten
        public string? MoTa { get; set; }       // cột: MoTa
        [Display(Name = "Giá bán")]
        public decimal GiaBan { get; set; }     // cột: GiaBan
        [StringLength(255, ErrorMessage = "Đường dẫn ảnh dài tối đa 255 ký tự.")]
        [Display(Name = "Đường dẫn ảnh")]
        public string? HinhAnh { get; set; }    // cột: HinhAnh (ví dụ: /imgs/iphone/iphone17.png)
        [Display(Name = "Danh mục")]
        public int DanhMucId { get; set; }      // cột: DanhMucId
        public DanhMuc? DanhMuc { get; set; }
        public bool NoiBat { get; set; }        // cột: NoiBat
        public DateTime NgayTao { get; set; }   // cột: NgayTao
    }
}
