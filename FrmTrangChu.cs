using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCADA_BTL
{
    public partial class FrmTrangChu : Form
    {
        public FrmTrangChu()
        {
            InitializeComponent();
        }

        private void lblCardGiamSatTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnQuickGiamSat_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmGiamSat f2 = new FrmGiamSat();
            f2.ShowDialog();
            this.Show();
        }

        private void lblCardBaoCaoTitle_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblPlcStatus_Click(object sender, EventArgs e)
        {

        }

        private void btnNavNhapKho_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmNhapSLThuc f2 = new FrmNhapSLThuc();
            f2.ShowDialog();
            this.Show();
        }

        private void btnNavGiamSat_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmGiamSat f2 = new FrmGiamSat();
            f2.ShowDialog();
            this.Show();
        }

        private void btnNavThongTinChung_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmSoDoChung f2 = new FrmSoDoChung();
            f2.ShowDialog();
            this.Show();
        }

        private void btnNavCaiDatThongSo_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmCaiDatThongSoPLC f2 = new FrmCaiDatThongSoPLC();
            f2.ShowDialog();
            this.Show();
        }

        private void btnNavCaiDatCaSX_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmCaiDatCaSanXuat f2 = new FrmCaiDatCaSanXuat();
            f2.ShowDialog();
            this.Show();
        }

        private void btnNavBaoCao_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmBaoCao f2 = new FrmBaoCao();
            f2.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLoi f2 = new FrmLoi();
            f2.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmDanhSachTruongCa_SanPham f2 = new FrmDanhSachTruongCa_SanPham();
            f2.ShowDialog();
            this.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmNhapSLThuc f2 = new FrmNhapSLThuc();
            f2.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmSoDoChung f2 = new FrmSoDoChung();
            f2.ShowDialog();
            this.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmCaiDatThongSoPLC f2 = new FrmCaiDatThongSoPLC();
            f2.ShowDialog();
            this.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmCaiDatCaSanXuat f2 = new FrmCaiDatCaSanXuat();
            f2.ShowDialog();
            this.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmBaoCao f2 = new FrmBaoCao();
            f2.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLoi f2 = new FrmLoi();
            f2.ShowDialog();
            this.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmDanhSachTruongCa_SanPham f2 = new FrmDanhSachTruongCa_SanPham();
            f2.ShowDialog();
            this.Show();
        }
    }
}
