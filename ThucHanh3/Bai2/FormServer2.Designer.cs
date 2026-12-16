namespace ThucHanh3.Bai2;

partial class FormServer2
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlTieuDe = null!;
    private Label lblTieuDe = null!;
    private Label lblPhuDe = null!;
    private Panel pnlKetNoi = null!;
    private Label lblCong = null!;
    private NumericUpDown numCong = null!;
    private CheckBox chkLan = null!;
    private Button btnBatTat = null!;
    private Label lblTrangThai = null!;
    private Panel pnlDanhSach = null!;
    private Label lblTieuDeDanhSach = null!;
    private ListBox lstClients = null!;
    private TabControl tabChinh = null!;
    private TabPage tabTroChuyen = null!;
    private Label lblDangChat = null!;
    private RichTextBox rtbChat = null!;
    private TextBox txtTinNhan = null!;
    private Button btnGuiTin = null!;
    private Label lblGoiY = null!;
    private TabPage tabNhatKy = null!;
    private RichTextBox rtbNhatKy = null!;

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
        lblCong = new Label();
        numCong = new NumericUpDown();
        chkLan = new CheckBox();
        btnBatTat = new Button();
        lblTrangThai = new Label();
        pnlDanhSach = new Panel();
        lblTieuDeDanhSach = new Label();
        lstClients = new ListBox();
        tabChinh = new TabControl();
        tabTroChuyen = new TabPage();
        lblDangChat = new Label();
        rtbChat = new RichTextBox();
        txtTinNhan = new TextBox();
        btnGuiTin = new Button();
        lblGoiY = new Label();
        tabNhatKy = new TabPage();
        rtbNhatKy = new RichTextBox();
        pnlTieuDe.SuspendLayout();
        pnlKetNoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).BeginInit();
        pnlDanhSach.SuspendLayout();
        tabChinh.SuspendLayout();
        tabTroChuyen.SuspendLayout();
        tabNhatKy.SuspendLayout();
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
        lblTieuDe.Size = new Size(121, 28);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Chat Server";

        lblPhuDe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPhuDe.AutoSize = true;
        lblPhuDe.Font = new Font("Segoe UI", 9.5F);
        lblPhuDe.ForeColor = Color.FromArgb(79, 101, 120);
        lblPhuDe.Location = new Point(666, 12);
        lblPhuDe.Name = "lblPhuDe";
        lblPhuDe.Size = new Size(199, 17);
        lblPhuDe.TabIndex = 1;
        lblPhuDe.Text = "Bài 2   /   Máy chủ trò chuyện";

        // pnlKetNoi
        pnlKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlKetNoi.BackColor = Color.White;
        pnlKetNoi.BorderStyle = BorderStyle.FixedSingle;
        pnlKetNoi.Controls.Add(lblTrangThai);
        pnlKetNoi.Controls.Add(btnBatTat);
        pnlKetNoi.Controls.Add(chkLan);
        pnlKetNoi.Controls.Add(numCong);
        pnlKetNoi.Controls.Add(lblCong);
        pnlKetNoi.Location = new Point(16, 56);
        pnlKetNoi.Name = "pnlKetNoi";
        pnlKetNoi.Size = new Size(868, 104);
        pnlKetNoi.TabIndex = 1;

        lblCong.AutoSize = true;
        lblCong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCong.ForeColor = Color.FromArgb(79, 101, 120);
        lblCong.Location = new Point(14, 12);
        lblCong.Name = "lblCong";
        lblCong.Size = new Size(64, 15);
        lblCong.TabIndex = 0;
        lblCong.Text = "Cổng TCP";

        numCong.Font = new Font("Segoe UI", 10.5F);
        numCong.Location = new Point(14, 33);
        numCong.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numCong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCong.Name = "numCong";
        numCong.Size = new Size(110, 26);
        numCong.TabIndex = 1;
        numCong.Value = new decimal(new int[] { 9002, 0, 0, 0 });

        chkLan.AutoSize = true;
        chkLan.Cursor = Cursors.Hand;
        chkLan.Font = new Font("Segoe UI", 9.5F);
        chkLan.Location = new Point(142, 36);
        chkLan.Name = "chkLan";
        chkLan.Size = new Size(202, 21);
        chkLan.TabIndex = 2;
        chkLan.Text = "Cho phép kết nối trong LAN";
        chkLan.UseVisualStyleBackColor = true;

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
        btnBatTat.TabIndex = 3;
        btnBatTat.Text = "Bật Server";
        btnBatTat.UseVisualStyleBackColor = false;

        lblTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(79, 101, 120);
        lblTrangThai.Location = new Point(14, 70);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(838, 22);
        lblTrangThai.TabIndex = 4;
        lblTrangThai.Text = "Server chưa bật";

        // pnlDanhSach
        pnlDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlDanhSach.BackColor = Color.White;
        pnlDanhSach.BorderStyle = BorderStyle.FixedSingle;
        pnlDanhSach.Controls.Add(lstClients);
        pnlDanhSach.Controls.Add(lblTieuDeDanhSach);
        pnlDanhSach.Location = new Point(16, 172);
        pnlDanhSach.Name = "pnlDanhSach";
        pnlDanhSach.Size = new Size(220, 432);
        pnlDanhSach.TabIndex = 2;

        lblTieuDeDanhSach.AutoSize = true;
        lblTieuDeDanhSach.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTieuDeDanhSach.Location = new Point(12, 12);
        lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
        lblTieuDeDanhSach.Size = new Size(118, 19);
        lblTieuDeDanhSach.TabIndex = 0;
        lblTieuDeDanhSach.Text = "Client online (0)";

        lstClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstClients.BorderStyle = BorderStyle.None;
        lstClients.Font = new Font("Segoe UI", 10.5F);
        lstClients.ForeColor = Color.FromArgb(17, 42, 63);
        lstClients.FormattingEnabled = true;
        lstClients.IntegralHeight = false;
        lstClients.ItemHeight = 22;
        lstClients.Location = new Point(12, 42);
        lstClients.Name = "lstClients";
        lstClients.Size = new Size(194, 376);
        lstClients.TabIndex = 1;

        // tabChinh
        tabChinh.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabChinh.Controls.Add(tabTroChuyen);
        tabChinh.Controls.Add(tabNhatKy);
        tabChinh.Font = new Font("Segoe UI", 9.5F);
        tabChinh.Location = new Point(248, 172);
        tabChinh.Name = "tabChinh";
        tabChinh.SelectedIndex = 0;
        tabChinh.Size = new Size(636, 432);
        tabChinh.TabIndex = 3;

        // tabTroChuyen
        tabTroChuyen.BackColor = Color.White;
        tabTroChuyen.Controls.Add(lblGoiY);
        tabTroChuyen.Controls.Add(btnGuiTin);
        tabTroChuyen.Controls.Add(txtTinNhan);
        tabTroChuyen.Controls.Add(rtbChat);
        tabTroChuyen.Controls.Add(lblDangChat);
        tabTroChuyen.Location = new Point(4, 26);
        tabTroChuyen.Name = "tabTroChuyen";
        tabTroChuyen.Padding = new Padding(10);
        tabTroChuyen.Size = new Size(628, 402);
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
        rtbChat.Size = new Size(604, 254);
        rtbChat.TabIndex = 1;
        rtbChat.Text = "";

        txtTinNhan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtTinNhan.Enabled = false;
        txtTinNhan.Font = new Font("Segoe UI", 10F);
        txtTinNhan.Location = new Point(12, 302);
        txtTinNhan.MaxLength = 4000;
        txtTinNhan.Multiline = true;
        txtTinNhan.Name = "txtTinNhan";
        txtTinNhan.PlaceholderText = "Nhập tin nhắn • Enter để gửi • Shift+Enter để xuống dòng";
        txtTinNhan.ScrollBars = ScrollBars.Vertical;
        txtTinNhan.Size = new Size(494, 66);
        txtTinNhan.TabIndex = 2;

        btnGuiTin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnGuiTin.BackColor = Color.FromArgb(0, 118, 105);
        btnGuiTin.Cursor = Cursors.Hand;
        btnGuiTin.Enabled = false;
        btnGuiTin.FlatAppearance.BorderSize = 0;
        btnGuiTin.FlatStyle = FlatStyle.Flat;
        btnGuiTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGuiTin.ForeColor = Color.White;
        btnGuiTin.Location = new Point(516, 302);
        btnGuiTin.Name = "btnGuiTin";
        btnGuiTin.Size = new Size(100, 66);
        btnGuiTin.TabIndex = 3;
        btnGuiTin.Text = "Gửi tin";
        btnGuiTin.UseVisualStyleBackColor = false;

        lblGoiY.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblGoiY.Font = new Font("Segoe UI", 9F);
        lblGoiY.ForeColor = Color.FromArgb(79, 101, 120);
        lblGoiY.Location = new Point(12, 374);
        lblGoiY.Name = "lblGoiY";
        lblGoiY.Size = new Size(604, 20);
        lblGoiY.TabIndex = 4;
        lblGoiY.Text = "Chọn \"Tất cả Client\" để nhắn đồng loạt hoặc chọn từng Client để chat riêng.";

        // tabNhatKy
        tabNhatKy.BackColor = Color.White;
        tabNhatKy.Controls.Add(rtbNhatKy);
        tabNhatKy.Location = new Point(4, 26);
        tabNhatKy.Name = "tabNhatKy";
        tabNhatKy.Padding = new Padding(10);
        tabNhatKy.Size = new Size(628, 402);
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
        rtbNhatKy.Size = new Size(604, 378);
        rtbNhatKy.TabIndex = 0;
        rtbNhatKy.Text = "";

        // FormServer2
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        ClientSize = new Size(900, 620);
        Controls.Add(tabChinh);
        Controls.Add(pnlDanhSach);
        Controls.Add(pnlKetNoi);
        Controls.Add(pnlTieuDe);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(720, 520);
        Name = "FormServer2";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 2  •  Chat Server";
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
        ResumeLayout(false);
    }
}