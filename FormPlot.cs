using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RoundPlot
{
    public partial class FormPlot : Form
    {
        Bitmap _bitmap = null;
        List<PointF> _points = new List<PointF>();
        PointF _pt = new PointF(0, 0);
        double _angle = 0;
        long _StartTick = DateTime.Now.Ticks;

        public FormPlot()
        {
            InitializeComponent();

            _bitmap = new Bitmap(controlView1.Width, controlView1.Height);
        }

        private void DrawPlot()
        {
            if (_points.Count < 2)
                return;

            Graphics gr = Graphics.FromImage(_bitmap);
            gr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            gr.Transform = new System.Drawing.Drawing2D.Matrix(1, 0, 0, 1, -_pt.X + _bitmap.Width / 2, -_pt.Y + _bitmap.Height / 2);

            gr.Clear(Color.Black);

            gr.DrawLines(Pens.White, _points.ToArray());

        }
        private void controlView1_Paint(object sender, PaintEventArgs e)
        {
            DrawPlot();
            e.Graphics.DrawImageUnscaled(_bitmap, 0, 0);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            _angle += Math.Cos((double)(DateTime.Now.Ticks - _StartTick) / (100 * trackBar1.Value)) * trackBar2.Value / 100;
            _pt.X += (float)Math.Cos(_angle) * 4;
            _pt.Y += (float)Math.Sin(_angle) * 4;

            _points.Add(_pt);
            if (_points.Count > 1000)
                _points.RemoveAt(0);

            Refresh();
        }
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }
        private void FormPlot_SizeChanged(object sender, EventArgs e)
        {
            if (_bitmap != null)
                _bitmap.Dispose();

            _bitmap = new Bitmap(controlView1.Width, controlView1.Height);
            Refresh();
        }
    }
}
