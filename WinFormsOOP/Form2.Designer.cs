namespace WinFormsOOP
{
    partial class FormDiscount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtAmount = new TextBox();
            label1 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label2 = new Label();
            btnDiscount = new Button();
            groupBox2 = new GroupBox();
            lblResult = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(btnDiscount);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtAmount);
            groupBox1.Location = new Point(103, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(518, 254);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "ยอดสั่งซื้อสินค้า";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(153, 52);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(185, 31);
            txtAmount.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientInactiveCaption;
            label1.Location = new Point(76, 55);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 1;
            label1.Text = "ยอดซื้อ :";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(153, 105);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(125, 29);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "ไม่เป็นสมาชิก";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(153, 140);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(108, 29);
            radioButton2.TabIndex = 3;
            radioButton2.Text = "เป็นสมาชิก";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 105);
            label2.Name = "label2";
            label2.Size = new Size(122, 25);
            label2.TabIndex = 4;
            label2.Text = "การเป็นสมาชิก :";
            // 
            // btnDiscount
            // 
            btnDiscount.BackColor = SystemColors.Highlight;
            btnDiscount.ForeColor = SystemColors.ControlLightLight;
            btnDiscount.Location = new Point(181, 189);
            btnDiscount.Name = "btnDiscount";
            btnDiscount.Size = new Size(142, 49);
            btnDiscount.TabIndex = 5;
            btnDiscount.Text = "คำนวณส่วนลด";
            btnDiscount.UseVisualStyleBackColor = false;
            btnDiscount.Click += btnDiscount_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.GradientInactiveCaption;
            groupBox2.Controls.Add(lblResult);
            groupBox2.Location = new Point(103, 286);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(518, 254);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "ได้รับส่วนลด";
            // 
            // lblResult
            // 
            lblResult.BackColor = SystemColors.ControlLightLight;
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(39, 36);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(436, 197);
            lblResult.TabIndex = 0;
            // 
            // FormDiscount
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(759, 578);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FormDiscount";
            Text = "โปรแกรมส่วนลด";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtAmount;
        private Label label2;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Button btnDiscount;
        private GroupBox groupBox2;
        private Label lblResult;
    }
}