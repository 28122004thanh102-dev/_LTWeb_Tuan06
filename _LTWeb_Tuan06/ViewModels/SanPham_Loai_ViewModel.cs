using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using _LTWeb_Tuan06.Models;

namespace _LTWeb_Tuan06.ViewModels
{
    public class SanPham_Loai_ViewModel
    {
        public List<SanPham> sanPhams { get; set; }
        public List<Loai> loais { get; set; }
    }
}