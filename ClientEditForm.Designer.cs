namespace RealEstateARM
{
    partial class ClientEditForm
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
            txtClientId = new TextBox();
            txtName = new TextBox();
            txtPhone = new TextBox();
            txtPassport = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            rdoBuyer = new RadioButton();
            rdoOwner = new RadioButton();
            lblSpecific = new Label();
            txtSpecificData = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // txtClientId
            // 
            txtClientId.Location = new Point(121, 9);
            txtClientId.Name = "txtClientId";
            txtClientId.Size = new Size(125, 27);
            txtClientId.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(121, 53);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(121, 105);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(125, 27);
            txtPhone.TabIndex = 2;
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(121, 161);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(125, 27);
            txtPassport.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 4;
            label1.Text = "ID_Клієнта";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 53);
            label2.Name = "label2";
            label2.Size = new Size(33, 20);
            label2.TabIndex = 5;
            label2.Text = "ПІБ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 105);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 6;
            label3.Text = "Телефон";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 161);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 7;
            label4.Text = "Паспорт";
            // 
            // rdoBuyer
            // 
            rdoBuyer.AutoSize = true;
            rdoBuyer.Checked = true;
            rdoBuyer.Location = new Point(12, 214);
            rdoBuyer.Name = "rdoBuyer";
            rdoBuyer.Size = new Size(98, 24);
            rdoBuyer.TabIndex = 8;
            rdoBuyer.TabStop = true;
            rdoBuyer.Text = "Покупець";
            rdoBuyer.UseVisualStyleBackColor = true;
            //rdoBuyer.CheckedChanged += rdoBuyer_CheckedChanged;
            // 
            // rdoOwner
            // 
            rdoOwner.AutoSize = true;
            rdoOwner.Location = new Point(135, 214);
            rdoOwner.Name = "rdoOwner";
            rdoOwner.Size = new Size(87, 24);
            rdoOwner.TabIndex = 9;
            rdoOwner.Text = "Власник";
            rdoOwner.UseVisualStyleBackColor = true;
            // 
            // lblSpecific
            // 
            lblSpecific.AutoSize = true;
            lblSpecific.Location = new Point(12, 256);
            lblSpecific.Name = "lblSpecific";
            lblSpecific.Size = new Size(133, 20);
            lblSpecific.TabIndex = 10;
            lblSpecific.Text = "Бажаний бюджет:";
            // 
            // txtSpecificData
            // 
            txtSpecificData.Location = new Point(164, 256);
            txtSpecificData.Name = "txtSpecificData";
            txtSpecificData.Size = new Size(125, 27);
            txtSpecificData.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(13, 392);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 12;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // ClientEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(txtSpecificData);
            Controls.Add(lblSpecific);
            Controls.Add(rdoOwner);
            Controls.Add(rdoBuyer);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassport);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Controls.Add(txtClientId);
            Name = "ClientEditForm";
            Text = "ClientEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtClientId;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtPassport;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private RadioButton rdoBuyer;
        private RadioButton rdoOwner;
        private Label lblSpecific;
        private TextBox txtSpecificData;
        private Button btnSave;
    }
}