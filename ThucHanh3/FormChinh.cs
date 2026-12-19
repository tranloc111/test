namespace ThucHanh3;

internal sealed partial class FormChinh : Form
{
    private Bai1.FormServer1? server1;
    private Bai2.FormServer2? server2;
    private int soClientChat;

    public FormChinh()
    {
        InitializeComponent();

        Load += FormChinh_Load;
        btnMoServer1.Click += BtnMoServer1_Click;
        btnMoClient1.Click += BtnMoClient1_Click;
        btnMoServer2.Click += BtnMoServer2_Click;
        btnMoClient2.Click += BtnMoClient2_Click;

        chkLan1.CheckedChanged += KhiCauHinhMangThayDoi;
        chkLan2.CheckedChanged += KhiCauHinhMangThayDoi;
        numCong1.ValueChanged += KhiCauHinhMangThayDoi;
        numCong2.ValueChanged += KhiCauHinhMangThayDoi;
    }

    private void FormChinh_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        GanBieuTuong(this);
        CapNhatThongTinMang();
    }

    private void BtnMoServer1_Click(object? sender, EventArgs e)
    {
        MoServer1();
    }

    private void BtnMoClient1_Click(object? sender, EventArgs e)
    {
        var client = new Bai1.FormClient1(
            txtIp1.Text.Trim(),
            (int)numCong1.Value);
        MoCuaSo(client);
    }

    private void BtnMoServer2_Click(object? sender, EventArgs e)
    {
        MoServer2();
    }

    private void BtnMoClient2_Click(object? sender, EventArgs e)
    {
        soClientChat++;
        string tenClient = $"Client{soClientChat}";
        var client = new Bai2.FormClient2(
            txtIp2.Text.Trim(),
            (int)numCong2.Value,
            tenClient);
        MoCuaSo(client);
    }

    private void KhiCauHinhMangThayDoi(object? sender, EventArgs e)
    {
        CapNhatThongTinMang();
    }

    private void MoServer1()
    {
        if (server1 == null || server1.IsDisposed)
        {
            server1 = new Bai1.FormServer1((int)numCong1.Value, chkLan1.Checked);
            MoCuaSo(server1);
        }
        else HienCuaSo(server1);
    }

    private void MoServer2()
    {
        if (server2 == null || server2.IsDisposed)
        {
            server2 = new Bai2.FormServer2((int)numCong2.Value, chkLan2.Checked);
            MoCuaSo(server2);
        }
        else HienCuaSo(server2);
    }

    private void MoCuaSo(Form cuaSo)
    {
        cuaSo.Show(this);
    }

    private static void HienCuaSo(Form cuaSo)
    {
        if (cuaSo.WindowState == FormWindowState.Minimized)
            cuaSo.WindowState = FormWindowState.Normal;
        cuaSo.Activate();
    }

    private void CapNhatThongTinMang()
    {
        string ipLan = DiaChiLan();
        lblThongTinMang1.Text = $"Cổng: {numCong1.Value} • IP máy này: {(chkLan1.Checked ? ipLan : "127.0.0.1")}";
        lblThongTinMang2.Text = $"Cổng: {numCong2.Value} • IP máy này: {(chkLan2.Checked ? ipLan : "127.0.0.1")}";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel) return;

        tabBai3.DonDep();
        foreach (var cuaSo in OwnedForms)
            cuaSo.Close();
    }
}
