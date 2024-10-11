using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.UC
{
    public partial class RedPointDraw : Component
    {
        /// <summary>
        /// Get: Dictionary of bound Controls which become a RedPoint with number of notifications
        /// </summary>
        /// 
        public Dictionary<Control, int> Controls { get; }

        /// <summary>
        /// 
        /// </summary>
        /// 


        public RedPointDraw()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// 

        public RedPointDraw(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
            Controls = new Dictionary<Control, int>();

        }
        /// Draws a RedPoint to all 
        /// </summary>
        public void ActivateRedPoint()
        {
            foreach (Control control in Controls.Keys)
            {
                control.Paint += Control_Paint;
            }
        }
        private void Control_Paint(object sender, PaintEventArgs e)
        {
            int count;
            var control = sender as Control;

            if (control != null &&
                Controls.TryGetValue(control, out count))
            {
                using (Pen pen = new Pen(Color.Red, 4))
                {
                    Rectangle rectangle = new Rectangle(e.ClipRectangle.X +5, 0, 13, 13);
                    //Rectangle rectangle = new Rectangle(e.ClipRectangle.X + e.ClipRectangle.Width - 10, 0, 10, 10);
                    e.Graphics.DrawEllipse(pen, rectangle);
                    e.Graphics.FillEllipse(new SolidBrush(Color.Red), rectangle);
                    e.Graphics.DrawString(count.ToString(), new Font(new FontFamily("Times New Roman"), 10), new SolidBrush(Color.White),
                        rectangle.X,
                        rectangle.Y);
                }
            }

        }
    }
}
