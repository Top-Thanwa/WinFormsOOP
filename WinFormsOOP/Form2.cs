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
    public partial class FormDiscount : Form
    {
        public FormDiscount()
        {
            InitializeComponent();
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";

            if (double.TryParse(txtAmount.Text, out double amount) && amount > 0)
            {
                //Discount dc = new Discount();
                //dc.Amount = amount;
                //dc.IsMember = radioButton2.Checked;
                Discount dc = new Discount(amount, radioButton2.Checked);
                string level = dc.Level();
                double rate = dc.LevelRate() * 100;
                lblResult.Text = $"ยอดซื้อ: {txtAmount.Text}\n";
                
                if (dc.IsMember && amount >= 500)
                {
                    lblResult.Text += $"ส่วนลดระดับ {level} {rate - 5:0}%\n";
                    lblResult.Text += "ส่วนลดพิเศษสมาชิก +5%\n";
                    lblResult.Text += $"ส่วนลดรวม: {rate:0}%\n";
                }
                else if (level == "None")
                {
                    lblResult.Text += "ไม่ได้รับส่วนลด\n";
                }
                else lblResult.Text += $"ส่วนลดระดับ {level} {rate:0}%\n";

                if (level != "None") 
                {
                    lblResult.Text += $"ส่วนลดที่ได้รับ: {dc.DiscountAmount():0.00} บาท\n";
                }

                lblResult.Text += $"ราคาที่ต้องจ่าย: {dc.NetPrice():0.00} บาท\n";

                string suggestion = dc.Suggestion();
                lblResult.Text += suggestion;
                
                
            }
            else if (amount < 0)
            {
                MessageBox.Show("ยอดซื้อไม่สามารถติดลบได้");
            }
            else MessageBox.Show("กรุณากรอกเป็นตัวเลข");
        }
    }
}
