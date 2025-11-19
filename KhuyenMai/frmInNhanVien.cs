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
    public partial class frmInNhanVien : Form
    {
        public frmInNhanVien()
        {
            InitializeComponent();
        }

        private void frmInNhanVien_Load(object sender, EventArgs e)
        {
            ReportParameter[] para = new ReportParameter[1];
            para[0] = new ReportParameter("NguoiDung1", "admin");
            this.reportViewer1.LocalReport.SetParameters(para);//nap data vao report
            this.reportViewer1.LocalReport.DataSources.Clear();
            DataBaseDataContext db = new DataBaseDataContext();

            this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetNhanVien", db.NhanViens.OrderBy(p => p.MaNhanVien)));
            this.reportViewer1.RefreshReport();
        }
    }
}
