namespace Captcha
{
    partial class CaptchForm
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
            this.components = new System.ComponentModel.Container();
            this.updateCaptchaButton = new System.Windows.Forms.Button();
            this.captchaLabel = new System.Windows.Forms.Label();
            this.captchaInputTextBox = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // updateCaptchaButton
            // 
            this.updateCaptchaButton.Location = new System.Drawing.Point(79, 160);
            this.updateCaptchaButton.Name = "updateCaptchaButton";
            this.updateCaptchaButton.Size = new System.Drawing.Size(126, 43);
            this.updateCaptchaButton.TabIndex = 0;
            this.updateCaptchaButton.Text = "Обновить капчу";
            this.updateCaptchaButton.UseVisualStyleBackColor = true;
            this.updateCaptchaButton.Click += new System.EventHandler(this.updateCaptchaButton_Click);
            // 
            // captchaLabel
            // 
            this.captchaLabel.AutoSize = true;
            this.captchaLabel.Font = new System.Drawing.Font("Mistral", 48F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.captchaLabel.ForeColor = System.Drawing.SystemColors.InfoText;
            this.captchaLabel.Location = new System.Drawing.Point(66, 53);
            this.captchaLabel.Name = "captchaLabel";
            this.captchaLabel.Size = new System.Drawing.Size(158, 76);
            this.captchaLabel.TabIndex = 1;
            this.captchaLabel.Text = "label1";
            this.captchaLabel.Click += new System.EventHandler(this.captchaLabel_Click);
            // 
            // captchaInputTextBox
            // 
            this.captchaInputTextBox.Location = new System.Drawing.Point(30, 225);
            this.captchaInputTextBox.Name = "captchaInputTextBox";
            this.captchaInputTextBox.Size = new System.Drawing.Size(226, 20);
            this.captchaInputTextBox.TabIndex = 2;
            this.captchaInputTextBox.TextChanged += new System.EventHandler(this.captchaInputTextBox_TextChanged);
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // CaptchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(291, 284);
            this.Controls.Add(this.captchaInputTextBox);
            this.Controls.Add(this.captchaLabel);
            this.Controls.Add(this.updateCaptchaButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CaptchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CaptchForm";
            this.Load += new System.EventHandler(this.CaptchForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button updateCaptchaButton;
        private System.Windows.Forms.Label captchaLabel;
        private System.Windows.Forms.TextBox captchaInputTextBox;
        private System.Windows.Forms.Timer timer1;
    }
}