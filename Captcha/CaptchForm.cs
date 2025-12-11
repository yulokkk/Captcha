using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Captcha
{
    public partial class CaptchForm : Form
    {
        public CaptchForm()
        {
            InitializeComponent();
        }

        private string Captcha;

        private void CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void updateCaptchaButton_Click(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void captchaInputTextBox_TextChanged(object sender, EventArgs e)
        {
            if(captchaInputTextBox.Text == Captcha) Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void CreateCaptcha()
        {
            timer1.Stop();
            string combination = "0123546789АБВГДЕ";
            Captcha = null;
            Random random = new Random();
            for (int i = 0; i < 5; i++)
                Captcha += combination[random.Next(combination.Length)];
            captchaLabel.Text = Captcha;
            timer1.Start();
        }

        private void captchaLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
