namespace bukuku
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
            lblJudul = new Label();
            lblUssername = new Label();
            lblPassword = new Label();
            txtUssername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.Location = new Point(231, 49);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(135, 41);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Buku Ku";
            lblJudul.Click += lblJudul_Click;
            // 
            // lblUssername
            // 
            lblUssername.AutoSize = true;
            lblUssername.Location = new Point(78, 148);
            lblUssername.Name = "lblUssername";
            lblUssername.Size = new Size(81, 20);
            lblUssername.TabIndex = 1;
            lblUssername.Text = "Ussername";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(78, 215);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // txtUssername
            // 
            txtUssername.Location = new Point(78, 171);
            txtUssername.Name = "txtUssername";
            txtUssername.Size = new Size(422, 27);
            txtUssername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(78, 238);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(422, 27);
            txtPassword.TabIndex = 4;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(78, 287);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(422, 29);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 403);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUssername);
            Controls.Add(lblPassword);
            Controls.Add(lblUssername);
            Controls.Add(lblJudul);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bukuku:login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblUssername;
        private Label lblPassword;
        private TextBox txtUssername;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}
