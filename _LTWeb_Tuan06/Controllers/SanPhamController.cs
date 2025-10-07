using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using _LTWeb_Tuan06.Models;

public class SanPhamController : Controller
{
    string constr = ConfigurationManager.ConnectionStrings["ShopConnection"].ConnectionString;

    public ActionResult TimKiem(int? maLoai, decimal? giaTu, decimal? giaDen)
    {
        List<Loai> dsLoai = new List<Loai>();
        List<SanPham> dsSP = new List<SanPham>();

        using (SqlConnection conn = new SqlConnection(constr))
        {
            conn.Open();

            SqlCommand cmdLoai = new SqlCommand("select MaLoai, TenLoai from tbl_Loai", conn);
            SqlDataReader rdLoai = cmdLoai.ExecuteReader();
            while (rdLoai.Read())
            {
                Loai l = new Loai();
                l.MaLoai = Convert.ToInt32(rdLoai["MaLoai"]);
                l.TenLoai = rdLoai["TenLoai"].ToString();
                dsLoai.Add(l);
            }
            rdLoai.Close();

            string sql = "select * from tbl_SanPham where 1=1";
            if (maLoai != null) sql += " and MaLoai=@MaLoai";
            if (giaTu != null) sql += " and Gia>=@GiaTu";
            if (giaDen != null) sql += " and Gia<=@GiaDen";

            SqlCommand cmdSP = new SqlCommand(sql, conn);
            if (maLoai != null) cmdSP.Parameters.AddWithValue("@MaLoai", maLoai);
            if (giaTu != null) cmdSP.Parameters.AddWithValue("@GiaTu", giaTu);
            if (giaDen != null) cmdSP.Parameters.AddWithValue("@GiaDen", giaDen);

            SqlDataReader rdSP = cmdSP.ExecuteReader();
            while (rdSP.Read())
            {
                SanPham sp = new SanPham();
                sp.MaSanPham = Convert.ToInt32(rdSP["MaSanPham"]);
                sp.TenSP = rdSP["TenSP"].ToString();
                sp.Gia = Convert.ToDecimal(rdSP["Gia"]);
                sp.GhiChu = rdSP["GhiChu"].ToString();
                sp.Hinh = rdSP["Hinh"].ToString();
                dsSP.Add(sp);
            }
            rdSP.Close();
        }

        ViewBag.MaLoai = new SelectList(dsLoai, "MaLoai", "TenLoai");
        return View(dsSP);
    }
}
