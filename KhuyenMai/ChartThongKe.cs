using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KhuyenMai
{
    public partial class ChartThongKe : Form
    {
        DataBaseDataContext db;

        public ChartThongKe()
        {
            InitializeComponent();
            db = new DataBaseDataContext();
        }
        private void chartLoiNhuan_Click(object sender, EventArgs e)
        {

        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void btnLoc_Click(object sender, EventArgs e)
        {
            int nam = (int)numericUpDown1.Value;

            try
            {
                var avgCosts = db.ChiTietThuNhaps
                                 .GroupBy(ctn => ctn.MaSanPham)
                                 .Select(g => new {
                                     MaSanPham = g.Key,
                                     GiaVonTrungBinh = g.Average(item => item.DonGiaNhap)
                                 });
                var profitByMonth = from cthd in db.ChiTietHoaDons
                                    join hd in db.HoaDons on cthd.MaHoaDon equals hd.MaHoaDon
                                    join cost in avgCosts on cthd.MaSanPham equals cost.MaSanPham
                                    where hd.NgayLap.HasValue && hd.NgayLap.Value.Year == nam
                                    let loiNhuanDong = (cthd.DonGiaBan - cost.GiaVonTrungBinh) * cthd.SoLuong
                                    group loiNhuanDong by hd.NgayLap.Value.Month into g

                                    orderby g.Key
                                    select new
                                    {
                                        Thang = g.Key, 
                                        TongLoiNhuan = g.Sum()
                                    };

                var results = profitByMonth.ToList();
                var duLieu12Thang = new List<dynamic>();
                for (int i = 1; i <= 12; i++)
                {
                    var dataForMonth = results.FirstOrDefault(r => r.Thang == i);
                    duLieu12Thang.Add(new
                    {
                        TenThang = "Th." + i, 
                        LoiNhuan = dataForMonth?.TongLoiNhuan ?? 0 
                    });
                }


                chartLoiNhuan.Series.Clear();

                Series seriesMoi = new Series("LoiNhuan");
                seriesMoi.ChartType = SeriesChartType.Column;
                seriesMoi.IsValueShownAsLabel = true;
                seriesMoi.LabelFormat = "{#,##0}"; 
                foreach (var item in duLieu12Thang)
                {
                    seriesMoi.Points.AddXY(item.TenThang, item.LoiNhuan);
                }
                chartLoiNhuan.Series.Add(seriesMoi);
                chartLoiNhuan.Titles.Clear();
                chartLoiNhuan.Titles.Add($"Biểu đồ Lợi nhuận (Bán - Nhập) Từng tháng - Năm {nam}");
                chartLoiNhuan.ChartAreas[0].AxisX.Title = "Tháng";
                chartLoiNhuan.ChartAreas[0].AxisY.Title = "Lợi nhuận (VND)";
                chartLoiNhuan.ChartAreas[0].AxisX.Interval = 1; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void ChartThongKe_Load(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}