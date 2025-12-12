using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace baitapbuoi6.Models
{
    [Table("SinhVien")]
    public partial class SinhVien
    {
        [Key]
        [StringLength(10)]
        public string MSSV { get; set; } // Khớp varchar(10)

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } // Khớp nvarchar(100)

        [StringLength(50)]
        public string Khoa { get; set; } // Khớp nvarchar(50)

        // Đổi tên thành DiemTrungBinh để khớp với hình ảnh SQL bạn gửi
        public decimal? DiemTrungBinh { get; set; }
    }
}