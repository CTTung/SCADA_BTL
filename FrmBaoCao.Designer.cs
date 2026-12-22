namespace SCADA_BTL
{
    partial class FrmBaoCao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnHienThi = new System.Windows.Forms.Button();
            this.pnlLoaiBaoCao = new System.Windows.Forms.Panel();
            this.radChiTiet = new System.Windows.Forms.RadioButton();
            this.radTongHop = new System.Windows.Forms.RadioButton();
            this.lblLoaiBaoCao = new System.Windows.Forms.Label();
            this.cboTenMayBaoGoi = new System.Windows.Forms.ComboBox();
            this.lblTenMayBaoGoi = new System.Windows.Forms.Label();
            this.cboTenDayChuyen = new System.Windows.Forms.ComboBox();
            this.lblTenDayChuyen = new System.Windows.Forms.Label();
            this.cboTenSanPham = new System.Windows.Forms.ComboBox();
            this.lblTenSanPham = new System.Windows.Forms.Label();
            this.lblSectionThongSo = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDayChuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTocDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOEE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSanLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanGiaVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPtCanGiaVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGoiRong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPtGoiRong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnQuayVe = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuGio = new System.Windows.Forms.Label();
            this.dtpTuGio = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenGio = new System.Windows.Forms.Label();
            this.dtpDenGio = new System.Windows.Forms.DateTimePicker();
            this.grpThoiGian = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlLoaiBaoCao.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.grpThoiGian.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.49059F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 78.50941F));
            this.tableLayoutPanel1.Controls.Add(this.dgvBaoCao, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1382, 853);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.tableLayoutPanel1.SetColumnSpan(this.panel1, 2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1376, 34);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1376, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "BÁO CÁO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnHienThi
            // 
            this.btnHienThi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnHienThi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnHienThi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHienThi.FlatAppearance.BorderSize = 0;
            this.btnHienThi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.btnHienThi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnHienThi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHienThi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHienThi.ForeColor = System.Drawing.Color.White;
            this.btnHienThi.Location = new System.Drawing.Point(308, 5);
            this.btnHienThi.Name = "btnHienThi";
            this.btnHienThi.Size = new System.Drawing.Size(209, 42);
            this.btnHienThi.TabIndex = 12;
            this.btnHienThi.Text = "Hiển thị báo cáo";
            this.btnHienThi.UseVisualStyleBackColor = false;
            // 
            // pnlLoaiBaoCao
            // 
            this.pnlLoaiBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlLoaiBaoCao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoaiBaoCao.Controls.Add(this.radChiTiet);
            this.pnlLoaiBaoCao.Controls.Add(this.radTongHop);
            this.pnlLoaiBaoCao.Location = new System.Drawing.Point(3, 299);
            this.pnlLoaiBaoCao.Name = "pnlLoaiBaoCao";
            this.pnlLoaiBaoCao.Size = new System.Drawing.Size(284, 41);
            this.pnlLoaiBaoCao.TabIndex = 10;
            // 
            // radChiTiet
            // 
            this.radChiTiet.AutoSize = true;
            this.radChiTiet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radChiTiet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.radChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.radChiTiet.Location = new System.Drawing.Point(152, 5);
            this.radChiTiet.Name = "radChiTiet";
            this.radChiTiet.Size = new System.Drawing.Size(80, 25);
            this.radChiTiet.TabIndex = 1;
            this.radChiTiet.Text = "Chi tiết";
            this.radChiTiet.UseVisualStyleBackColor = true;
            // 
            // radTongHop
            // 
            this.radTongHop.AutoSize = true;
            this.radTongHop.Checked = true;
            this.radTongHop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radTongHop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.radTongHop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.radTongHop.Location = new System.Drawing.Point(16, 5);
            this.radTongHop.Name = "radTongHop";
            this.radTongHop.Size = new System.Drawing.Size(98, 25);
            this.radTongHop.TabIndex = 0;
            this.radTongHop.TabStop = true;
            this.radTongHop.Text = "Tổng hợp";
            this.radTongHop.UseVisualStyleBackColor = true;
            // 
            // lblLoaiBaoCao
            // 
            this.lblLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoaiBaoCao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblLoaiBaoCao.Location = new System.Drawing.Point(3, 259);
            this.lblLoaiBaoCao.Name = "lblLoaiBaoCao";
            this.lblLoaiBaoCao.Size = new System.Drawing.Size(284, 18);
            this.lblLoaiBaoCao.TabIndex = 9;
            this.lblLoaiBaoCao.Text = "Loại báo cáo:";
            // 
            // cboTenMayBaoGoi
            // 
            this.cboTenMayBaoGoi.BackColor = System.Drawing.Color.White;
            this.cboTenMayBaoGoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTenMayBaoGoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboTenMayBaoGoi.FormattingEnabled = true;
            this.cboTenMayBaoGoi.Items.AddRange(new object[] {
            "[ALL]"});
            this.cboTenMayBaoGoi.Location = new System.Drawing.Point(3, 225);
            this.cboTenMayBaoGoi.Name = "cboTenMayBaoGoi";
            this.cboTenMayBaoGoi.Size = new System.Drawing.Size(284, 29);
            this.cboTenMayBaoGoi.TabIndex = 6;
            this.cboTenMayBaoGoi.Text = "[ALL]";
            // 
            // lblTenMayBaoGoi
            // 
            this.lblTenMayBaoGoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenMayBaoGoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTenMayBaoGoi.Location = new System.Drawing.Point(3, 185);
            this.lblTenMayBaoGoi.Name = "lblTenMayBaoGoi";
            this.lblTenMayBaoGoi.Size = new System.Drawing.Size(284, 18);
            this.lblTenMayBaoGoi.TabIndex = 5;
            this.lblTenMayBaoGoi.Text = "Tên máy bao gói:";
            // 
            // cboTenDayChuyen
            // 
            this.cboTenDayChuyen.BackColor = System.Drawing.Color.White;
            this.cboTenDayChuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTenDayChuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboTenDayChuyen.FormattingEnabled = true;
            this.cboTenDayChuyen.Items.AddRange(new object[] {
            "[ALL]"});
            this.cboTenDayChuyen.Location = new System.Drawing.Point(3, 151);
            this.cboTenDayChuyen.Name = "cboTenDayChuyen";
            this.cboTenDayChuyen.Size = new System.Drawing.Size(284, 29);
            this.cboTenDayChuyen.TabIndex = 4;
            this.cboTenDayChuyen.Text = "[ALL]";
            // 
            // lblTenDayChuyen
            // 
            this.lblTenDayChuyen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenDayChuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTenDayChuyen.Location = new System.Drawing.Point(3, 111);
            this.lblTenDayChuyen.Name = "lblTenDayChuyen";
            this.lblTenDayChuyen.Size = new System.Drawing.Size(284, 18);
            this.lblTenDayChuyen.TabIndex = 3;
            this.lblTenDayChuyen.Text = "Tên dây chuyền:";
            // 
            // cboTenSanPham
            // 
            this.cboTenSanPham.BackColor = System.Drawing.Color.White;
            this.cboTenSanPham.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTenSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboTenSanPham.FormattingEnabled = true;
            this.cboTenSanPham.Items.AddRange(new object[] {
            "[ALL]"});
            this.cboTenSanPham.Location = new System.Drawing.Point(3, 77);
            this.cboTenSanPham.Name = "cboTenSanPham";
            this.cboTenSanPham.Size = new System.Drawing.Size(284, 29);
            this.cboTenSanPham.TabIndex = 2;
            this.cboTenSanPham.Text = "[ALL]";
            // 
            // lblTenSanPham
            // 
            this.lblTenSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTenSanPham.Location = new System.Drawing.Point(3, 37);
            this.lblTenSanPham.Name = "lblTenSanPham";
            this.lblTenSanPham.Size = new System.Drawing.Size(284, 18);
            this.lblTenSanPham.TabIndex = 1;
            this.lblTenSanPham.Text = "Tên sản phẩm:";
            this.lblTenSanPham.Click += new System.EventHandler(this.lblTenSanPham_Click);
            // 
            // lblSectionThongSo
            // 
            this.lblSectionThongSo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSectionThongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblSectionThongSo.Location = new System.Drawing.Point(3, 0);
            this.lblSectionThongSo.Name = "lblSectionThongSo";
            this.lblSectionThongSo.Size = new System.Drawing.Size(284, 22);
            this.lblSectionThongSo.TabIndex = 0;
            this.lblSectionThongSo.Text = "LỰA CHỌN THÔNG SỐ BÁO CÁO";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 10);
            this.tableLayoutPanel3.Controls.Add(this.lblSectionThongSo, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.grpThoiGian, 0, 9);
            this.tableLayoutPanel3.Controls.Add(this.lblTenSanPham, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.pnlLoaiBaoCao, 0, 8);
            this.tableLayoutPanel3.Controls.Add(this.cboTenSanPham, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.lblLoaiBaoCao, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.lblTenDayChuyen, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.cboTenDayChuyen, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.cboTenMayBaoGoi, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.lblTenMayBaoGoi, 0, 5);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 43);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 12;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.283422F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.58289F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(290, 748);
            this.tableLayoutPanel3.TabIndex = 4;
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AllowUserToDeleteRows = false;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvBaoCao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvBaoCao.ColumnHeadersHeight = 36;
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBaoCao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colNgayCa,
            this.colDayChuyen,
            this.colMay,
            this.colSanPham,
            this.colTocDo,
            this.colOEE,
            this.colSanLuong,
            this.colCanGiaVi,
            this.colPtCanGiaVi,
            this.colGoiRong,
            this.colPtGoiRong});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBaoCao.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvBaoCao.EnableHeadersVisualStyles = false;
            this.dgvBaoCao.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.dgvBaoCao.Location = new System.Drawing.Point(299, 43);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.RowHeadersVisible = false;
            this.dgvBaoCao.RowHeadersWidth = 51;
            this.dgvBaoCao.RowTemplate.Height = 28;
            this.dgvBaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoCao.Size = new System.Drawing.Size(1080, 748);
            this.dgvBaoCao.TabIndex = 13;
            // 
            // colSTT
            // 
            this.colSTT.FillWeight = 45F;
            this.colSTT.HeaderText = "STT";
            this.colSTT.MinimumWidth = 6;
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            // 
            // colNgayCa
            // 
            this.colNgayCa.FillWeight = 105F;
            this.colNgayCa.HeaderText = "Ngày / Ca";
            this.colNgayCa.MinimumWidth = 6;
            this.colNgayCa.Name = "colNgayCa";
            this.colNgayCa.ReadOnly = true;
            // 
            // colDayChuyen
            // 
            this.colDayChuyen.FillWeight = 85F;
            this.colDayChuyen.HeaderText = "Dây chuyền";
            this.colDayChuyen.MinimumWidth = 6;
            this.colDayChuyen.Name = "colDayChuyen";
            this.colDayChuyen.ReadOnly = true;
            // 
            // colMay
            // 
            this.colMay.FillWeight = 65F;
            this.colMay.HeaderText = "Máy";
            this.colMay.MinimumWidth = 6;
            this.colMay.Name = "colMay";
            this.colMay.ReadOnly = true;
            // 
            // colSanPham
            // 
            this.colSanPham.FillWeight = 115F;
            this.colSanPham.HeaderText = "Sản phẩm";
            this.colSanPham.MinimumWidth = 6;
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            // 
            // colTocDo
            // 
            this.colTocDo.FillWeight = 85F;
            this.colTocDo.HeaderText = "Tốc độ (gói/p)";
            this.colTocDo.MinimumWidth = 6;
            this.colTocDo.Name = "colTocDo";
            this.colTocDo.ReadOnly = true;
            // 
            // colOEE
            // 
            this.colOEE.FillWeight = 75F;
            this.colOEE.HeaderText = "% OEE";
            this.colOEE.MinimumWidth = 6;
            this.colOEE.Name = "colOEE";
            this.colOEE.ReadOnly = true;
            // 
            // colSanLuong
            // 
            this.colSanLuong.FillWeight = 90F;
            this.colSanLuong.HeaderText = "Sản lượng";
            this.colSanLuong.MinimumWidth = 6;
            this.colSanLuong.Name = "colSanLuong";
            this.colSanLuong.ReadOnly = true;
            // 
            // colCanGiaVi
            // 
            this.colCanGiaVi.FillWeight = 80F;
            this.colCanGiaVi.HeaderText = "Cấn gia vị";
            this.colCanGiaVi.MinimumWidth = 6;
            this.colCanGiaVi.Name = "colCanGiaVi";
            this.colCanGiaVi.ReadOnly = true;
            // 
            // colPtCanGiaVi
            // 
            this.colPtCanGiaVi.FillWeight = 70F;
            this.colPtCanGiaVi.HeaderText = "% Cấn GV";
            this.colPtCanGiaVi.MinimumWidth = 6;
            this.colPtCanGiaVi.Name = "colPtCanGiaVi";
            this.colPtCanGiaVi.ReadOnly = true;
            // 
            // colGoiRong
            // 
            this.colGoiRong.FillWeight = 75F;
            this.colGoiRong.HeaderText = "Gói rỗng";
            this.colGoiRong.MinimumWidth = 6;
            this.colGoiRong.Name = "colGoiRong";
            this.colGoiRong.ReadOnly = true;
            // 
            // colPtGoiRong
            // 
            this.colPtGoiRong.FillWeight = 70F;
            this.colPtGoiRong.HeaderText = "% Rỗng";
            this.colPtGoiRong.MinimumWidth = 6;
            this.colPtGoiRong.Name = "colPtGoiRong";
            this.colPtGoiRong.ReadOnly = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 2);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Controls.Add(this.button2, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.button1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnQuayVe, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnXuatExcel, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnHienThi, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 797);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1376, 53);
            this.tableLayoutPanel2.TabIndex = 14;
            // 
            // btnQuayVe
            // 
            this.btnQuayVe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnQuayVe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnQuayVe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuayVe.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuayVe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnQuayVe.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnQuayVe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnQuayVe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuayVe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuayVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnQuayVe.Location = new System.Drawing.Point(1133, 5);
            this.btnQuayVe.Name = "btnQuayVe";
            this.btnQuayVe.Size = new System.Drawing.Size(209, 42);
            this.btnQuayVe.TabIndex = 16;
            this.btnQuayVe.Text = "Thoát";
            this.btnQuayVe.UseVisualStyleBackColor = false;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnXuatExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnXuatExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcel.FlatAppearance.BorderSize = 0;
            this.btnXuatExcel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.btnXuatExcel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Location = new System.Drawing.Point(858, 5);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(209, 42);
            this.btnXuatExcel.TabIndex = 13;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTuNgay.Location = new System.Drawing.Point(12, 28);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(72, 20);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(186, 29);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblTuGio
            // 
            this.lblTuGio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTuGio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTuGio.Location = new System.Drawing.Point(12, 62);
            this.lblTuGio.Name = "lblTuGio";
            this.lblTuGio.Size = new System.Drawing.Size(72, 20);
            this.lblTuGio.TabIndex = 2;
            this.lblTuGio.Text = "Từ giờ:";
            // 
            // dtpTuGio
            // 
            this.dtpTuGio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTuGio.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTuGio.Location = new System.Drawing.Point(90, 59);
            this.dtpTuGio.Name = "dtpTuGio";
            this.dtpTuGio.ShowUpDown = true;
            this.dtpTuGio.Size = new System.Drawing.Size(186, 29);
            this.dtpTuGio.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDenNgay.Location = new System.Drawing.Point(12, 98);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(72, 20);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(90, 95);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(186, 29);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // lblDenGio
            // 
            this.lblDenGio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDenGio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDenGio.Location = new System.Drawing.Point(12, 132);
            this.lblDenGio.Name = "lblDenGio";
            this.lblDenGio.Size = new System.Drawing.Size(72, 20);
            this.lblDenGio.TabIndex = 6;
            this.lblDenGio.Text = "Đến giờ:";
            // 
            // dtpDenGio
            // 
            this.dtpDenGio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDenGio.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpDenGio.Location = new System.Drawing.Point(90, 129);
            this.dtpDenGio.Name = "dtpDenGio";
            this.dtpDenGio.ShowUpDown = true;
            this.dtpDenGio.Size = new System.Drawing.Size(186, 29);
            this.dtpDenGio.TabIndex = 7;
            // 
            // grpThoiGian
            // 
            this.grpThoiGian.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.grpThoiGian.Controls.Add(this.dtpDenGio);
            this.grpThoiGian.Controls.Add(this.lblDenGio);
            this.grpThoiGian.Controls.Add(this.dtpDenNgay);
            this.grpThoiGian.Controls.Add(this.lblDenNgay);
            this.grpThoiGian.Controls.Add(this.dtpTuGio);
            this.grpThoiGian.Controls.Add(this.lblTuGio);
            this.grpThoiGian.Controls.Add(this.dtpTuNgay);
            this.grpThoiGian.Controls.Add(this.lblTuNgay);
            this.grpThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.grpThoiGian.Location = new System.Drawing.Point(3, 346);
            this.grpThoiGian.Name = "grpThoiGian";
            this.grpThoiGian.Size = new System.Drawing.Size(284, 184);
            this.grpThoiGian.TabIndex = 11;
            this.grpThoiGian.TabStop = false;
            this.grpThoiGian.Text = "Thời gian:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label2.Location = new System.Drawing.Point(3, 669);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(284, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Thư mục lưu trữ:\r\n";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(33, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(209, 42);
            this.button1.TabIndex = 17;
            this.button1.Text = "Sao lưu và khôi phục";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(583, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(209, 42);
            this.button2.TabIndex = 18;
            this.button2.Text = "Xuất PDF";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // FrmBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 853);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmBaoCao";
            this.Text = "BÁO CÁO";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlLoaiBaoCao.ResumeLayout(false);
            this.pnlLoaiBaoCao.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.grpThoiGian.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnHienThi;
        private System.Windows.Forms.Panel pnlLoaiBaoCao;
        private System.Windows.Forms.RadioButton radChiTiet;
        private System.Windows.Forms.RadioButton radTongHop;
        private System.Windows.Forms.Label lblLoaiBaoCao;
        private System.Windows.Forms.ComboBox cboTenMayBaoGoi;
        private System.Windows.Forms.Label lblTenMayBaoGoi;
        private System.Windows.Forms.ComboBox cboTenDayChuyen;
        private System.Windows.Forms.Label lblTenDayChuyen;
        private System.Windows.Forms.ComboBox cboTenSanPham;
        private System.Windows.Forms.Label lblTenSanPham;
        private System.Windows.Forms.Label lblSectionThongSo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDayChuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTocDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOEE;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanGiaVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPtCanGiaVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGoiRong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPtGoiRong;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnQuayVe;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpThoiGian;
        private System.Windows.Forms.DateTimePicker dtpDenGio;
        private System.Windows.Forms.Label lblDenGio;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuGio;
        private System.Windows.Forms.Label lblTuGio;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}