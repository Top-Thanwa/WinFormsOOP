using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsOOP
{
    public partial class FormName : Form
    {
        public FormName()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string strName = textBox1.Text;
            PersonName p = new PersonName();
            p.fullname = strName;
            p.splitName();
            label2.Text = p.title;
            label3.Text = p.fname;
            label4.Text = p.lname;
        }
    }
}
