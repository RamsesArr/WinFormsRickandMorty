namespace WinFormsRickandMorty
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            dgvPublic = new DataGridView();
            dgvProtected = new DataGridView();
            pictureBoxPublic = new PictureBox();
            btnCargarDatos = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPublic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProtected).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPublic).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Usuario :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 51);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 1;
            label2.Text = "Contraseña :";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(91, 10);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 2;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(91, 43);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(100, 23);
            txtPass.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(74, 88);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(117, 22);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar sesión";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // dgvPublic
            // 
            dgvPublic.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPublic.Location = new Point(224, 10);
            dgvPublic.Name = "dgvPublic";
            dgvPublic.Size = new Size(564, 116);
            dgvPublic.TabIndex = 5;
            dgvPublic.CellContentClick += dgvPublic_CellContentClick;
            // 
            // dgvProtected
            // 
            dgvProtected.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProtected.Location = new Point(224, 151);
            dgvProtected.Name = "dgvProtected";
            dgvProtected.Size = new Size(564, 114);
            dgvProtected.TabIndex = 6;
            // 
            // pictureBoxPublic
            // 
            pictureBoxPublic.Location = new Point(539, 296);
            pictureBoxPublic.Name = "pictureBoxPublic";
            pictureBoxPublic.Size = new Size(227, 108);
            pictureBoxPublic.TabIndex = 7;
            pictureBoxPublic.TabStop = false;
            // 
            // btnCargarDatos
            // 
            btnCargarDatos.Location = new Point(74, 151);
            btnCargarDatos.Name = "btnCargarDatos";
            btnCargarDatos.Size = new Size(117, 20);
            btnCargarDatos.TabIndex = 8;
            btnCargarDatos.Text = "Mostrar";
            btnCargarDatos.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(74, 197);
            button2.Name = "button2";
            button2.Size = new Size(117, 22);
            button2.TabIndex = 9;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(btnCargarDatos);
            Controls.Add(pictureBoxPublic);
            Controls.Add(dgvProtected);
            Controls.Add(dgvPublic);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPublic).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProtected).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPublic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private DataGridView dgvPublic;
        private DataGridView dgvProtected;
        private PictureBox pictureBoxPublic;
        private Button btnCargarDatos;
        private Button button2;
    }
}
