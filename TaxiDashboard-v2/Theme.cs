using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TaxiDashboard
{
    // Gives every form the same look
    public static class Theme
    {
        public static void Apply(Form form)
        {
            foreach (Control control in form.Controls)
            {
                if (control is Button button)
                    Round(button);

                if (control is Label label && label.Name == "lblStatus")
                {
                    label.AutoSize = false;
                    label.Size = new Size(320, 90);
                    label.BackColor = Color.AliceBlue;
                    label.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
        }

        private static void Round(Button button)
        {
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;

            int r = 20;
            GraphicsPath shape = new GraphicsPath();
            shape.AddArc(0, 0, r, r, 180, 90);
            shape.AddArc(button.Width - r, 0, r, r, 270, 90);
            shape.AddArc(button.Width - r, button.Height - r, r, r, 0, 90);
            shape.AddArc(0, button.Height - r, r, r, 90, 90);
            shape.CloseFigure();
            button.Region = new Region(shape);
        }
    }
}
