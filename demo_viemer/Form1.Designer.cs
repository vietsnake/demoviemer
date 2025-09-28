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
            trackBarWindowSize = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)PictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxNoisy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxFiltered).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarWindowSize).BeginInit();
            SuspendLayout();
            // 
            // PictureBoxOriginal
            // 
            PictureBoxOriginal.BackColor = Color.Gray;
            PictureBoxOriginal.Location = new Point(58, 173);
            PictureBoxOriginal.Margin = new Padding(3, 4, 3, 4);
            PictureBoxOriginal.Name = "PictureBoxOriginal";
            PictureBoxOriginal.Size = new Size(395, 377);
            PictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBoxOriginal.TabIndex = 0;
            PictureBoxOriginal.TabStop = false;
            PictureBoxOriginal.Click += PictureBoxOriginal_Click;
            // 
            // PictureBoxNoisy
            // 
            PictureBoxNoisy.BackColor = Color.Gray;
            PictureBoxNoisy.Location = new Point(520, 172);
            PictureBoxNoisy.Margin = new Padding(3, 4, 3, 4);
            PictureBoxNoisy.Name = "PictureBoxNoisy";
            PictureBoxNoisy.Size = new Size(395, 377);
            PictureBoxNoisy.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBoxNoisy.TabIndex = 1;
            PictureBoxNoisy.TabStop = false;
            PictureBoxNoisy.Click += PictureBoxNoisy_Click;
            // 
            // PictureBoxFiltered
            // 
            PictureBoxFiltered.BackColor = Color.Gray;
            PictureBoxFiltered.Location = new Point(974, 172);
            PictureBoxFiltered.Margin = new Padding(3, 4, 3, 4);
            PictureBoxFiltered.Name = "PictureBoxFiltered";
            PictureBoxFiltered.Size = new Size(395, 378);
            PictureBoxFiltered.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBoxFiltered.TabIndex = 2;
            PictureBoxFiltered.TabStop = false;
            PictureBoxFiltered.Click += PictureBoxFiltered_Click;
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(213, 592);
            btnLoadImage.Margin = new Padding(3, 4, 3, 4);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(91, 49);
            btnLoadImage.TabIndex = 3;
            btnLoadImage.Text = "Load Image";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // btnAddNoise
            // 
            btnAddNoise.Location = new Point(661, 592);
            btnAddNoise.Margin = new Padding(3, 4, 3, 4);
            btnAddNoise.Name = "btnAddNoise";
            btnAddNoise.Size = new Size(106, 43);
            btnAddNoise.TabIndex = 4;
            btnAddNoise.Text = "Add Noise";
            btnAddNoise.UseVisualStyleBackColor = true;
            btnAddNoise.Click += btnAddNoise_Click;
            // 
            // btnWiener
            // 
            btnWiener.Location = new Point(1087, 595);
            btnWiener.Margin = new Padding(3, 4, 3, 4);
            btnWiener.Name = "btnWiener";
            btnWiener.Size = new Size(161, 43);
            btnWiener.TabIndex = 5;
            btnWiener.Text = "Apply Wiener Filter";
            btnWiener.UseVisualStyleBackColor = true;
            btnWiener.Click += btnWiener_Click;
            // 
            // trackBarWindowSize
            // 
            trackBarWindowSize.Location = new Point(900, 672);
            trackBarWindowSize.Maximum = 15;
            trackBarWindowSize.Minimum = 1;
            trackBarWindowSize.Name = "trackBarWindowSize";
            trackBarWindowSize.Size = new Size(544, 56);
            trackBarWindowSize.TabIndex = 6;
            trackBarWindowSize.Value = 5;
            trackBarWindowSize.Scroll += trackBarWindowSize_Scroll;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1488, 872);
            Controls.Add(trackBarWindowSize);
            Controls.Add(btnWiener);
            Controls.Add(btnAddNoise);
            Controls.Add(btnLoadImage);
            Controls.Add(PictureBoxFiltered);
            Controls.Add(PictureBoxNoisy);
            Controls.Add(PictureBoxOriginal);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)PictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxNoisy).EndInit();
            ((System.ComponentModel.ISupportInitialize)PictureBoxFiltered).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarWindowSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox PictureBoxOriginal;
        private PictureBox PictureBoxNoisy;
        private PictureBox PictureBoxFiltered;
        private Button btnLoadImage;
        private Button btnAddNoise;
        private Button btnWiener;
        private TrackBar trackBarWindowSize;
    }
}
