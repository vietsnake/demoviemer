using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Drawing;
using System.Windows.Forms;



namespace demo_viemer
{
    public partial class Form1 : Form
    {
        Image<Gray, float> originalImage;
        Image<Gray, float> noisyImage;

        public Form1()
        {
            InitializeComponent();
            btnLoadImage.Click += btnLoadImage_Click;
            btnAddNoise.Click += btnAddNoise_Click;
            btnWiener.Click += btnWiener_Click;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PictureBoxOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            PictureBoxNoisy.SizeMode = PictureBoxSizeMode.StretchImage;
            PictureBoxFiltered.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff";
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                // Load ảnh màu
                var colorImg = new Image<Bgr, byte>(ofd.FileName);

                // Convert sang grayscale byte (hiển thị dễ)
                var grayByte = colorImg.Convert<Gray, byte>();

                // Convert sang grayscale float (xử lý toán học)
                originalImage = grayByte.Convert<Gray, float>();

                PictureBoxOriginal.Image = grayByte.ToBitmap();
            }
        }

        private void btnAddNoise_Click(object sender, EventArgs e)
        {
            if(originalImage == null)
            {
                MessageBox.Show("Vui lòng tải ảnh trước!");
                return;
            }
            Random rand = new Random();
            noisyImage = originalImage.CopyBlank();
            
            for(int y = 0; y < originalImage.Height; y++)
            {
                for(int x = 0; x < originalImage.Width; x++)
                {
        float pixel = originalImage.Data[y, x, 0];
        float noise = (float)(rand.NextDouble() * 10 - 5); // nhiễu [-5, 5]
        float noisyPixel = pixel + noise;
        noisyPixel = Math.Max(0, Math.Min(255, noisyPixel)); // Clamp về 0-255
        noisyImage.Data[y, x, 0] = noisyPixel;
                }
            }
            PictureBoxNoisy.Image = noisyImage.Convert<Gray, byte>().ToBitmap();
        }

        private void btnWiener_Click(object sender, EventArgs e)
        {
            if(noisyImage == null)
            {
                MessageBox.Show("Vui lòng thêm nhiễu trước!");
                return;
            }
            int windowSize = 5;
            var result = WienerFilter(noisyImage, windowSize);
            PictureBoxFiltered.Image = result.Convert<Gray, byte>().ToBitmap();

        }
        private Image<Gray, float> WienerFilter(Image<Gray, float> input, int windowSize)
        {
            var mean = input.SmoothBlur(windowSize, windowSize);
            var meanSq = input.Mul(input).SmoothBlur(windowSize, windowSize);
            var varlocal = meanSq - mean.Mul(mean);

            double noiseVar = 0.01;

            var denom = varlocal + noiseVar;
            var ratio = new Image<Gray, float>(input.Size);
            CvInvoke.Divide(varlocal, denom, ratio); // Tương đương varLocal / (varLocal + noiseVar)

            var result = mean +(input - mean).Mul(ratio);

            return result;
        }
        private void PictureBoxOriginal_Click(object sender, EventArgs e)
{
    // Ví dụ hiện thông báo
    MessageBox.Show("Click vào ảnh gốc");
}

private void PictureBoxNoisy_Click(object sender, EventArgs e)
{
    MessageBox.Show("Click vào ảnh nhiễu");
}

private void PictureBoxFiltered_Click(object sender, EventArgs e)
{
    MessageBox.Show("Click vào ảnh sau lọc Wiener");
}

    }

}
