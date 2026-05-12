namespace RealEstateARM
{
    partial class MainForm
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnAddObject = new Button();
            dgvObjects = new DataGridView();
            tabPage2 = new TabPage();
            btnAddClient = new Button();
            dgvClients = new DataGridView();
            tabPage3 = new TabPage();
            dgvDeals = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvObjects).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeals).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnAddObject);
            tabPage1.Controls.Add(dgvObjects);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Об'єкти нерухомості";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnAddObject
            // 
            btnAddObject.Location = new Point(8, 380);
            btnAddObject.Name = "btnAddObject";
            btnAddObject.Size = new Size(112, 29);
            btnAddObject.TabIndex = 1;
            btnAddObject.Text = "Додати об'єкт";
            btnAddObject.UseVisualStyleBackColor = true;
            btnAddObject.Click += btnAddObject_Click;
            // 
            // dgvObjects
            // 
            dgvObjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvObjects.Dock = DockStyle.Fill;
            dgvObjects.Location = new Point(3, 3);
            dgvObjects.Name = "dgvObjects";
            dgvObjects.RowHeadersWidth = 51;
            dgvObjects.Size = new Size(786, 411);
            dgvObjects.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnAddClient);
            tabPage2.Controls.Add(dgvClients);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Клієнти";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnAddClient
            // 
            btnAddClient.Location = new Point(8, 380);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(129, 29);
            btnAddClient.TabIndex = 1;
            btnAddClient.Text = "Додати клієнта";
            btnAddClient.UseVisualStyleBackColor = true;
            btnAddClient.Click += btnAddClient_Click;
            // 
            // dgvClients
            // 
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Dock = DockStyle.Fill;
            dgvClients.Location = new Point(3, 3);
            dgvClients.Name = "dgvClients";
            dgvClients.RowHeadersWidth = 51;
            dgvClients.Size = new Size(786, 411);
            dgvClients.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvDeals);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(792, 417);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Реєстр угод";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvDeals
            // 
            dgvDeals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeals.Dock = DockStyle.Fill;
            dgvDeals.Location = new Point(3, 3);
            dgvDeals.Name = "dgvDeals";
            dgvDeals.RowHeadersWidth = 51;
            dgvDeals.Size = new Size(786, 411);
            dgvDeals.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvObjects).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDeals).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Button btnAddObject;
        private DataGridView dgvObjects;
        private DataGridView dgvClients;
        private DataGridView dgvDeals;
        private Button btnAddClient;
    }
}