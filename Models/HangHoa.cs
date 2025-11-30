using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VuDucAnNinh_231230859.Models;

public partial class HangHoa
{
    public int MaHang { get; set; }

    public int MaLoai { get; set; }

    public string? TenHang { get; set; }
    [Range(100,5000,ErrorMessage ="Gia phai trong khoang 100 den 5000")]
    public decimal? Gia { get; set; }
    [RegularExpression(@".*\.(jpg|png|gif|tiff)$", ErrorMessage = "ảnh phải có định dạng jpg, png, gif hoặc tiff")]
    public string? Anh { get; set; }

    public virtual LoaiHang? MaLoaiNavigation { get; set; }
}
