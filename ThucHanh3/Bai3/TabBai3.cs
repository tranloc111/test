namespace ThucHanh3.Bai3;

internal sealed partial class TabBai3 : UserControl
{
    public TabBai3()
    {
        InitializeComponent();
    }

    public void DonDep()
    {
        agent.Dung();
        controller.Ngat();
    }
}
