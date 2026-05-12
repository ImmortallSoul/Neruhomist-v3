using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RealEstateARM
{
    public partial class ClientEditForm : Form
    {
        public ClientEditForm()
        {
            InitializeComponent();
        }

        private void rdoBuyer_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoBuyer.Checked) lblSpecific.Text = "Бажаний бюджет (грн):";
        }

        private void rdoOwner_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoOwner.Checked) lblSpecific.Text = "Документ власності:";
        }
    }
}
