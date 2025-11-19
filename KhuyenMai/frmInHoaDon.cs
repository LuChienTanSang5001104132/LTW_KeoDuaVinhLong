using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KhuyenMai
{
    public partial class frmInHoaDon : Form
    {
        private string maHoaDon;
        public frmInHoaDon(string maHD)
        {
            InitializeComponent();
            maHoaDon = maHD;
        }
        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
            ReportParameter[] para = new ReportParameter[1];
            para[0] = new ReportParameter("NguoiDung","admin");
            this.reportViewer1.LocalReport.SetParameters(para);//nap data vao report
            this.reportViewer1.LocalReport.DataSources.Clear();
            var db = new DataBaseDataContext();
            var thongTinHD = db.HoaDons
                               .Where(h => h.MaHoaDon == maHoaDon)
                               .Select(h => new
                               {
                                   h.MaHoaDon,
                                   h.NgayLap,
                                   h.MaKhachHang,
                                   h.MaNhanVien,
                                   h.TongThanhToan
                               }).ToList();

            var chiTietHD = db.ChiTietHoaDons
                              .Where(ct => ct.MaHoaDon == maHoaDon)
                              .Select(ct => new
                              {
                                  ct.MaSanPham,
                                  ct.SoLuong,
                                  ct.DonGiaBan,
                                  ct.ThanhTien
                              }).ToList();

            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetTTHoaDon", thongTinHD));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetHoaDon", chiTietHD));
            reportViewer1.RefreshReport();
        }
    }
}
