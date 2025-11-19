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
    public partial class frmPrinter : Form
    {
        private string maPhieuCanIn;

        public frmPrinter()
        {
            InitializeComponent();
        }
        public frmPrinter(string maPhieu)
        {
            InitializeComponent();
            maPhieuCanIn = maPhieu;
        }

        private void frmPrinter_Load(object sender, EventArgs e)
        {
            var para = new[] { new ReportParameter("NguoiDung", "admin") };
            reportViewer1.LocalReport.SetParameters(para);
            reportViewer1.LocalReport.DataSources.Clear();
            var db = new DataBaseDataContext();

            var chiTietSP = (from ct in db.ChiTietThuNhaps
                             join sp in db.SanPhams on ct.MaSanPham equals sp.MaSanPham
                             where ct.MaPhieuNhap == maPhieuCanIn
                             select new
                             {
                                 ct.MaPhieuNhap,
                                 ct.MaSanPham,
                                 ct.DonGiaNhap,
                                 ct.SoLuongNhap,
                                 ct.ThanhTien
                             }).ToList();

            var thongTin = db.PhieuNhapHangs
                             .Where(p => p.MaPhieuNhap == maPhieuCanIn)
                             .ToList();

            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetPhieuNhap", chiTietSP));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetThongTinPhieuNhap", thongTin));
            reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer2_Load(object sender, EventArgs e)
        {

        }
    }
}
