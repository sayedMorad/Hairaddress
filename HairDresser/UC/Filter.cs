using System;
using System.Drawing;
using System.Windows.Forms;



namespace UserControls
{
    public class Filter : UserControl
    {
        TextBox textBox = new TextBox();


        public event EventHandler FilterTextChanged;
        public event KeyEventHandler FilterKeyDown;

        public override string Text
        {
            get { return textBox.Text; }
            set { textBox.Text = value; }
        }
        public string EmptyStringText
        {
            get;
            set;
        }


        public Filter()
        {
            InitializeComponent();
            textBox.KeyDown += new System.Windows.Forms.KeyEventHandler(_KeyDown);
            textBox.Leave += new System.EventHandler(_Leave);
            textBox.TextChanged += new System.EventHandler(textBox_TextChanged);

            this.Paint += new PaintEventHandler(_Paint);
            this.Resize += new EventHandler(_Resize);

            textBox.ForeColor = System.Drawing.Color.DarkGray;
            textBox.BorderStyle = BorderStyle.None;
            this.textBox.Font = new System.Drawing.Font("Times New Roman", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            textBox.AutoSize = false;

            this.Size = new Size(textBox.Width + 3, textBox.Height + 2);
            textBox.Location = new Point(2, 1);
            this.Controls.Add(textBox);


        }

        private void _Resize(object sender, EventArgs e)
        {
            textBox.Size = new Size(this.Width - 3, this.Height - 2);
            textBox.Location = new Point(2, 1);
        }

        private void _Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.Aqua, ButtonBorderStyle.Solid);
            this.Text = EmptyStringText;
        }

        private void _KeyDown(object sender, KeyEventArgs e)
        {
            if (this.FilterKeyDown != null)
                this.FilterKeyDown(this, e);

            if (textBox.Text == this.EmptyStringText)
            {
                textBox.Text = string.Empty;
                textBox.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            if (this.FilterTextChanged != null)
                this.FilterTextChanged(this, e);

            if (textBox.Text == EmptyStringText)
                textBox.ForeColor = System.Drawing.Color.DarkGray;

        }

        private void _Leave(object sender, EventArgs e)
        {
            if (textBox.Text == string.Empty)
            {
                textBox.Text = this.EmptyStringText;
                textBox.ForeColor = System.Drawing.Color.DarkGray;
            }
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {

            if ((specified & BoundsSpecified.Height) == 0 || height == textBox.Height + 2)
            {
                base.SetBoundsCore(x, y, width, textBox.Height + 2, specified);
            }
            else
            {
                return;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Filter
            // 
            this.Font = new System.Drawing.Font("Times New Roman", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Filter";
            this.Size = new System.Drawing.Size(233, 22);
            this.Load += new System.EventHandler(this.FilterBox_Load);
            this.ResumeLayout(false);

        }

        private void FilterBox_Load(object sender, EventArgs e)
        {

        }
    }
}
