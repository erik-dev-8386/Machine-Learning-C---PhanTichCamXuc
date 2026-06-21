using System;
using System.Windows.Forms;

namespace CamXucApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Hàm này sẽ tự động chạy khi bạn bấm nút "Xem kết quả"
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu chữ từ ô nhập liệu (textBox1)
            var sampleData = new CamXucModel.ModelInput()
            {
                Col0 = textBox1.Text
            };

            // 2. Chạy model ML.NET để dự đoán kết quả
            var result = CamXucModel.Predict(sampleData);

            // 3. Hiển thị phần trăm lên 2 nhãn label3 và label4
            label3.Text = "Tin này " + Math.Round(result.Score[0] * 100, 2) + "% tích cực";
            label4.Text = "Tin này " + Math.Round(result.Score[1] * 100, 2) + "% tiêu cực";
        }
    }
}