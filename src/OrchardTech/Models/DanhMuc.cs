using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrchardTech.Models
{
    [Table("DanhMuc")] // map đúng tên bảng trong SQL
    public class DanhMuc
    {
        [Key]
        public int DanhMucId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
        [StringLength(100, ErrorMessage = "Tên danh mục dài tối đa 100 ký tự.")]
        public string Ten { get; set; } = "";

   
        public int? DanhMucChaId { get; set; }
        [ForeignKey(nameof(DanhMucChaId))]
        public DanhMuc? DanhMucCha { get; set; }         

        public ICollection<DanhMuc> DanhMucCon { get; set; } = new List<DanhMuc>(); 

  
        public ICollection<SanPham>? SanPhams { get; set; }
    }
}
