namespace WinFormsOOP
{
    partial class FormName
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
            textBox1 = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(168, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(400, 31);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDark;
            button1.ForeColor = SystemColors.ControlText;
            button1.Location = new Point(588, 60);
            button1.Name = "button1";
            button1.Size = new Size(134, 45);
            button1.TabIndex = 1;
            button1.Text = "แยกชื่อ-สกุล";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 70);
            label1.Name = "label1";
            label1.Size = new Size(117, 25);
            label1.TabIndex = 2;
            label1.Text = "ชื่อสกุลแบบเต็ม";
            // 
            // label2
            // 
            label2.BackColor = SystemColors.ControlLightLight;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Location = new Point(168, 131);
            label2.Name = "label2";
            label2.Size = new Size(268, 34);
            label2.TabIndex = 3;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.ControlLightLight;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Location = new Point(168, 180);
            label3.Name = "label3";
            label3.Size = new Size(268, 34);
            label3.TabIndex = 4;
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ControlLightLight;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Location = new Point(168, 230);
            label4.Name = "label4";
            label4.Size = new Size(268, 34);
            label4.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(73, 132);
            label5.Name = "label5";
            label5.Size = new Size(79, 25);
            label5.TabIndex = 6;
            label5.Text = "คำนำหน้า";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(119, 181);
            label6.Name = "label6";
            label6.Size = new Size(33, 25);
            label6.TabIndex = 7;
            label6.Text = "ชื่อ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(110, 230);
            label7.Name = "label7";
            label7.Size = new Size(42, 25);
            label7.TabIndex = 8;
            label7.Text = "สกุล";
            // 
            // FormName
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(787, 341);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FormName";
            Text = "โปรแกรมแยกส่วน ชื่อ-สกุล";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}