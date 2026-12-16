namespace ThucHanh3.Bai3;

partial class TabBai3
{
    private System.ComponentModel.IContainer components = null!;
    private SplitContainer splitChinh = null!;
    private AgentPanel agent = null!;
    private ControllerPanel controller = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            agent?.Dung();
            controller?.Ngat();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        splitChinh = new SplitContainer();
        agent = new AgentPanel();
        controller = new ControllerPanel();
        ((System.ComponentModel.ISupportInitialize)splitChinh).BeginInit();
        splitChinh.Panel1.SuspendLayout();
        splitChinh.Panel2.SuspendLayout();
        splitChinh.SuspendLayout();
        SuspendLayout();

        // splitChinh
        splitChinh.Dock = DockStyle.Fill;
        splitChinh.FixedPanel = FixedPanel.Panel1;
        splitChinh.Location = new Point(10, 10);
        splitChinh.Name = "splitChinh";
        splitChinh.Panel1MinSize = 360;
        splitChinh.Panel2MinSize = 620;
        splitChinh.Size = new Size(1250, 680);
        splitChinh.SplitterDistance = 390;
        splitChinh.SplitterWidth = 10;
        splitChinh.TabIndex = 0;

        // agent
        agent.BackColor = Color.FromArgb(241, 246, 249);
        agent.Dock = DockStyle.Fill;
        agent.Font = new Font("Segoe UI", 9.5F);
        agent.Location = new Point(0, 0);
        agent.Name = "agent";
        agent.Size = new Size(390, 680);
        agent.TabIndex = 0;
        splitChinh.Panel1.Controls.Add(agent);

        // controller
        controller.BackColor = Color.FromArgb(241, 246, 249);
        controller.Dock = DockStyle.Fill;
        controller.Font = new Font("Segoe UI", 9.5F);
        controller.Location = new Point(0, 0);
        controller.Name = "controller";
        controller.Size = new Size(850, 680);
        controller.TabIndex = 0;
        splitChinh.Panel2.Controls.Add(controller);

        // TabBai3
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 246, 249);
        Controls.Add(splitChinh);
        Name = "TabBai3";
        Padding = new Padding(10);
        Size = new Size(1270, 700);
        splitChinh.Panel1.ResumeLayout(false);
        splitChinh.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitChinh).EndInit();
        splitChinh.ResumeLayout(false);
        ResumeLayout(false);
    }
}
