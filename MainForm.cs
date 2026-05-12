using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using RealEstateARM.Database;

namespace RealEstateARM
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized; // На весь екран
            this.FormClosed += (s, e) => Application.Exit(); // Закриття всієї програми
        }

        public void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    // Завантаження об'єктів
                    SqlDataAdapter daObjects = new SqlDataAdapter("SELECT * FROM View_Обєкти_Детально", conn);
                    DataTable dtObjects = new DataTable();
                    daObjects.Fill(dtObjects);
                    dgvObjects.DataSource = dtObjects;

                    // Завантаження клієнтів (об'єднаний запит)
                    string queryClients = @"
                        SELECT к.ID_Клієнта, к.ПІБ, к.Телефон, к.Паспортні_дані,
                        CASE 
                            WHEN п.ID_Клієнта IS NOT NULL THEN 'Покупець'
                            WHEN в.ID_Клієнта IS NOT NULL THEN 'Власник'
                            ELSE 'Невизначено'
                        END AS Тип,
                        п.Бажаний_бюджет, в.Документ_на_право_власності
                        FROM Клієнти к
                        LEFT JOIN Покупці п ON к.ID_Клієнта = п.ID_Клієнта
                        LEFT JOIN Власники в ON к.ID_Клієнта = в.ID_Клієнта";
                    SqlDataAdapter daClients = new SqlDataAdapter(queryClients, conn);
                    DataTable dtClients = new DataTable();
                    daClients.Fill(dtClients);
                    dgvClients.DataSource = dtClients;

                    // Завантаження угод
                    SqlDataAdapter daDeals = new SqlDataAdapter("SELECT * FROM View_Реєстр_Угод", conn);
                    DataTable dtDeals = new DataTable();
                    daDeals.Fill(dtDeals);
                    dgvDeals.DataSource = dtDeals;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }

        // Код для кнопок (самі форми створимо нижче)
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            ClientEditForm frm = new ClientEditForm();
            frm.ShowDialog();
            MainForm_Load(sender, e); // Оновлюємо таблиці після закриття вікна
        }

        private void btnAddObject_Click(object sender, EventArgs e)
        {
            ObjectEditForm frm = new ObjectEditForm();
            frm.ShowDialog();
            MainForm_Load(sender, e);
        }
    }
}