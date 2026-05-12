using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using RealEstateARM.Database;

namespace RealEstateARM
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = txtServer.Text,
                InitialCatalog = "Neruhamist_DB", // Твоя БД
                UserID = txtUsername.Text,
                Password = txtPassword.Text,
                IntegratedSecurity = true,
                TrustServerCertificate = true
            };

            try
            {
                using (SqlConnection conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    DbConnection.ConnectionString = builder.ConnectionString;

                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}