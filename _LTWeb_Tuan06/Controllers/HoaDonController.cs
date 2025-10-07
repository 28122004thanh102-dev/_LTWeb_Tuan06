using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using _LTWeb_Tuan06.Models;

public class HoaDonController : Controller
{
    string constr = ConfigurationManager.ConnectionStrings["ShopConnection"].ConnectionString;

    public ActionResult LichSu()
    {
        if (Session["MaKH"] == null)
            return RedirectToAction("DangNhap", "KhachHang");

        int maKH = (int)Session["MaKH"];
        List<HoaDon> dsHD = new List<HoaDon>();

        using (SqlConnection conn = new SqlConnection(constr))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_HoaDon where MaKH=@MaKH order by NgayTao desc", conn);
            cmd.Parameters.AddWithValue("@MaKH", maKH);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                HoaDon hd = new HoaDon();
                hd.MaHoaDon = Convert.ToInt32(rd["MaHoaDon"]);
                hd.NgayTao = Convert.ToDateTime(rd["NgayTao"]);
                hd.MaKH = Convert.ToInt32(rd["MaKH"]);
                dsHD.Add(hd);
            }
        }

        return View(dsHD);
    }

    public ActionResult ChiTiet(int id)
    {
        List<ChiTiet> dsCT = new List<ChiTiet>();

        using (SqlConnection conn = new SqlConnection(constr))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from tbl_ChiTiet where MaHD=@MaHD", conn);
            cmd.Parameters.AddWithValue("@MaHD", id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                ChiTiet ct = new ChiTiet();
                ct.MaHD = Convert.ToInt32(rd["MaHD"]);
                ct.MaSP = Convert.ToInt32(rd["MaSP"]);
                ct.SoLuong = Convert.ToInt32(rd["SoLuong"]);
                dsCT.Add(ct);
            }
        }

        return View(dsCT);
    }
}
