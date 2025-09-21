namespace demo_viemer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PictureBoxOriginal = new PictureBox();
            PictureBoxNoisy = new PictureBox();
            PictureBoxFiltered = new PictureBox();
            btnLoadImage = new Button();
            btnAddNoise = new Button();
            btnWiener = new Button();
            ((System.ComponentModel.ISupportInitialize)PictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxNoisy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxFiltered).BeginInit();
            SuspendLayout();
            // 
            // PictureBoxOriginal
            // 
            PictureBoxOriginal.BackColor = SystemColors.ActiveCaptionText;
            PictureBoxOriginal.Location = new Point(51, 130);
            PictureBoxOriginal.Name = "PictureBoxOriginal";
            PictureBoxOriginal.Size = new Size(346, 327);
            PictureBoxOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            PictureBoxOriginal.TabIndex = 0;
            PictureBoxOriginal.TabStop = false;
            PictureBoxOriginal.Click += PictureBoxOriginal_Click;
            // 
            // PictureBoxNoisy
            // 
            PictureBoxNoisy.BackColor = Color.Red;
            PictureBoxNoisy.Location = new Point(470, 130);
            PictureBoxNoisy.Name = "PictureBoxNoisy";
            PictureBoxNoisy.Size = new Size(335, 327);
            PictureBoxNoisy.SizeMode = PictureBoxSizeMode.StretchImage;
            PictureBoxNoisy.TabIndex = 1;
            PictureBoxNoisy.TabStop = false;
            PictureBoxNoisy.Click += PictureBoxNoisy_Click;
            // 
            // PictureBoxFiltered
            // 
            PictureBoxFiltered.BackColor = Color.Chartreuse;
            PictureBoxFiltered.Location = new Point(871, 129);
            PictureBoxFiltered.Name = "PictureBoxFiltered";
            PictureBoxFiltered.Size = new Size(341, 328);
            PictureBoxFiltered.SizeMode = PictureBoxSizeMode.StretchImage;
            PictureBoxFiltered.TabIndex = 2;
            PictureBoxFiltered.TabStop = false;
            PictureBoxFiltered.Click += PictureBoxFiltered_Click;
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(187, 524);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(80, 37);
            btnLoadImage.TabIndex = 3;
            btnLoadImage.Text = "Load Image";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // btnAddNoise
            // 
            btnAddNoise.Location = new Point(589, 531);
            btnAddNoise.Name = "btnAddNoise";
            btnAddNoise.Size = new Size(93, 32);
            btnAddNoise.TabIndex = 4;
            btnAddNoise.Text = "Add Noise";
            btnAddNoise.UseVisualStyleBackColor = true;
            btnAddNoise.Click += btnAddNoise_Click;
            // 
            // btnWiener
            // 
            btnWiener.Location = new Point(967, 526);
            btnWiener.Name = "btnWiener";
            btnWiener.Size = new Size(141, 32);
            btnWiener.TabIndex = 5;
            btnWiener.Text = "Apply Wiener Filter";
            btnWiener.UseVisualStyleBackColor = true;
            btnWiener.Click += btnWiener_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1302, 654);
            Controls.Add(btnWiener);
            Controls.Add(btnAddNoise);
            Controls.Add(btnLoadImage);
            Controls.Add(PictureBoxFiltered);
            Controls.Add(PictureBoxNoisy);
            Controls.Add(PictureBoxOriginal);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)PictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxNoisy).EndInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxFiltered).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox PictureBoxOriginal;
        private PictureBox PictureBoxNoisy;
        private PictureBox PictureBoxFiltered;
        private Button btnLoadImage;
        private Button btnAddNoise;
        private Button btnWiener;
    }
}
