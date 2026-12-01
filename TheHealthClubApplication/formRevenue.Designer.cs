namespace TheHealthClubApplication
{
    partial class formRevenue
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formRevenue));
            this.membershipTypeComboBox = new System.Windows.Forms.ComboBox();
            this.resultsLable = new System.Windows.Forms.Label();
            this.returnButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // membershipTypeComboBox
            // 
            this.membershipTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.membershipTypeComboBox.FormattingEnabled = true;
            this.membershipTypeComboBox.Items.AddRange(new object[] {
            "Adult",
            "Child",
            "Student",
            "Senior"});
            this.membershipTypeComboBox.Location = new System.Drawing.Point(201, 233);
            this.membershipTypeComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.membershipTypeComboBox.Name = "membershipTypeComboBox";
            this.membershipTypeComboBox.Size = new System.Drawing.Size(178, 21);
            this.membershipTypeComboBox.TabIndex = 1;
            this.membershipTypeComboBox.SelectedIndexChanged += new System.EventHandler(this.membershipTypeComboBox_SelectedIndexChanged);
            // 
            // resultsLable
            // 
            this.resultsLable.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.resultsLable.Location = new System.Drawing.Point(201, 285);
            this.resultsLable.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.resultsLable.Name = "resultsLable";
            this.resultsLable.Size = new System.Drawing.Size(178, 30);
            this.resultsLable.TabIndex = 0;
            this.resultsLable.Click += new System.EventHandler(this.resultsLable_Click);
            // 
            // returnButton
            // 
            this.returnButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.returnButton.Location = new System.Drawing.Point(201, 335);
            this.returnButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.returnButton.Name = "returnButton";
            this.returnButton.Size = new System.Drawing.Size(178, 34);
            this.returnButton.TabIndex = 2;
            this.returnButton.Text = "Return";
            this.returnButton.UseVisualStyleBackColor = true;
            this.returnButton.Click += new System.EventHandler(this.returnButton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-92, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(750, 556);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // formRevenue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(654, 552);
            this.Controls.Add(this.returnButton);
            this.Controls.Add(this.membershipTypeComboBox);
            this.Controls.Add(this.resultsLable);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "formRevenue";
            this.Text = "formRevenue";
            this.Load += new System.EventHandler(this.formRevenue_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox membershipTypeComboBox;
        private System.Windows.Forms.Label resultsLable;
        private System.Windows.Forms.Button returnButton;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}