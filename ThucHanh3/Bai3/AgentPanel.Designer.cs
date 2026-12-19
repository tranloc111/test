namespace ThucHanh3.Bai3;

partial class AgentPanel
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlNen = null!;
    private Label lblTieuDe = null!;
    private Label lblCong = null!;
    private NumericUpDown numCong = null!;
    private Button btnBatAgent = null!;
    private Button btnDungAgent = null!;
    private Label lblTrangThai = null!;
    private Panel pnlTuyChon = null!;
    private Label lblTieuDeTuyChon = null!;
    private CheckBox chkLan = null!;
    private Button btnCaiDatRdp = null!;
    private Label lblIpLan = null!;
    private Label lblGhiChu = null!;
    private Panel pnlNhatKy = null!;
    private Label lblNhatKy = null!;
    private RichTextBox rtbNhatKy = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Dung();
            boGhiPhim.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlNen = new Panel();
        lblTieuDe = new Label();
        lblCong = new Label();
        numCong = new NumericUpDown();
        btnBatAgent = new Button();
        btnDungAgent = new Button();
        lblTrangThai = new Label();
        pnlTuyChon = new Panel();
        lblGhiChu = new Label();
        lblIpLan = new Label();
        btnCaiDatRdp = new Button();
        chkLan = new CheckBox();
        lblTieuDeTuyChon = new Label();
        pnlNhatKy = new Panel();
        rtbNhatKy = new RichTextBox();
        lblNhatKy = new Label();
        pnlNen.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).BeginInit();
        pnlTuyChon.SuspendLayout();
        pnlNhatKy.SuspendLayout();
        SuspendLayout();

        // pnlNen
        pnlNen.BackColor = Color.White;
        pnlNen.BorderStyle = BorderStyle.FixedSingle;
        pnlNen.Controls.Add(pnlNhatKy);
        pnlNen.Controls.Add(pnlTuyChon);
        pnlNen.Controls.Add(lblTrangThai);
        pnlNen.Controls.Add(btnDungAgent);
        pnlNen.Controls.Add(btnBatAgent);
        pnlNen.Controls.Add(numCong);
        pnlNen.Controls.Add(lblCong);
        pnlNen.Controls.Add(lblTieuDe);
        pnlNen.Dock = DockStyle.Fill;
        pnlNen.Location = new Point(0, 0);
        pnlNen.Name = "pnlNen";
        pnlNen.Size = new Size(390, 680);
        pnlNen.TabIndex = 0;

        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(17, 42, 63);
        lblTieuDe.Location = new Point(14, 12);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(254, 19);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "AGENT - Bài 3 (máy bị điều khiển)";

        lblCong.AutoSize = true;
        lblCong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCong.Location = new Point(14, 48);
        lblCong.Name = "lblCong";
        lblCong.Size = new Size(44, 17);
        lblCong.TabIndex = 1;
        lblCong.Text = "TCP:";

        numCong.Font = new Font("Segoe UI", 10.5F);
        numCong.Location = new Point(62, 44);
        numCong.Maximum = new decimal([65535, 0, 0, 0]);
        numCong.Minimum = new decimal([1, 0, 0, 0]);
        numCong.Name = "numCong";
        numCong.Size = new Size(76, 26);
        numCong.TabIndex = 2;
        numCong.Value = new decimal([9001, 0, 0, 0]);

        btnBatAgent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnBatAgent.BackColor = Color.FromArgb(0, 118, 105);
        btnBatAgent.Cursor = Cursors.Hand;
        btnBatAgent.FlatAppearance.BorderSize = 0;
        btnBatAgent.FlatStyle = FlatStyle.Flat;
        btnBatAgent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBatAgent.ForeColor = Color.White;
        btnBatAgent.Location = new Point(146, 41);
        btnBatAgent.Name = "btnBatAgent";
        btnBatAgent.Size = new Size(134, 32);
        btnBatAgent.TabIndex = 3;
        btnBatAgent.Text = "Khởi động agent";
        btnBatAgent.UseVisualStyleBackColor = false;

        btnDungAgent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDungAgent.BackColor = Color.FromArgb(176, 50, 63);
        btnDungAgent.Cursor = Cursors.Hand;
        btnDungAgent.Enabled = false;
        btnDungAgent.FlatAppearance.BorderSize = 0;
        btnDungAgent.FlatStyle = FlatStyle.Flat;
        btnDungAgent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDungAgent.ForeColor = Color.White;
        btnDungAgent.Location = new Point(286, 41);
        btnDungAgent.Name = "btnDungAgent";
        btnDungAgent.Size = new Size(88, 32);
        btnDungAgent.TabIndex = 4;
        btnDungAgent.Text = "Dừng agent";
        btnDungAgent.UseVisualStyleBackColor = false;

        lblTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(79, 101, 120);
        lblTrangThai.Location = new Point(14, 82);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(360, 22);
        lblTrangThai.TabIndex = 5;
        lblTrangThai.Text = "Chưa chạy";

        // pnlTuyChon
        pnlTuyChon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlTuyChon.BackColor = Color.FromArgb(241, 246, 249);
        pnlTuyChon.BorderStyle = BorderStyle.FixedSingle;
        pnlTuyChon.Controls.Add(lblGhiChu);
        pnlTuyChon.Controls.Add(lblIpLan);
        pnlTuyChon.Controls.Add(btnCaiDatRdp);
        pnlTuyChon.Controls.Add(chkLan);
        pnlTuyChon.Controls.Add(lblTieuDeTuyChon);
        pnlTuyChon.Location = new Point(14, 112);
        pnlTuyChon.Name = "pnlTuyChon";
        pnlTuyChon.Size = new Size(360, 308);
        pnlTuyChon.TabIndex = 6;

        lblTieuDeTuyChon.AutoSize = true;
        lblTieuDeTuyChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTieuDeTuyChon.Location = new Point(10, 10);
        lblTieuDeTuyChon.Name = "lblTieuDeTuyChon";
        lblTieuDeTuyChon.Size = new Size(105, 17);
        lblTieuDeTuyChon.TabIndex = 0;
        lblTieuDeTuyChon.Text = "Agent TCP và Windows Remote Desktop";

        chkLan.AutoSize = true;
        chkLan.Checked = true;
        chkLan.CheckState = CheckState.Checked;
        chkLan.Cursor = Cursors.Hand;
        chkLan.Font = new Font("Segoe UI", 9F);
        chkLan.Location = new Point(10, 34);
        chkLan.Name = "chkLan";
        chkLan.Size = new Size(239, 19);
        chkLan.TabIndex = 1;
        chkLan.Text = "Cho phép kết nối Agent TCP trong LAN";
        chkLan.UseVisualStyleBackColor = true;

        btnCaiDatRdp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnCaiDatRdp.BackColor = Color.FromArgb(222, 246, 240);
        btnCaiDatRdp.Cursor = Cursors.Hand;
        btnCaiDatRdp.FlatAppearance.BorderSize = 0;
        btnCaiDatRdp.FlatStyle = FlatStyle.Flat;
        btnCaiDatRdp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCaiDatRdp.ForeColor = Color.FromArgb(0, 118, 105);
        btnCaiDatRdp.Location = new Point(10, 266);
        btnCaiDatRdp.Name = "btnCaiDatRdp";
        btnCaiDatRdp.Size = new Size(338, 30);
        btnCaiDatRdp.TabIndex = 4;
        btnCaiDatRdp.Text = "Mở cài đặt Remote Desktop";
        btnCaiDatRdp.UseVisualStyleBackColor = false;

        lblIpLan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblIpLan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIpLan.ForeColor = Color.FromArgb(0, 118, 105);
        lblIpLan.Location = new Point(10, 60);
        lblIpLan.Name = "lblIpLan";
        lblIpLan.Size = new Size(338, 20);
        lblIpLan.TabIndex = 3;
        lblIpLan.Text = "IP LAN máy này: 127.0.0.1";

        lblGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblGhiChu.Font = new Font("Segoe UI", 8.5F);
        lblGhiChu.ForeColor = Color.FromArgb(79, 101, 120);
        lblGhiChu.Location = new Point(10, 88);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Size = new Size(338, 168);
        lblGhiChu.TabIndex = 4;
        lblGhiChu.Text = "Agent TCP (mặc định 9001) nhận lệnh hệ thống và keylog của phiên người dùng này.\r\n\r\nDesktop dùng Windows Remote Desktop (RDP), mặc định cổng 3389. Bật Settings > System > Remote Desktop trên máy bị điều khiển (Windows Pro/Enterprise/Education/Server).\r\n\r\nDùng tài khoản có mật khẩu và quyền Remote Desktop. Nếu Firewall chặn, cho phép các cổng tương ứng.";

        // pnlNhatKy
        pnlNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlNhatKy.BackColor = Color.White;
        pnlNhatKy.BorderStyle = BorderStyle.FixedSingle;
        pnlNhatKy.Controls.Add(rtbNhatKy);
        pnlNhatKy.Controls.Add(lblNhatKy);
        pnlNhatKy.Location = new Point(14, 430);
        pnlNhatKy.Name = "pnlNhatKy";
        pnlNhatKy.Size = new Size(360, 236);
        pnlNhatKy.TabIndex = 7;

        lblNhatKy.AutoSize = true;
        lblNhatKy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNhatKy.Location = new Point(10, 10);
        lblNhatKy.Name = "lblNhatKy";
        lblNhatKy.Size = new Size(97, 17);
        lblNhatKy.TabIndex = 0;
        lblNhatKy.Text = "Nhật ký agent";

        rtbNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbNhatKy.BackColor = Color.White;
        rtbNhatKy.BorderStyle = BorderStyle.None;
        rtbNhatKy.DetectUrls = false;
        rtbNhatKy.Font = new Font("Segoe UI", 9.5F);
        rtbNhatKy.Location = new Point(10, 34);
        rtbNhatKy.Name = "rtbNhatKy";
        rtbNhatKy.ReadOnly = true;
        rtbNhatKy.Size = new Size(338, 190);
        rtbNhatKy.TabIndex = 1;
        rtbNhatKy.Text = "";

        // AgentPanel
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        Controls.Add(pnlNen);
        Font = new Font("Segoe UI", 9.5F);
        Name = "AgentPanel";
        Size = new Size(390, 680);
        pnlNen.ResumeLayout(false);
        pnlNen.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCong).EndInit();
        pnlTuyChon.ResumeLayout(false);
        pnlTuyChon.PerformLayout();
        pnlNhatKy.ResumeLayout(false);
        pnlNhatKy.PerformLayout();
        ResumeLayout(false);
    }
}
