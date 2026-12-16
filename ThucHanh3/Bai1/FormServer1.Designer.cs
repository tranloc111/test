namespace ThucHanh3.Bai1;

partial class FormServer1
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
    private Panel pnlNhatKy = null!;
    private Label lblDemClient = null!;
    private Button btnXoaNhatKy = null!;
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
        pnlNhatKy = new Panel();
        lblDemClient = new Label();
        btnXoaNhatKy = new Button();
        rtbNhatKy = new RichTextBox();
        pnlTieuDe.SuspendLayout();
        pnlKetNoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).BeginInit();
        pnlNhatKy.SuspendLayout();
        SuspendLayout();

        // pnlTieuDe
        pnlTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlTieuDe.BackColor = Color.FromArgb(241, 246, 249);
        pnlTieuDe.Controls.Add(lblPhuDe);
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Location = new Point(16, 10);
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Size = new Size(648, 42);
        pnlTieuDe.TabIndex = 0;

        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(17, 42, 63);
        lblTieuDe.Location = new Point(0, 6);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(128, 28);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "TCP Server";

        lblPhuDe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPhuDe.AutoSize = true;
        lblPhuDe.Font = new Font("Segoe UI", 9.5F);
        lblPhuDe.ForeColor = Color.FromArgb(79, 101, 120);
        lblPhuDe.Location = new Point(495, 13);
        lblPhuDe.Name = "lblPhuDe";
        lblPhuDe.Size = new Size(150, 17);
        lblPhuDe.TabIndex = 1;
        lblPhuDe.Text = "Bài 1   /   Máy chủ TCP";

        // pnlKetNoi
        pnlKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlKetNoi.BackColor = Color.White;
        pnlKetNoi.BorderStyle = BorderStyle.FixedSingle;
        pnlKetNoi.Controls.Add(lblTrangThai);
        pnlKetNoi.Controls.Add(btnBatTat);
        pnlKetNoi.Controls.Add(chkLan);
        pnlKetNoi.Controls.Add(numCong);
        pnlKetNoi.Controls.Add(lblCong);
        pnlKetNoi.Location = new Point(16, 58);
        pnlKetNoi.Name = "pnlKetNoi";
        pnlKetNoi.Size = new Size(648, 104);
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
        numCong.Value = new decimal(new int[] { 9001, 0, 0, 0 });

        chkLan.AutoSize = true;
        chkLan.Cursor = Cursors.Hand;
        chkLan.Font = new Font("Segoe UI", 9.5F);
        chkLan.ForeColor = Color.FromArgb(17, 42, 63);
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
        btnBatTat.Location = new Point(494, 24);
        btnBatTat.Name = "btnBatTat";
        btnBatTat.Size = new Size(138, 38);
        btnBatTat.TabIndex = 3;
        btnBatTat.Text = "Bật Server";
        btnBatTat.UseVisualStyleBackColor = false;

        lblTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(79, 101, 120);
        lblTrangThai.Location = new Point(14, 70);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(618, 22);
        lblTrangThai.TabIndex = 4;
        lblTrangThai.Text = "Server chưa bật";

        // pnlNhatKy
        pnlNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlNhatKy.BackColor = Color.White;
        pnlNhatKy.BorderStyle = BorderStyle.FixedSingle;
        pnlNhatKy.Controls.Add(rtbNhatKy);
        pnlNhatKy.Controls.Add(btnXoaNhatKy);
        pnlNhatKy.Controls.Add(lblDemClient);
        pnlNhatKy.Location = new Point(16, 174);
        pnlNhatKy.Name = "pnlNhatKy";
        pnlNhatKy.Size = new Size(648, 330);
        pnlNhatKy.TabIndex = 2;

        lblDemClient.AutoSize = true;
        lblDemClient.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDemClient.ForeColor = Color.FromArgb(0, 118, 105);
        lblDemClient.Location = new Point(14, 16);
        lblDemClient.Name = "lblDemClient";
        lblDemClient.Size = new Size(165, 19);
        lblDemClient.TabIndex = 0;
        lblDemClient.Text = "0 Client đang kết nối";

        btnXoaNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnXoaNhatKy.BackColor = Color.FromArgb(241, 246, 249);
        btnXoaNhatKy.Cursor = Cursors.Hand;
        btnXoaNhatKy.FlatAppearance.BorderColor = Color.FromArgb(215, 226, 233);
        btnXoaNhatKy.FlatStyle = FlatStyle.Flat;
        btnXoaNhatKy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnXoaNhatKy.ForeColor = Color.FromArgb(17, 42, 63);
        btnXoaNhatKy.Location = new Point(530, 10);
        btnXoaNhatKy.Name = "btnXoaNhatKy";
        btnXoaNhatKy.Size = new Size(102, 30);
        btnXoaNhatKy.TabIndex = 1;
        btnXoaNhatKy.Text = "Xóa nhật ký";
        btnXoaNhatKy.UseVisualStyleBackColor = false;

        rtbNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbNhatKy.BackColor = Color.White;
        rtbNhatKy.BorderStyle = BorderStyle.None;
        rtbNhatKy.DetectUrls = false;
        rtbNhatKy.Font = new Font("Segoe UI", 10F);
        rtbNhatKy.Location = new Point(14, 50);
        rtbNhatKy.Name = "rtbNhatKy";
        rtbNhatKy.ReadOnly = true;
        rtbNhatKy.Size = new Size(618, 266);
        rtbNhatKy.TabIndex = 2;
        rtbNhatKy.Text = "";

        // FormServer1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        ClientSize = new Size(680, 520);
        Controls.Add(pnlNhatKy);
        Controls.Add(pnlKetNoi);
        Controls.Add(pnlTieuDe);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(560, 420);
        Name = "FormServer1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 1  •  TCP Server";
        pnlTieuDe.ResumeLayout(false);
        pnlTieuDe.PerformLayout();
        pnlKetNoi.ResumeLayout(false);
        pnlKetNoi.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).EndInit();
        pnlNhatKy.ResumeLayout(false);
        pnlNhatKy.PerformLayout();
        ResumeLayout(false);
    }
}