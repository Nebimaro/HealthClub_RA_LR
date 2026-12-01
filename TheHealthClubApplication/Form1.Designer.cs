namespace TheHealthClubApplication
{
    partial class mainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainForm));
            this.feeCalculatorButton = new System.Windows.Forms.Button();
            this.staffButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.viewRevenueButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // feeCalculatorButton
            // 
            this.feeCalculatorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeCalculatorButton.Location = new System.Drawing.Point(234, 765);
            this.feeCalculatorButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.feeCalculatorButton.Name = "feeCalculatorButton";
            this.feeCalculatorButton.Size = new System.Drawing.Size(524, 46);
            this.feeCalculatorButton.TabIndex = 0;
            this.feeCalculatorButton.Text = "Fee Calculator";
            this.feeCalculatorButton.UseVisualStyleBackColor = true;
            this.feeCalculatorButton.Click += new System.EventHandler(this.feeCalculatorButton_Click);
            // 
            // staffButton
            // 
            this.staffButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.staffButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.staffButton.Location = new System.Drawing.Point(1132, 762);
            this.staffButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.staffButton.Name = "staffButton";
            this.staffButton.Size = new System.Drawing.Size(524, 49);
            this.staffButton.TabIndex = 1;
            this.staffButton.Text = "View Staff";
            this.staffButton.UseVisualStyleBackColor = true;
            this.staffButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // exitButton
            // 
            this.exitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitButton.Location = new System.Drawing.Point(1132, 873);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(524, 49);
            this.exitButton.TabIndex = 4;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-1, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1923, 1031);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // viewRevenueButton
            // 
            this.viewRevenueButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewRevenueButton.Location = new System.Drawing.Point(234, 873);
            this.viewRevenueButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.viewRevenueButton.Name = "viewRevenueButton";
            this.viewRevenueButton.Size = new System.Drawing.Size(524, 46);
            this.viewRevenueButton.TabIndex = 7;
            this.viewRevenueButton.Text = "View Revenue";
            this.viewRevenueButton.UseVisualStyleBackColor = true;
            this.viewRevenueButton.Click += new System.EventHandler(this.viewRevenueButton_Click);
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1002);
            this.Controls.Add(this.viewRevenueButton);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.staffButton);
            this.Controls.Add(this.feeCalculatorButton);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "mainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Health Club - Main Menu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button feeCalculatorButton;
        private System.Windows.Forms.Button staffButton;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button viewRevenueButton;
    }
}

