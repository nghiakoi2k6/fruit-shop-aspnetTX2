namespace yt_ontapTX2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm.")]
        [DisplayName("Mã sản phẩm")]
        public int MaSP { get; set; }

        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự.")]
        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [DisplayName("Tên sản phẩm")]
        public string TenSP { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải là số nguyên không âm.")]
        [DisplayName("Số lượng")]

        public int? SoLuong { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập đơn giá.")]
        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Đơn giá phải là số không âm.")]
        [DisplayName("Đơn giá")]

        public decimal? DonGia { get; set; }

        [StringLength(50, ErrorMessage = "Tên tệp ảnh không hợp lệ.")]
        [DisplayName("Hình ảnh")]
        public string HinhAnh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn hãng sản xuất.")]
        [DisplayName("Hãng sản xuất")]
        public int? MaHang { get; set; }

        public virtual HangSanXuat HangSanXuat { get; set; }
    }
}
