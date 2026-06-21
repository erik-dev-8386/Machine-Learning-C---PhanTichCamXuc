namespace CamXucApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(21, 34);
            label1.Name = "label1";
            label1.Size = new Size(201, 20);
            label1.TabIndex = 0;
            label1.Text = "Nhập review của khách hàng:";

            // textBox1
            textBox1.Location = new Point(37, 67);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(535, 27);
            textBox1.TabIndex = 1;

            // button1
            button1.Location = new Point(37, 114);
            button1.Name = "button1";
            button1.Size = new Size(200, 48);
            button1.TabIndex = 2;
            button1.Text = "Xem kết quả";
            button1.UseVisualStyleBackColor = true;
            button1.Click += new EventHandler(button1_Click); // Kích hoạt sự kiện bấm nút

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(46, 206);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 3;
            label2.Text = "Kết quả:";

            // label3 (Tích cực)
            label3.Location = new Point(135, 206);
            label3.Name = "label3";
            label3.Size = new Size(236, 22);
            label3.TabIndex = 4;
            label3.Text = "Tin này --% tích cực";

            // label4 (Tiêu cực)
            label4.Location = new Point(135, 238);
            label4.Name = "label4";
            label4.Size = new Size(236, 22);
            label4.TabIndex = 5;
            label4.Text = "Tin này --% tiêu cực";

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 350);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "ThanhDT-Machine Learning";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}