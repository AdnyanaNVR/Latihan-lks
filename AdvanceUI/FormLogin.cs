using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvanceUI
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void pnlLogin_resize()
        {
            pnlCenter.Left = (this.ClientSize.Width - pnlCenter.Width) / 2;
            pnlCenter.Top = (this.ClientSize.Height - pnlCenter.Height) / 2;
        }

        private void FormLogin_resize(object sender, EventArgs e)
        {
            pnlLogin_resize();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtUsername.Text) || String.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Instruction Unclear, Please fill the form correctly.",
                    "Error Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                    return;
            }
            MessageBox.Show("YEY LOGIN!");
        }

        private void lblForgot_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Remember It!!");
        }

        private void lblContact_Click(object sender, EventArgs e)
        {
            MessageBox.Show("hmmmmmmmmm");
        }
    }
}
