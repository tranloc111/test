namespace ThucHanh3.Bai2;

partial class FormClient2
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlTieuDe = null!;
    private Label lblTieuDe = null!;
    private Label lblPhuDe = null!;
    private Panel pnlKetNoi = null!;
    private Label lblIp = null!;
    private TextBox txtIp = null!;
    private Label lblCong = null!;
    private NumericUpDown numCong = null!;
    private Label lblTen = null!;
    private TextBox txtTen = null!;
    private Button btnBatTat = null!;
    private Label lblTrangThai = null!;
    private Panel pnlDanhSach = null!;
    private Label lblTieuDeDanhSach = null!;
    private ListBox lstDoiTac = null!;
    private TabControl tabChinh = null!;
    private TabPage tabTroChuyen = null!;
    private Label lblDangChat = null!;
    private RichTextBox rtbChat = null!;
    private TextBox txtTinNhan = null!;
    private Button btnGuiTin = null!;
    private TabPage tabNhatKy = null!;
    private RichTextBox rtbNhatKy = null!;
    private Panel pnlTruyenFile = null!;
    private Button btnGuiFile = null!;
    private Button btnHuyFile = null!;
    private ProgressBar prgTienDo = null!;
    private Label lblTrangThaiFile = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTieuDe = new Panel();
        lblTieuDe = new Label();
        lblPhuDe = new Label();
        pnlKetNoi = new Panel();
        lblIp = new Label();
        txtIp = new TextBox();
        lblCong = new Label();
        numCong = new NumericUpDown();
        lblTen = new Label();
        txtTen = new TextBox();
        btnBatTat = new Button();
        lblTrangThai = new Label();
        pnlDanhSach = new Panel();
        lblTieuDeDanhSach = new Label();
        lstDoiTac = new ListBox();
        tabChinh = new TabControl();
        tabTroChuyen = new TabPage();
        lblDangChat = new Label();
        rtbChat = new RichTextBox();
        txtTinNhan = new TextBox();
        btnGuiTin = new Button();
        tabNhatKy = new TabPage();
        rtbNhatKy = new RichTextBox();
        pnlTruyenFile = new Panel();
        btnGuiFile = new Button();
        btnHuyFile = new Button();
        prgTienDo = new ProgressBar();
        lblTrangThaiFile = new Label();
        pnlTieuDe.SuspendLayout();
        pnlKetNoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).BeginInit();
        pnlDanhSach.SuspendLayout();
        tabChinh.SuspendLayout();
        tabTroChuyen.SuspendLayout();
        tabNhatKy.SuspendLayout();
        pnlTruyenFile.SuspendLayout();
        SuspendLayout();

        // pnlTieuDe
        pnlTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlTieuDe.Controls.Add(lblPhuDe);
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Location = new Point(16, 10);
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Size = new Size(868, 40);
        pnlTieuDe.TabIndex = 0;

        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(17, 42, 63);
        lblTieuDe.Location = new Point(0, 4);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(115, 28);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Chat Client";

        lblPhuDe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPhuDe.AutoSize = true;
        lblPhuDe.Font = new Font("Segoe UI", 9.5F);
        lblPhuDe.ForeColor = Color.FromArgb(79, 101, 120);
        lblPhuDe.Location = new Point(656, 12);
        lblPhuDe.Name = "lblPhuDe";
        lblPhuDe.Size = new Size(209, 17);
        lblPhuDe.TabIndex = 1;
        lblPhuDe.Text = "Bài 2   /   Nhắn tin & truyền tệp";

        // pnlKetNoi
        pnlKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlKetNoi.BackColor = Color.White;
        pnlKetNoi.BorderStyle = BorderStyle.FixedSingle;
        pnlKetNoi.Controls.Add(lblTrangThai);
        pnlKetNoi.Controls.Add(btnBatTat);
        pnlKetNoi.Controls.Add(txtTen);
        pnlKetNoi.Controls.Add(lblTen);
        pnlKetNoi.Controls.Add(numCong);
        pnlKetNoi.Controls.Add(lblCong);
        pnlKetNoi.Controls.Add(txtIp);
        pnlKetNoi.Controls.Add(lblIp);
        pnlKetNoi.Location = new Point(16, 56);
        pnlKetNoi.Name = "pnlKetNoi";
        pnlKetNoi.Size = new Size(868, 104);
        pnlKetNoi.TabIndex = 1;

        lblIp.AutoSize = true;
        lblIp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIp.ForeColor = Color.FromArgb(79, 101, 120);
        lblIp.Location = new Point(14, 12);
        lblIp.Name = "lblIp";
        lblIp.Size = new Size(71, 15);
        lblIp.TabIndex = 0;
        lblIp.Text = "IP máy chủ";

        txtIp.Font = new Font("Segoe UI", 10.5F);
        txtIp.Location = new Point(14, 33);
        txtIp.MaxLength = 15;
        txtIp.Name = "txtIp";
        txtIp.PlaceholderText = "IPv4 của Server";
        txtIp.Size = new Size(260, 26);
        txtIp.TabIndex = 1;
        txtIp.Text = "127.0.0.1";

        lblCong.AutoSize = true;
        lblCong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCong.ForeColor = Color.FromArgb(79, 101, 120);
        lblCong.Location = new Point(288, 12);
        lblCong.Name = "lblCong";
        lblCong.Size = new Size(64, 15);
        lblCong.TabIndex = 2;
        lblCong.Text = "Cổng TCP";

        numCong.Font = new Font("Segoe UI", 10.5F);
        numCong.Location = new Point(288, 33);
        numCong.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numCong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCong.Name = "numCong";
        numCong.Size = new Size(102, 26);
        numCong.TabIndex = 3;
        numCong.Value = new decimal(new int[] { 9001, 0, 0, 0 });

        lblTen.AutoSize = true;
        lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTen.ForeColor = Color.FromArgb(79, 101, 120);
        lblTen.Location = new Point(404, 12);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(78, 15);
        lblTen.TabIndex = 4;
        lblTen.Text = "Tên của bạn";

        txtTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTen.Font = new Font("Segoe UI", 10.5F);
        txtTen.Location = new Point(404, 33);
        txtTen.MaxLength = 24;
        txtTen.Name = "txtTen";
        txtTen.PlaceholderText = "Tên hiển thị";
        txtTen.Size = new Size(292, 26);
        txtTen.TabIndex = 5;
        txtTen.Text = "An";

        btnBatTat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBatTat.BackColor = Color.FromArgb(0, 118, 105);
        btnBatTat.Cursor = Cursors.Hand;
        btnBatTat.FlatAppearance.BorderSize = 0;
        btnBatTat.FlatStyle = FlatStyle.Flat;
        btnBatTat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBatTat.ForeColor = Color.White;
        btnBatTat.Location = new Point(712, 24);
        btnBatTat.Name = "btnBatTat";
        btnBatTat.Size = new Size(140, 38);
        btnBatTat.TabIndex = 6;
        btnBatTat.Text = "Kết nối";
        btnBatTat.UseVisualStyleBackColor = false;

        lblTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(79, 101, 120);
        lblTrangThai.Location = new Point(14, 70);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(838, 22);
        lblTrangThai.TabIndex = 7;
        lblTrangThai.Text = "Chưa kết nối";

        // pnlDanhSach
        pnlDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlDanhSach.BackColor = Color.White;
        pnlDanhSach.BorderStyle = BorderStyle.FixedSingle;
        pnlDanhSach.Controls.Add(lstDoiTac);
        pnlDanhSach.Controls.Add(lblTieuDeDanhSach);
        pnlDanhSach.Location = new Point(16, 172);
        pnlDanhSach.Name = "pnlDanhSach";
        pnlDanhSach.Size = new Size(220, 404);
        pnlDanhSach.TabIndex = 2;

        lblTieuDeDanhSach.AutoSize = true;
        lblTieuDeDanhSach.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTieuDeDanhSach.Location = new Point(12, 12);
        lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
        lblTieuDeDanhSach.Size = new Size(184, 19);
        lblTieuDeDanhSach.TabIndex = 0;
        lblTieuDeDanhSach.Text = "Đích chat • 0 Client online";

        lstDoiTac.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstDoiTac.BorderStyle = BorderStyle.None;
        lstDoiTac.Font = new Font("Segoe UI", 10.5F);
        lstDoiTac.ForeColor = Color.FromArgb(17, 42, 63);
        lstDoiTac.FormattingEnabled = true;
        lstDoiTac.IntegralHeight = false;
        lstDoiTac.ItemHeight = 22;
        lstDoiTac.Location = new Point(12, 42);
        lstDoiTac.Name = "lstDoiTac";
        lstDoiTac.Size = new Size(194, 348);
        lstDoiTac.TabIndex = 1;

        // tabChinh
        tabChinh.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabChinh.Controls.Add(tabTroChuyen);
        tabChinh.Controls.Add(tabNhatKy);
        tabChinh.Font = new Font("Segoe UI", 9.5F);
        tabChinh.Location = new Point(248, 172);
        tabChinh.Name = "tabChinh";
        tabChinh.SelectedIndex = 0;
        tabChinh.Size = new Size(636, 404);
        tabChinh.TabIndex = 3;

        // tabTroChuyen
        tabTroChuyen.BackColor = Color.White;
        tabTroChuyen.Controls.Add(btnGuiTin);
        tabTroChuyen.Controls.Add(txtTinNhan);
        tabTroChuyen.Controls.Add(rtbChat);
        tabTroChuyen.Controls.Add(lblDangChat);
        tabTroChuyen.Location = new Point(4, 26);
        tabTroChuyen.Name = "tabTroChuyen";
        tabTroChuyen.Padding = new Padding(10);
        tabTroChuyen.Size = new Size(628, 374);
        tabTroChuyen.TabIndex = 0;
        tabTroChuyen.Text = "Trò chuyện";

        lblDangChat.AutoSize = true;
        lblDangChat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDangChat.Location = new Point(12, 10);
        lblDangChat.Name = "lblDangChat";
        lblDangChat.Size = new Size(216, 19);
        lblDangChat.TabIndex = 0;
        lblDangChat.Text = "Chưa chọn đối tác trò chuyện.";

        rtbChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbChat.BackColor = Color.White;
        rtbChat.BorderStyle = BorderStyle.FixedSingle;
        rtbChat.DetectUrls = false;
        rtbChat.Font = new Font("Segoe UI", 10F);
        rtbChat.Location = new Point(12, 36);
        rtbChat.Name = "rtbChat";
        rtbChat.ReadOnly = true;
        rtbChat.Size = new Size(604, 246);
        rtbChat.TabIndex = 1;
        rtbChat.Text = "";

        txtTinNhan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtTinNhan.Enabled = false;
        txtTinNhan.Font = new Font("Segoe UI", 10F);
        txtTinNhan.Location = new Point(12, 294);
        txtTinNhan.MaxLength = 4000;
        txtTinNhan.Multiline = true;
        txtTinNhan.Name = "txtTinNhan";
        txtTinNhan.PlaceholderText = "Nhập tin nhắn • Enter để gửi • Shift+Enter để xuống dòng";
        txtTinNhan.ScrollBars = ScrollBars.Vertical;
        txtTinNhan.Size = new Size(494, 68);
        txtTinNhan.TabIndex = 2;

        btnGuiTin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGuiTin.BackColor = Color.FromArgb(0, 118, 105);
        btnGuiTin.Cursor = Cursors.Hand;
        btnGuiTin.Enabled = false;
        btnGuiTin.FlatAppearance.BorderSize = 0;
        btnGuiTin.FlatStyle = FlatStyle.Flat;
        btnGuiTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGuiTin.ForeColor = Color.White;
        btnGuiTin.Location = new Point(516, 294);
        btnGuiTin.Name = "btnGuiTin";
        btnGuiTin.Size = new Size(100, 68);
        btnGuiTin.TabIndex = 3;
        btnGuiTin.Text = "Gửi tin";
        btnGuiTin.UseVisualStyleBackColor = false;

        // tabNhatKy
        tabNhatKy.BackColor = Color.White;
        tabNhatKy.Controls.Add(rtbNhatKy);
        tabNhatKy.Location = new Point(4, 26);
        tabNhatKy.Name = "tabNhatKy";
        tabNhatKy.Padding = new Padding(10);
        tabNhatKy.Size = new Size(628, 374);
        tabNhatKy.TabIndex = 1;
        tabNhatKy.Text = "Nhật ký";

        rtbNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbNhatKy.BackColor = Color.White;
        rtbNhatKy.BorderStyle = BorderStyle.None;
        rtbNhatKy.DetectUrls = false;
        rtbNhatKy.Font = new Font("Segoe UI", 10F);
        rtbNhatKy.Location = new Point(12, 12);
        rtbNhatKy.Name = "rtbNhatKy";
        rtbNhatKy.ReadOnly = true;
        rtbNhatKy.Size = new Size(604, 350);
        rtbNhatKy.TabIndex = 0;
        rtbNhatKy.Text = "";

        // pnlTruyenFile
        pnlTruyenFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlTruyenFile.BackColor = Color.White;
        pnlTruyenFile.BorderStyle = BorderStyle.FixedSingle;
        pnlTruyenFile.Controls.Add(lblTrangThaiFile);
        pnlTruyenFile.Controls.Add(prgTienDo);
        pnlTruyenFile.Controls.Add(btnHuyFile);
        pnlTruyenFile.Controls.Add(btnGuiFile);
        pnlTruyenFile.Location = new Point(16, 588);
        pnlTruyenFile.Name = "pnlTruyenFile";
        pnlTruyenFile.Size = new Size(868, 56);
        pnlTruyenFile.TabIndex = 4;

        btnGuiFile.BackColor = Color.FromArgb(222, 246, 240);
        btnGuiFile.Cursor = Cursors.Hand;
        btnGuiFile.Enabled = false;
        btnGuiFile.FlatAppearance.BorderSize = 0;
        btnGuiFile.FlatStyle = FlatStyle.Flat;
        btnGuiFile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnGuiFile.ForeColor = Color.FromArgb(0, 118, 105);
        btnGuiFile.Location = new Point(12, 11);
        btnGuiFile.Name = "btnGuiFile";
        btnGuiFile.Size = new Size(102, 34);
        btnGuiFile.TabIndex = 0;
        btnGuiFile.Text = "Gửi file";
        btnGuiFile.UseVisualStyleBackColor = false;

        btnHuyFile.BackColor = Color.FromArgb(176, 50, 63);
        btnHuyFile.Cursor = Cursors.Hand;
        btnHuyFile.Enabled = false;
        btnHuyFile.FlatAppearance.BorderSize = 0;
        btnHuyFile.FlatStyle = FlatStyle.Flat;
        btnHuyFile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnHuyFile.ForeColor = Color.White;
        btnHuyFile.Location = new Point(124, 11);
        btnHuyFile.Name = "btnHuyFile";
        btnHuyFile.Size = new Size(124, 34);
        btnHuyFile.TabIndex = 1;
        btnHuyFile.Text = "Hủy truyền file";
        btnHuyFile.UseVisualStyleBackColor = false;

        prgTienDo.Location = new Point(260, 14);
        prgTienDo.Name = "prgTienDo";
        prgTienDo.Size = new Size(170, 28);
        prgTienDo.Style = ProgressBarStyle.Continuous;
        prgTienDo.TabIndex = 2;

        lblTrangThaiFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThaiFile.Font = new Font("Segoe UI", 9.5F);
        lblTrangThaiFile.ForeColor = Color.FromArgb(79, 101, 120);
        lblTrangThaiFile.Location = new Point(442, 16);
        lblTrangThaiFile.Name = "lblTrangThaiFile";
        lblTrangThaiFile.Size = new Size(412, 24);
        lblTrangThaiFile.TabIndex = 3;
        lblTrangThaiFile.Text = "Chọn một Client để gửi tệp.";

        // FormClient2
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        ClientSize = new Size(900, 660);
        Controls.Add(pnlTruyenFile);
        Controls.Add(tabChinh);
        Controls.Add(pnlDanhSach);
        Controls.Add(pnlKetNoi);
        Controls.Add(pnlTieuDe);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(740, 540);
        Name = "FormClient2";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 2  •  Chat Client";
        pnlTieuDe.ResumeLayout(false);
        pnlTieuDe.PerformLayout();
        pnlKetNoi.ResumeLayout(false);
        pnlKetNoi.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).EndInit();
        pnlDanhSach.ResumeLayout(false);
        pnlDanhSach.PerformLayout();
        tabChinh.ResumeLayout(false);
        tabTroChuyen.ResumeLayout(false);
        tabTroChuyen.PerformLayout();
        tabNhatKy.ResumeLayout(false);
        pnlTruyenFile.ResumeLayout(false);
        ResumeLayout(false);
    }
}