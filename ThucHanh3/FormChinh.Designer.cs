namespace ThucHanh3;

partial class FormChinh
{
    private System.ComponentModel.IContainer components = null!;
    private TabControl tabChinh = null!;

    // Tab Bài 1
    private TabPage tabBai1 = null!;
    private Panel pnlTrai1 = null!;
    private Label lblTieuDe1 = null!;
    private Label lblMoTa1 = null!;
    private Label lblThongTinMang1 = null!;
    private Panel pnlCauHinh1 = null!;
    private Label lblIp1 = null!;
    private TextBox txtIp1 = null!;
    private Label lblCong1 = null!;
    private NumericUpDown numCong1 = null!;
    private CheckBox chkLan1 = null!;
    private Button btnMoServer1 = null!;
    private Button btnMoClient1 = null!;
    private Label lblGhiChu1 = null!;
    private Panel pnlPhai1 = null!;
    private Label lblHuongDan1 = null!;
    private TextBox txtHuongDan1 = null!;

    // Tab Bài 2
    private TabPage tabBai2 = null!;
    private Panel pnlTrai2 = null!;
    private Label lblTieuDe2 = null!;
    private Label lblMoTa2 = null!;
    private Label lblThongTinMang2 = null!;
    private Panel pnlCauHinh2 = null!;
    private Label lblIp2 = null!;
    private TextBox txtIp2 = null!;
    private Label lblCong2 = null!;
    private NumericUpDown numCong2 = null!;
    private CheckBox chkLan2 = null!;
    private Button btnMoServer2 = null!;
    private Button btnMoClient2 = null!;
    private Label lblGhiChu2 = null!;
    private Panel pnlPhai2 = null!;
    private Label lblHuongDan2 = null!;
    private TextBox txtHuongDan2 = null!;

    // Tab Bài 3
    private TabPage tabTrangBai3 = null!;
    private Bai3.TabBai3 tabBai3 = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChinh));
        tabChinh = new TabControl();
        tabBai1 = new TabPage();
        pnlPhai1 = new Panel();
        txtHuongDan1 = new TextBox();
        lblHuongDan1 = new Label();
        pnlTrai1 = new Panel();
        lblGhiChu1 = new Label();
        btnMoClient1 = new Button();
        btnMoServer1 = new Button();
        pnlCauHinh1 = new Panel();
        chkLan1 = new CheckBox();
        numCong1 = new NumericUpDown();
        lblCong1 = new Label();
        txtIp1 = new TextBox();
        lblIp1 = new Label();
        lblThongTinMang1 = new Label();
        lblMoTa1 = new Label();
        lblTieuDe1 = new Label();
        tabBai2 = new TabPage();
        pnlPhai2 = new Panel();
        txtHuongDan2 = new TextBox();
        lblHuongDan2 = new Label();
        pnlTrai2 = new Panel();
        lblGhiChu2 = new Label();
        btnMoClient2 = new Button();
        btnMoServer2 = new Button();
        pnlCauHinh2 = new Panel();
        chkLan2 = new CheckBox();
        numCong2 = new NumericUpDown();
        lblCong2 = new Label();
        txtIp2 = new TextBox();
        lblIp2 = new Label();
        lblThongTinMang2 = new Label();
        lblMoTa2 = new Label();
        lblTieuDe2 = new Label();
        tabTrangBai3 = new TabPage();
        tabBai3 = new ThucHanh3.Bai3.TabBai3();
        tabChinh.SuspendLayout();
        tabBai1.SuspendLayout();
        pnlPhai1.SuspendLayout();
        pnlTrai1.SuspendLayout();
        pnlCauHinh1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong1).BeginInit();
        tabBai2.SuspendLayout();
        pnlPhai2.SuspendLayout();
        pnlTrai2.SuspendLayout();
        pnlCauHinh2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong2).BeginInit();
        tabTrangBai3.SuspendLayout();
        SuspendLayout();
        // 
        // tabChinh
        // 
        tabChinh.Controls.Add(tabBai1);
        tabChinh.Controls.Add(tabBai2);
        tabChinh.Controls.Add(tabTrangBai3);
        tabChinh.Dock = DockStyle.Fill;
        tabChinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        tabChinh.Location = new Point(0, 0);
        tabChinh.Name = "tabChinh";
        tabChinh.Padding = new Point(14, 6);
        tabChinh.SelectedIndex = 0;
        tabChinh.Size = new Size(1280, 760);
        tabChinh.TabIndex = 0;
        // 
        // tabBai1
        // 
        tabBai1.BackColor = Color.FromArgb(241, 246, 249);
        tabBai1.Controls.Add(pnlPhai1);
        tabBai1.Controls.Add(pnlTrai1);
        tabBai1.Location = new Point(4, 32);
        tabBai1.Name = "tabBai1";
        tabBai1.Padding = new Padding(14);
        tabBai1.Size = new Size(1272, 724);
        tabBai1.TabIndex = 0;
        tabBai1.Text = "Bài 1 - Tính toán & kiểm tra số";
        // 
        // pnlPhai1
        // 
        pnlPhai1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlPhai1.BackColor = Color.White;
        pnlPhai1.BorderStyle = BorderStyle.FixedSingle;
        pnlPhai1.Controls.Add(txtHuongDan1);
        pnlPhai1.Controls.Add(lblHuongDan1);
        pnlPhai1.Location = new Point(418, 14);
        pnlPhai1.Name = "pnlPhai1";
        pnlPhai1.Size = new Size(840, 696);
        pnlPhai1.TabIndex = 1;
        // 
        // txtHuongDan1
        // 
        txtHuongDan1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtHuongDan1.BackColor = Color.White;
        txtHuongDan1.BorderStyle = BorderStyle.None;
        txtHuongDan1.Font = new Font("Segoe UI", 10.5F);
        txtHuongDan1.ForeColor = Color.FromArgb(17, 42, 63);
        txtHuongDan1.Location = new Point(18, 52);
        txtHuongDan1.Multiline = true;
        txtHuongDan1.Name = "txtHuongDan1";
        txtHuongDan1.ReadOnly = true;
        txtHuongDan1.ScrollBars = ScrollBars.Vertical;
        txtHuongDan1.Size = new Size(802, 624);
        txtHuongDan1.TabIndex = 1;
        txtHuongDan1.TabStop = false;
        txtHuongDan1.Text = resources.GetString("txtHuongDan1.Text");
        // 
        // lblHuongDan1
        // 
        lblHuongDan1.AutoSize = true;
        lblHuongDan1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHuongDan1.Location = new Point(18, 16);
        lblHuongDan1.Name = "lblHuongDan1";
        lblHuongDan1.Size = new Size(260, 21);
        lblHuongDan1.TabIndex = 0;
        lblHuongDan1.Text = "Thông tin & Hướng dẫn thực hành";
        // 
        // pnlTrai1
        // 
        pnlTrai1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlTrai1.BackColor = Color.White;
        pnlTrai1.BorderStyle = BorderStyle.FixedSingle;
        pnlTrai1.Controls.Add(lblGhiChu1);
        pnlTrai1.Controls.Add(btnMoClient1);
        pnlTrai1.Controls.Add(btnMoServer1);
        pnlTrai1.Controls.Add(pnlCauHinh1);
        pnlTrai1.Controls.Add(lblThongTinMang1);
        pnlTrai1.Controls.Add(lblMoTa1);
        pnlTrai1.Controls.Add(lblTieuDe1);
        pnlTrai1.Location = new Point(14, 14);
        pnlTrai1.Name = "pnlTrai1";
        pnlTrai1.Size = new Size(390, 696);
        pnlTrai1.TabIndex = 0;
        // 
        // lblGhiChu1
        // 
        lblGhiChu1.Font = new Font("Segoe UI", 9F);
        lblGhiChu1.ForeColor = Color.FromArgb(79, 101, 120);
        lblGhiChu1.Location = new Point(16, 368);
        lblGhiChu1.Name = "lblGhiChu1";
        lblGhiChu1.Size = new Size(356, 84);
        lblGhiChu1.TabIndex = 6;
        lblGhiChu1.Text = "• Mỗi lần bấm Mở Client sẽ mở một cửa sổ mới.\r\n• Khởi động Server trước, sau đó kết nối từ từng Client.\r\n• Đóng cửa sổ Server/Client riêng khi kiểm thử xong.";
        // 
        // btnMoClient1
        // 
        btnMoClient1.BackColor = Color.FromArgb(222, 246, 240);
        btnMoClient1.Cursor = Cursors.Hand;
        btnMoClient1.FlatAppearance.BorderSize = 0;
        btnMoClient1.FlatStyle = FlatStyle.Flat;
        btnMoClient1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnMoClient1.ForeColor = Color.FromArgb(0, 118, 105);
        btnMoClient1.Location = new Point(16, 310);
        btnMoClient1.Name = "btnMoClient1";
        btnMoClient1.Size = new Size(356, 42);
        btnMoClient1.TabIndex = 5;
        btnMoClient1.Text = "2. Mở Client";
        btnMoClient1.UseVisualStyleBackColor = false;
        // 
        // btnMoServer1
        // 
        btnMoServer1.BackColor = Color.FromArgb(0, 118, 105);
        btnMoServer1.Cursor = Cursors.Hand;
        btnMoServer1.FlatAppearance.BorderSize = 0;
        btnMoServer1.FlatStyle = FlatStyle.Flat;
        btnMoServer1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnMoServer1.ForeColor = Color.White;
        btnMoServer1.Location = new Point(16, 258);
        btnMoServer1.Name = "btnMoServer1";
        btnMoServer1.Size = new Size(356, 42);
        btnMoServer1.TabIndex = 4;
        btnMoServer1.Text = "1. Mở Server";
        btnMoServer1.UseVisualStyleBackColor = false;
        // 
        // pnlCauHinh1
        // 
        pnlCauHinh1.BackColor = Color.FromArgb(241, 246, 249);
        pnlCauHinh1.BorderStyle = BorderStyle.FixedSingle;
        pnlCauHinh1.Controls.Add(chkLan1);
        pnlCauHinh1.Controls.Add(numCong1);
        pnlCauHinh1.Controls.Add(lblCong1);
        pnlCauHinh1.Controls.Add(txtIp1);
        pnlCauHinh1.Controls.Add(lblIp1);
        pnlCauHinh1.Location = new Point(16, 124);
        pnlCauHinh1.Name = "pnlCauHinh1";
        pnlCauHinh1.Size = new Size(356, 118);
        pnlCauHinh1.TabIndex = 3;
        // 
        // chkLan1
        // 
        chkLan1.AutoSize = true;
        chkLan1.Cursor = Cursors.Hand;
        chkLan1.Font = new Font("Segoe UI", 9.5F);
        chkLan1.Location = new Point(12, 86);
        chkLan1.Name = "chkLan1";
        chkLan1.Size = new Size(191, 21);
        chkLan1.TabIndex = 4;
        chkLan1.Text = "Cho phép kết nối trong LAN";
        chkLan1.UseVisualStyleBackColor = true;
        // 
        // numCong1
        // 
        numCong1.Font = new Font("Segoe UI", 10.5F);
        numCong1.Location = new Point(108, 48);
        numCong1.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numCong1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCong1.Name = "numCong1";
        numCong1.Size = new Size(232, 26);
        numCong1.TabIndex = 3;
        numCong1.Value = new decimal(new int[] { 9001, 0, 0, 0 });
        // 
        // lblCong1
        // 
        lblCong1.AutoSize = true;
        lblCong1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCong1.Location = new Point(12, 52);
        lblCong1.Name = "lblCong1";
        lblCong1.Size = new Size(72, 17);
        lblCong1.TabIndex = 2;
        lblCong1.Text = "Cổng TCP:";
        // 
        // txtIp1
        // 
        txtIp1.Font = new Font("Segoe UI", 10.5F);
        txtIp1.Location = new Point(108, 12);
        txtIp1.MaxLength = 15;
        txtIp1.Name = "txtIp1";
        txtIp1.Size = new Size(232, 26);
        txtIp1.TabIndex = 1;
        txtIp1.Text = "127.0.0.1";
        // 
        // lblIp1
        // 
        lblIp1.AutoSize = true;
        lblIp1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblIp1.Location = new Point(12, 16);
        lblIp1.Name = "lblIp1";
        lblIp1.Size = new Size(80, 17);
        lblIp1.TabIndex = 0;
        lblIp1.Text = "IP máy chủ:";
        // 
        // lblThongTinMang1
        // 
        lblThongTinMang1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblThongTinMang1.ForeColor = Color.FromArgb(0, 118, 105);
        lblThongTinMang1.Location = new Point(16, 92);
        lblThongTinMang1.Name = "lblThongTinMang1";
        lblThongTinMang1.Size = new Size(356, 22);
        lblThongTinMang1.TabIndex = 2;
        lblThongTinMang1.Text = "Cổng mặc định: 9001 • Cùng máy: 127.0.0.1";
        // 
        // lblMoTa1
        // 
        lblMoTa1.Font = new Font("Segoe UI", 9.5F);
        lblMoTa1.ForeColor = Color.FromArgb(79, 101, 120);
        lblMoTa1.Location = new Point(16, 52);
        lblMoTa1.Name = "lblMoTa1";
        lblMoTa1.Size = new Size(356, 36);
        lblMoTa1.TabIndex = 1;
        lblMoTa1.Text = "Gửi tin nhắn, tính toán, kiểm tra số, Ping và đa luồng.";
        // 
        // lblTieuDe1
        // 
        lblTieuDe1.AutoSize = true;
        lblTieuDe1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTieuDe1.ForeColor = Color.FromArgb(17, 42, 63);
        lblTieuDe1.Location = new Point(16, 16);
        lblTieuDe1.Name = "lblTieuDe1";
        lblTieuDe1.Size = new Size(184, 28);
        lblTieuDe1.TabIndex = 0;
        lblTieuDe1.Text = "Bài 1 • TCP Socket";
        // 
        // tabBai2
        // 
        tabBai2.BackColor = Color.FromArgb(241, 246, 249);
        tabBai2.Controls.Add(pnlPhai2);
        tabBai2.Controls.Add(pnlTrai2);
        tabBai2.Location = new Point(4, 32);
        tabBai2.Name = "tabBai2";
        tabBai2.Padding = new Padding(14);
        tabBai2.Size = new Size(1272, 724);
        tabBai2.TabIndex = 1;
        tabBai2.Text = "Bài 2 - Chat & truyền file";
        // 
        // pnlPhai2
        // 
        pnlPhai2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlPhai2.BackColor = Color.White;
        pnlPhai2.BorderStyle = BorderStyle.FixedSingle;
        pnlPhai2.Controls.Add(txtHuongDan2);
        pnlPhai2.Controls.Add(lblHuongDan2);
        pnlPhai2.Location = new Point(418, 14);
        pnlPhai2.Name = "pnlPhai2";
        pnlPhai2.Size = new Size(1080, 696);
        pnlPhai2.TabIndex = 1;
        // 
        // txtHuongDan2
        // 
        txtHuongDan2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtHuongDan2.BackColor = Color.White;
        txtHuongDan2.BorderStyle = BorderStyle.None;
        txtHuongDan2.Font = new Font("Segoe UI", 10.5F);
        txtHuongDan2.ForeColor = Color.FromArgb(17, 42, 63);
        txtHuongDan2.Location = new Point(18, 52);
        txtHuongDan2.Multiline = true;
        txtHuongDan2.Name = "txtHuongDan2";
        txtHuongDan2.ReadOnly = true;
        txtHuongDan2.ScrollBars = ScrollBars.Vertical;
        txtHuongDan2.Size = new Size(1078, 660);
        txtHuongDan2.TabIndex = 1;
        txtHuongDan2.TabStop = false;
        txtHuongDan2.Text = resources.GetString("txtHuongDan2.Text");
        // 
        // lblHuongDan2
        // 
        lblHuongDan2.AutoSize = true;
        lblHuongDan2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHuongDan2.Location = new Point(18, 16);
        lblHuongDan2.Name = "lblHuongDan2";
        lblHuongDan2.Size = new Size(260, 21);
        lblHuongDan2.TabIndex = 0;
        lblHuongDan2.Text = "Thông tin & Hướng dẫn thực hành";
        // 
        // pnlTrai2
        // 
        pnlTrai2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlTrai2.BackColor = Color.White;
        pnlTrai2.BorderStyle = BorderStyle.FixedSingle;
        pnlTrai2.Controls.Add(lblGhiChu2);
        pnlTrai2.Controls.Add(btnMoClient2);
        pnlTrai2.Controls.Add(btnMoServer2);
        pnlTrai2.Controls.Add(pnlCauHinh2);
        pnlTrai2.Controls.Add(lblThongTinMang2);
        pnlTrai2.Controls.Add(lblMoTa2);
        pnlTrai2.Controls.Add(lblTieuDe2);
        pnlTrai2.Location = new Point(14, 14);
        pnlTrai2.Name = "pnlTrai2";
        pnlTrai2.Size = new Size(390, 696);
        pnlTrai2.TabIndex = 0;
        // 
        // lblGhiChu2
        // 
        lblGhiChu2.Font = new Font("Segoe UI", 9F);
        lblGhiChu2.ForeColor = Color.FromArgb(79, 101, 120);
        lblGhiChu2.Location = new Point(16, 368);
        lblGhiChu2.Name = "lblGhiChu2";
        lblGhiChu2.Size = new Size(356, 84);
        lblGhiChu2.TabIndex = 6;
        lblGhiChu2.Text = "• Server có thể chọn \"Tất cả Client\" để nhắn cho mọi Client.\r\n• Mỗi lần bấm Mở Client sẽ mở một cửa sổ với tên khác nhau.\r\n• Chọn tên Client ở danh sách bên trái để chat riêng hoặc gửi file.";
        // 
        // btnMoClient2
        // 
        btnMoClient2.BackColor = Color.FromArgb(222, 246, 240);
        btnMoClient2.Cursor = Cursors.Hand;
        btnMoClient2.FlatAppearance.BorderSize = 0;
        btnMoClient2.FlatStyle = FlatStyle.Flat;
        btnMoClient2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnMoClient2.ForeColor = Color.FromArgb(0, 118, 105);
        btnMoClient2.Location = new Point(16, 310);
        btnMoClient2.Name = "btnMoClient2";
        btnMoClient2.Size = new Size(356, 42);
        btnMoClient2.TabIndex = 5;
        btnMoClient2.Text = "2. Mở Client";
        btnMoClient2.UseVisualStyleBackColor = false;
        // 
        // btnMoServer2
        // 
        btnMoServer2.BackColor = Color.FromArgb(0, 118, 105);
        btnMoServer2.Cursor = Cursors.Hand;
        btnMoServer2.FlatAppearance.BorderSize = 0;
        btnMoServer2.FlatStyle = FlatStyle.Flat;
        btnMoServer2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnMoServer2.ForeColor = Color.White;
        btnMoServer2.Location = new Point(16, 258);
        btnMoServer2.Name = "btnMoServer2";
        btnMoServer2.Size = new Size(356, 42);
        btnMoServer2.TabIndex = 4;
        btnMoServer2.Text = "1. Mở Server";
        btnMoServer2.UseVisualStyleBackColor = false;
        // 
        // pnlCauHinh2
        // 
        pnlCauHinh2.BackColor = Color.FromArgb(241, 246, 249);
        pnlCauHinh2.BorderStyle = BorderStyle.FixedSingle;
        pnlCauHinh2.Controls.Add(chkLan2);
        pnlCauHinh2.Controls.Add(numCong2);
        pnlCauHinh2.Controls.Add(lblCong2);
        pnlCauHinh2.Controls.Add(txtIp2);
        pnlCauHinh2.Controls.Add(lblIp2);
        pnlCauHinh2.Location = new Point(16, 124);
        pnlCauHinh2.Name = "pnlCauHinh2";
        pnlCauHinh2.Size = new Size(356, 118);
        pnlCauHinh2.TabIndex = 3;
        // 
        // chkLan2
        // 
        chkLan2.AutoSize = true;
        chkLan2.Cursor = Cursors.Hand;
        chkLan2.Font = new Font("Segoe UI", 9.5F);
        chkLan2.Location = new Point(12, 86);
        chkLan2.Name = "chkLan2";
        chkLan2.Size = new Size(191, 21);
        chkLan2.TabIndex = 4;
        chkLan2.Text = "Cho phép kết nối trong LAN";
        chkLan2.UseVisualStyleBackColor = true;
        // 
        // numCong2
        // 
        numCong2.Font = new Font("Segoe UI", 10.5F);
        numCong2.Location = new Point(108, 48);
        numCong2.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numCong2.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCong2.Name = "numCong2";
        numCong2.Size = new Size(232, 26);
        numCong2.TabIndex = 3;
        numCong2.Value = new decimal(new int[] { 9002, 0, 0, 0 });
        // 
        // lblCong2
        // 
        lblCong2.AutoSize = true;
        lblCong2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCong2.Location = new Point(12, 52);
        lblCong2.Name = "lblCong2";
        lblCong2.Size = new Size(72, 17);
        lblCong2.TabIndex = 2;
        lblCong2.Text = "Cổng TCP:";
        // 
        // txtIp2
        // 
        txtIp2.Font = new Font("Segoe UI", 10.5F);
        txtIp2.Location = new Point(108, 12);
        txtIp2.MaxLength = 15;
        txtIp2.Name = "txtIp2";
        txtIp2.Size = new Size(232, 26);
        txtIp2.TabIndex = 1;
        txtIp2.Text = "127.0.0.1";
        // 
        // lblIp2
        // 
        lblIp2.AutoSize = true;
        lblIp2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblIp2.Location = new Point(12, 16);
        lblIp2.Name = "lblIp2";
        lblIp2.Size = new Size(80, 17);
        lblIp2.TabIndex = 0;
        lblIp2.Text = "IP máy chủ:";
        // 
        // lblThongTinMang2
        // 
        lblThongTinMang2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblThongTinMang2.ForeColor = Color.FromArgb(0, 118, 105);
        lblThongTinMang2.Location = new Point(16, 92);
        lblThongTinMang2.Name = "lblThongTinMang2";
        lblThongTinMang2.Size = new Size(356, 22);
        lblThongTinMang2.TabIndex = 2;
        lblThongTinMang2.Text = "Cổng mặc định: 9002 • Cùng máy: 127.0.0.1";
        // 
        // lblMoTa2
        // 
        lblMoTa2.Font = new Font("Segoe UI", 9.5F);
        lblMoTa2.ForeColor = Color.FromArgb(79, 101, 120);
        lblMoTa2.Location = new Point(16, 52);
        lblMoTa2.Name = "lblMoTa2";
        lblMoTa2.Size = new Size(356, 36);
        lblMoTa2.TabIndex = 1;
        lblMoTa2.Text = "Chat Server/Client, chat tất cả Client, danh sách online và truyền file.";
        // 
        // lblTieuDe2
        // 
        lblTieuDe2.AutoSize = true;
        lblTieuDe2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTieuDe2.ForeColor = Color.FromArgb(17, 42, 63);
        lblTieuDe2.Location = new Point(16, 16);
        lblTieuDe2.Name = "lblTieuDe2";
        lblTieuDe2.Size = new Size(236, 28);
        lblTieuDe2.TabIndex = 0;
        lblTieuDe2.Text = "Bài 2 • Chat & Truyền file";
        // 
        // tabTrangBai3
        // 
        tabTrangBai3.BackColor = Color.FromArgb(241, 246, 249);
        tabTrangBai3.Controls.Add(tabBai3);
        tabTrangBai3.Location = new Point(4, 32);
        tabTrangBai3.Name = "tabTrangBai3";
        tabTrangBai3.Size = new Size(192, 64);
        tabTrangBai3.TabIndex = 2;
        tabTrangBai3.Text = "Bài 3 - Điều khiển từ xa";
        // 
        // tabBai3
        // 
        tabBai3.BackColor = Color.FromArgb(241, 246, 249);
        tabBai3.Dock = DockStyle.Fill;
        tabBai3.Location = new Point(0, 0);
        tabBai3.Name = "tabBai3";
        tabBai3.Padding = new Padding(10);
        tabBai3.Size = new Size(192, 64);
        tabBai3.TabIndex = 0;
        // 
        // FormChinh
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        ClientSize = new Size(1280, 760);
        Controls.Add(tabChinh);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1020, 640);
        Name = "FormChinh";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "LTM - Bài thực hành 1, 2, 3 (Lập trình Socket C#)";
        tabChinh.ResumeLayout(false);
        tabBai1.ResumeLayout(false);
        pnlPhai1.ResumeLayout(false);
        pnlPhai1.PerformLayout();
        pnlTrai1.ResumeLayout(false);
        pnlTrai1.PerformLayout();
        pnlCauHinh1.ResumeLayout(false);
        pnlCauHinh1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCong1).EndInit();
        tabBai2.ResumeLayout(false);
        pnlPhai2.ResumeLayout(false);
        pnlPhai2.PerformLayout();
        pnlTrai2.ResumeLayout(false);
        pnlTrai2.PerformLayout();
        pnlCauHinh2.ResumeLayout(false);
        pnlCauHinh2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCong2).EndInit();
        tabTrangBai3.ResumeLayout(false);
        ResumeLayout(false);
    }
}