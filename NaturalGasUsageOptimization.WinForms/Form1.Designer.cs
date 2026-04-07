namespace NaturalGasUsageOptimization.WinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1400, 900);
        MinimumSize = new Size(1200, 800);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Оптимизация расхода природного газа";
    }
}
