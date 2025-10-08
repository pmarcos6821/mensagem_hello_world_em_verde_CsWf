using System;
using System.Drawing;
using System.Windows.Forms;

class HelloWorldForm : Form
{
    public HelloWorldForm()
    {
        this.Text = "Hello World Window";
        this.BackColor = Color.White;

        Font helloFont = new Font("Verdana", 32, FontStyle.Bold | FontStyle.Italic);

        // Mede o tamanho do texto
        using (Graphics g = CreateGraphics())
        {
            SizeF textSize = g.MeasureString("Hello world!", helloFont);
            this.ClientSize = new Size((int)textSize.Width + 20, (int)textSize.Height + 20);
        }

        this.Paint += (sender, e) =>
        {
            e.Graphics.DrawString("Hello world!", helloFont, Brushes.Green, 10, 10);
        };
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new HelloWorldForm());
    }
}
