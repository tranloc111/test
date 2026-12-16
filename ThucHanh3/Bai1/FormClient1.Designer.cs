namespace ThucHanh3.Bai1;

partial class FormClient1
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
    private Button btnBatTat = null!;
    private Label lblTrangThai = null!;
    private Panel pnlChucNang = null!;
    private Label lblTin = null!;
    private TextBox txtTin = null!;
    private Button btnGuiTin = null!;
    private Label lblPhepTinh = null!;
    private TextBox txtA = null!;
    private ComboBox cboPhep = null!;
    private TextBox txtB = null!;
    private Button btnTinh = null!;
    private Label lblSoNguyen = null!;
    private TextBox txtSo = null!;
    private Button btnKiemTra = null!;
    private Button btnPing = null!;
    private Button btnSongSong = null!;
    private Panel pnlKetQua = null!;
    private Label lblKetQua = null!;
    private Button btnXoa = null!;
    private RichTextBox rtbKetQua = null!;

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
        btnBatTat = new Button();
        lblTrangThai = new Label();
        pnlChucNang = new Panel();
        lblTin = new Label();
        txtTin = new TextBox();
        btnGuiTin = new Button();
        lblPhepTinh = new Label();
        txtA = new TextBox();
        cboPhep = new ComboBox();
        txtB = new TextBox();
        btnTinh = new Button();
        lblSoNguyen = new Label();
        txtSo = new TextBox();
        btnKiemTra = new Button();
        btnPing = new Button();
        btnSongSong = new Button();
        pnlKetQua = new Panel();
        lblKetQua = new Label();
        btnXoa = new Button();
        rtbKetQua = new RichTextBox();
        pnlTieuDe.SuspendLayout();
        pnlKetNoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).BeginInit();
        pnlChucNang.SuspendLayout();
        pnlKetQua.SuspendLayout();
        SuspendLayout();

        // pnlTieuDe
        pnlTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlTieuDe.Controls.Add(lblPhuDe);
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Location = new Point(16, 10);
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Size = new Size(658, 40);
        pnlTieuDe.TabIndex = 0;

        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(17, 42, 63);
        lblTieuDe.Location = new Point(0, 4);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(116, 28);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "TCP Client";

        lblPhuDe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPhuDe.AutoSize = true;
        lblPhuDe.Font = new Font("Segoe UI", 9.5F);
        lblPhuDe.ForeColor = Color.FromArgb(79, 101, 120);
        lblPhuDe.Location = new Point(494, 12);
        lblPhuDe.Name = "lblPhuDe";
        lblPhuDe.Size = new Size(161, 17);
        lblPhuDe.TabIndex = 1;
        lblPhuDe.Text = "Bài 1   /   Máy khách TCP";

        // pnlKetNoi
        pnlKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlKetNoi.BackColor = Color.White;
        pnlKetNoi.BorderStyle = BorderStyle.FixedSingle;
        pnlKetNoi.Controls.Add(lblTrangThai);
        pnlKetNoi.Controls.Add(btnBatTat);
        pnlKetNoi.Controls.Add(numCong);
        pnlKetNoi.Controls.Add(lblCong);
        pnlKetNoi.Controls.Add(txtIp);
        pnlKetNoi.Controls.Add(lblIp);
        pnlKetNoi.Location = new Point(16, 56);
        pnlKetNoi.Name = "pnlKetNoi";
        pnlKetNoi.Size = new Size(658, 104);
        pnlKetNoi.TabIndex = 1;

        lblIp.AutoSize = true;
        lblIp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIp.ForeColor = Color.FromArgb(79, 101, 120);
        lblIp.Location = new Point(14, 12);
        lblIp.Name = "lblIp";
        lblIp.Size = new Size(71, 15);
        lblIp.TabIndex = 0;
        lblIp.Text = "IP máy chủ";

        txtIp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtIp.Font = new Font("Segoe UI", 10.5F);
        txtIp.Location = new Point(14, 33);
        txtIp.MaxLength = 15;
        txtIp.Name = "txtIp";
        txtIp.PlaceholderText = "IPv4 của Server";
        txtIp.Size = new Size(346, 26);
        txtIp.TabIndex = 1;
        txtIp.Text = "127.0.0.1";

        lblCong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCong.AutoSize = true;
        lblCong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCong.ForeColor = Color.FromArgb(79, 101, 120);
        lblCong.Location = new Point(374, 12);
        lblCong.Name = "lblCong";
        lblCong.Size = new Size(64, 15);
        lblCong.TabIndex = 2;
        lblCong.Text = "Cổng TCP";

        numCong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numCong.Font = new Font("Segoe UI", 10.5F);
        numCong.Location = new Point(374, 33);
        numCong.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numCong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCong.Name = "numCong";
        numCong.Size = new Size(110, 26);
        numCong.TabIndex = 3;
        numCong.Value = new decimal(new int[] { 9001, 0, 0, 0 });

        btnBatTat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBatTat.BackColor = Color.FromArgb(0, 118, 105);
        btnBatTat.Cursor = Cursors.Hand;
        btnBatTat.FlatAppearance.BorderSize = 0;
        btnBatTat.FlatStyle = FlatStyle.Flat;
        btnBatTat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBatTat.ForeColor = Color.White;
        btnBatTat.Location = new Point(502, 24);
        btnBatTat.Name = "btnBatTat";
        btnBatTat.Size = new Size(140, 38);
        btnBatTat.TabIndex = 4;
        btnBatTat.Text = "Kết nối";
        btnBatTat.UseVisualStyleBackColor = false;

        lblTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(79, 101, 120);
        lblTrangThai.Location = new Point(14, 70);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(628, 22);
        lblTrangThai.TabIndex = 5;
        lblTrangThai.Text = "Chưa kết nối";

        // pnlChucNang
        pnlChucNang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlChucNang.BackColor = Color.White;
        pnlChucNang.BorderStyle = BorderStyle.FixedSingle;
        pnlChucNang.Controls.Add(btnSongSong);
        pnlChucNang.Controls.Add(btnPing);
        pnlChucNang.Controls.Add(btnKiemTra);
        pnlChucNang.Controls.Add(txtSo);
        pnlChucNang.Controls.Add(lblSoNguyen);
        pnlChucNang.Controls.Add(btnTinh);
        pnlChucNang.Controls.Add(txtB);
        pnlChucNang.Controls.Add(cboPhep);
        pnlChucNang.Controls.Add(txtA);
        pnlChucNang.Controls.Add(lblPhepTinh);
        pnlChucNang.Controls.Add(btnGuiTin);
        pnlChucNang.Controls.Add(txtTin);
        pnlChucNang.Controls.Add(lblTin);
        pnlChucNang.Location = new Point(16, 172);
        pnlChucNang.Name = "pnlChucNang";
        pnlChucNang.Size = new Size(658, 206);
        pnlChucNang.TabIndex = 2;

        lblTin.AutoSize = true;
        lblTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTin.Location = new Point(14, 21);
        lblTin.Name = "lblTin";
        lblTin.Size = new Size(69, 19);
        lblTin.TabIndex = 0;
        lblTin.Text = "Tin nhắn";

        txtTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTin.Font = new Font("Segoe UI", 10.5F);
        txtTin.Location = new Point(120, 17);
        txtTin.MaxLength = 2000;
        txtTin.Name = "txtTin";
        txtTin.Size = new Size(392, 26);
        txtTin.TabIndex = 1;
        txtTin.Text = "hello";

        btnGuiTin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGuiTin.BackColor = Color.FromArgb(0, 118, 105);
        btnGuiTin.Cursor = Cursors.Hand;
        btnGuiTin.Enabled = false;
        btnGuiTin.FlatAppearance.BorderSize = 0;
        btnGuiTin.FlatStyle = FlatStyle.Flat;
        btnGuiTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnGuiTin.ForeColor = Color.White;
        btnGuiTin.Location = new Point(526, 15);
        btnGuiTin.Name = "btnGuiTin";
        btnGuiTin.Size = new Size(116, 32);
        btnGuiTin.TabIndex = 2;
        btnGuiTin.Text = "Gửi tin";
        btnGuiTin.UseVisualStyleBackColor = false;

        lblPhepTinh.AutoSize = true;
        lblPhepTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPhepTinh.Location = new Point(14, 65);
        lblPhepTinh.Name = "lblPhepTinh";
        lblPhepTinh.Size = new Size(76, 19);
        lblPhepTinh.TabIndex = 3;
        lblPhepTinh.Text = "Phép tính";

        txtA.Font = new Font("Segoe UI", 10.5F);
        txtA.Location = new Point(120, 61);
        txtA.MaxLength = 32;
        txtA.Name = "txtA";
        txtA.Size = new Size(154, 26);
        txtA.TabIndex = 4;
        txtA.Text = "27";

        cboPhep.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhep.Font = new Font("Segoe UI", 10.5F);
        cboPhep.FormattingEnabled = true;
        cboPhep.Items.AddRange(new object[] { "+", "-", "*", "/" });
        cboPhep.Location = new Point(284, 61);
        cboPhep.Name = "cboPhep";
        cboPhep.Size = new Size(64, 27);
        cboPhep.TabIndex = 5;

        txtB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtB.Font = new Font("Segoe UI", 10.5F);
        txtB.Location = new Point(358, 61);
        txtB.MaxLength = 32;
        txtB.Name = "txtB";
        txtB.Size = new Size(154, 26);
        txtB.TabIndex = 6;
        txtB.Text = "3";

        btnTinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTinh.BackColor = Color.FromArgb(0, 118, 105);
        btnTinh.Cursor = Cursors.Hand;
        btnTinh.Enabled = false;
        btnTinh.FlatAppearance.BorderSize = 0;
        btnTinh.FlatStyle = FlatStyle.Flat;
        btnTinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTinh.ForeColor = Color.White;
        btnTinh.Location = new Point(526, 59);
        btnTinh.Name = "btnTinh";
        btnTinh.Size = new Size(116, 32);
        btnTinh.TabIndex = 7;
        btnTinh.Text = "Tính";
        btnTinh.UseVisualStyleBackColor = false;

        lblSoNguyen.AutoSize = true;
        lblSoNguyen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSoNguyen.Location = new Point(14, 109);
        lblSoNguyen.Name = "lblSoNguyen";
        lblSoNguyen.Size = new Size(83, 19);
        lblSoNguyen.TabIndex = 8;
        lblSoNguyen.Text = "Số nguyên";

        txtSo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSo.Font = new Font("Segoe UI", 10.5F);
        txtSo.Location = new Point(120, 105);
        txtSo.MaxLength = 12;
        txtSo.Name = "txtSo";
        txtSo.Size = new Size(392, 26);
        txtSo.TabIndex = 9;
        txtSo.Text = "13";

        btnKiemTra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKiemTra.BackColor = Color.FromArgb(0, 118, 105);
        btnKiemTra.Cursor = Cursors.Hand;
        btnKiemTra.Enabled = false;
        btnKiemTra.FlatAppearance.BorderSize = 0;
        btnKiemTra.FlatStyle = FlatStyle.Flat;
        btnKiemTra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnKiemTra.ForeColor = Color.White;
        btnKiemTra.Location = new Point(526, 103);
        btnKiemTra.Name = "btnKiemTra";
        btnKiemTra.Size = new Size(116, 32);
        btnKiemTra.TabIndex = 10;
        btnKiemTra.Text = "Kiểm tra";
        btnKiemTra.UseVisualStyleBackColor = false;

        btnPing.BackColor = Color.FromArgb(222, 246, 240);
        btnPing.Cursor = Cursors.Hand;
        btnPing.Enabled = false;
        btnPing.FlatAppearance.BorderSize = 0;
        btnPing.FlatStyle = FlatStyle.Flat;
        btnPing.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPing.ForeColor = Color.FromArgb(0, 118, 105);
        btnPing.Location = new Point(14, 152);
        btnPing.Name = "btnPing";
        btnPing.Size = new Size(240, 36);
        btnPing.TabIndex = 11;
        btnPing.Text = "Ping Server";
        btnPing.UseVisualStyleBackColor = false;

        btnSongSong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnSongSong.BackColor = Color.FromArgb(222, 246, 240);
        btnSongSong.Cursor = Cursors.Hand;
        btnSongSong.Enabled = false;
        btnSongSong.FlatAppearance.BorderSize = 0;
        btnSongSong.FlatStyle = FlatStyle.Flat;
        btnSongSong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSongSong.ForeColor = Color.FromArgb(0, 118, 105);
        btnSongSong.Location = new Point(268, 152);
        btnSongSong.Name = "btnSongSong";
        btnSongSong.Size = new Size(374, 36);
        btnSongSong.TabIndex = 12;
        btnSongSong.Text = "Gửi 10 yêu cầu song song";
        btnSongSong.UseVisualStyleBackColor = false;

        // pnlKetQua
        pnlKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlKetQua.BackColor = Color.White;
        pnlKetQua.BorderStyle = BorderStyle.FixedSingle;
        pnlKetQua.Controls.Add(rtbKetQua);
        pnlKetQua.Controls.Add(btnXoa);
        pnlKetQua.Controls.Add(lblKetQua);
        pnlKetQua.Location = new Point(16, 390);
        pnlKetQua.Name = "pnlKetQua";
        pnlKetQua.Size = new Size(658, 234);
        pnlKetQua.TabIndex = 3;

        lblKetQua.AutoSize = true;
        lblKetQua.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblKetQua.Location = new Point(14, 14);
        lblKetQua.Name = "lblKetQua";
        lblKetQua.Size = new Size(162, 19);
        lblKetQua.TabIndex = 0;
        lblKetQua.Text = "Phản hồi từ Server";

        btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnXoa.BackColor = Color.FromArgb(241, 246, 249);
        btnXoa.Cursor = Cursors.Hand;
        btnXoa.FlatAppearance.BorderColor = Color.FromArgb(215, 226, 233);
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnXoa.ForeColor = Color.FromArgb(17, 42, 63);
        btnXoa.Location = new Point(564, 10);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(78, 28);
        btnXoa.TabIndex = 1;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;

        rtbKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbKetQua.BackColor = Color.White;
        rtbKetQua.BorderStyle = BorderStyle.None;
        rtbKetQua.DetectUrls = false;
        rtbKetQua.Font = new Font("Segoe UI", 10F);
        rtbKetQua.Location = new Point(14, 46);
        rtbKetQua.Name = "rtbKetQua";
        rtbKetQua.ReadOnly = true;
        rtbKetQua.Size = new Size(628, 174);
        rtbKetQua.TabIndex = 2;
        rtbKetQua.Text = "";

        // FormClient1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        ClientSize = new Size(690, 640);
        Controls.Add(pnlKetQua);
        Controls.Add(pnlChucNang);
        Controls.Add(pnlKetNoi);
        Controls.Add(pnlTieuDe);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(560, 560);
        Name = "FormClient1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 1  •  TCP Client";
        pnlTieuDe.ResumeLayout(false);
        pnlTieuDe.PerformLayout();
        pnlKetNoi.ResumeLayout(false);
        pnlKetNoi.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).EndInit();
        pnlChucNang.ResumeLayout(false);
        pnlChucNang.PerformLayout();
        pnlKetQua.ResumeLayout(false);
        pnlKetQua.PerformLayout();
        ResumeLayout(false);
    }
}