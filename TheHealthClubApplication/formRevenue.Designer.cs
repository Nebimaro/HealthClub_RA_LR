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
            this.chooseMembershipLable = new System.Windows.Forms.Label();
            this.membershipTypeComboBox = new System.Windows.Forms.ComboBox();
            this.resultsLable = new System.Windows.Forms.Label();
            this.returnButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // chooseMembershipLable
            // 
            this.chooseMembershipLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chooseMembershipLable.Location = new System.Drawing.Point(226, 302);
            this.chooseMembershipLable.Name = "chooseMembershipLable";
            this.chooseMembershipLable.Size = new System.Drawing.Size(479, 57);
            this.chooseMembershipLable.TabIndex = 0;
            this.chooseMembershipLable.Text = "Choose membership type";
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
            this.membershipTypeComboBox.Location = new System.Drawing.Point(317, 422);
            this.membershipTypeComboBox.Name = "membershipTypeComboBox";
            this.membershipTypeComboBox.Size = new System.Drawing.Size(300, 33);
            this.membershipTypeComboBox.TabIndex = 1;
            this.membershipTypeComboBox.SelectedIndexChanged += new System.EventHandler(this.membershipTypeComboBox_SelectedIndexChanged);
            // 
            // resultsLable
            // 
            this.resultsLable.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.resultsLable.Location = new System.Drawing.Point(312, 502);
            this.resultsLable.Name = "resultsLable";
            this.resultsLable.Size = new System.Drawing.Size(305, 57);
            this.resultsLable.TabIndex = 0;
            this.resultsLable.Click += new System.EventHandler(this.resultsLable_Click);
            // 
            // returnButton
            // 
            this.returnButton.Location = new System.Drawing.Point(349, 668);
            this.returnButton.Name = "returnButton";
            this.returnButton.Size = new System.Drawing.Size(247, 66);
            this.returnButton.TabIndex = 2;
            this.returnButton.Text = "Return";
            this.returnButton.UseVisualStyleBackColor = true;
            this.returnButton.Click += new System.EventHandler(this.returnButton_Click);
            // 
            // formRevenue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 802);
            this.Controls.Add(this.returnButton);
            this.Controls.Add(this.membershipTypeComboBox);
            this.Controls.Add(this.resultsLable);
            this.Controls.Add(this.chooseMembershipLable);
            this.Name = "formRevenue";
            this.Text = "formRevenue";
            this.Load += new System.EventHandler(this.formRevenue_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label chooseMembershipLable;
        private System.Windows.Forms.ComboBox membershipTypeComboBox;
        private System.Windows.Forms.Label resultsLable;
        private System.Windows.Forms.Button returnButton;
    }
}