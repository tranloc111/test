namespace ThucHanh3;

internal sealed partial class FormChinh : Form
{
    private Bai1.FormServer1? server1;
    private Bai2.FormServer2? server2;
    private int soClientChat;

    public FormChinh()
    {
        InitializeComponent();

        Load += (_, _) =>
        {
            if (DesignMode) return;
            GanBieuTuong(this);
            CapNhatThongTinMang();
        };

        btnMoServer1.Click += (_, _) => MoServer1();
        btnMoClient1.Click += (_, _) =>
            MoCuaSo(new Bai1.FormClient1(txtIp1.Text.Trim(), (int)numCong1.Value));
        btnMoServer2.Click += (_, _) => MoServer2();
        btnMoClient2.Click += (_, _) =>
            MoCuaSo(new Bai2.FormClient2(txtIp2.Text.Trim(), (int)numCong2.Value, $"Client{++soClientChat}"));

        chkLan1.CheckedChanged += (_, _) => CapNhatThongTinMang();
        chkLan2.CheckedChanged += (_, _) => CapNhatThongTinMang();
        numCong1.ValueChanged += (_, _) => CapNhatThongTinMang();
        numCong2.ValueChanged += (_, _) => CapNhatThongTinMang();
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
