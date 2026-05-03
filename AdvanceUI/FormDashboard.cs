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
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void pnlUser_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlUser.ClientRectangle,
                Color.LightGray, 0, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 0, ButtonBorderStyle.Solid
                );
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlSidebar.ClientRectangle,
                Color.LightGray, 0, ButtonBorderStyle.Solid,
                Color.LightGray, 0, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 0, ButtonBorderStyle.Solid
                );
        }

        private void pnlInventory_Paint(object sender, PaintEventArgs e)
        {
            pnlInventory.BackColor = Color.FromArgb(225,225,225);
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlInventory.ClientRectangle,
                Color.Black, 0, ButtonBorderStyle.Solid,
                Color.Black, 0, ButtonBorderStyle.Solid,
                Color.Black, 3, ButtonBorderStyle.Solid,
                Color.Black, 0, ButtonBorderStyle.Solid
                );
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            lblInventoryIcon.Text = "\uE7B8";
            lblUserIcon.Text = "\uE716";
            lblSearchIcon.Text = "\uE721";
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlHeader.ClientRectangle,
                Color.LightGray, 0, ButtonBorderStyle.Solid,
                Color.LightGray, 0, ButtonBorderStyle.Solid,
                Color.LightGray, 0, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid
                );
        }

        private void pnlSearch_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlHeader.ClientRectangle,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid
                );
        }

        private void pnlTotalStock_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlTotalStock.ClientRectangle,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid
                );
        }

        private void pnlLowStock_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlLowStock.ClientRectangle,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid
                );
        }

        private void pnlOutStock_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                pnlOutStock.ClientRectangle,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid,
                Color.LightGray, 1, ButtonBorderStyle.Solid
                );
        }
    }
}
