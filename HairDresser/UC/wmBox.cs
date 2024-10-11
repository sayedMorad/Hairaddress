using System;
using System.Windows.Forms;

namespace UserControls
{
    public class wmBox : TextBox
    {

        public string EmptyStringText
        {
            get;
            set;
        }

        public wmBox()
        {
            KeyDown += new System.Windows.Forms.KeyEventHandler(_KeyDown);
            Leave += new System.EventHandler(_Leave);
        }

        private void _KeyDown(object sender, KeyEventArgs e)
        {
            if (Text == this.EmptyStringText)
            {
                Text = string.Empty;
                ForeColor = System.Drawing.Color.Black;

            }
        }

        private void _Leave(object sender, EventArgs e)
        {
            if (Text == string.Empty)
            {
                Text = EmptyStringText;
                ForeColor = System.Drawing.Color.DarkGray;

            }
        }

    }

    public class pwdBox : wmBox
    {
      


        protected override void OnKeyDown(KeyEventArgs e)
        {
            Keys k = e.KeyCode;
            if (Text == this.EmptyStringText)
            {
                UseSystemPasswordChar = true;
                ForeColor = System.Drawing.Color.Black;
                string key = new System.Windows.Forms.KeysConverter().ConvertToString(k);

                Text = key;

                this.Select(1, 1);
            }
        }

        protected override void OnLeave(EventArgs e)
        {
            if (Text == string.Empty)
            {
                Text = EmptyStringText;
                ForeColor = System.Drawing.Color.DarkGray;
                UseSystemPasswordChar = false;

            }
        }
    }
}
