namespace BilanApiUsageSampleCode
{
    partial class Form1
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
            this.button_RequestForAesKey = new System.Windows.Forms.Button();
            this.textBox_PrivateKey = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_AESKey = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_UserName = new System.Windows.Forms.TextBox();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.textBox_JwtToken = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button_Submit = new System.Windows.Forms.Button();
            this.button_VerifyJwtToken = new System.Windows.Forms.Button();
            this.button_CallDoSomethingAction = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_ApiUrl = new System.Windows.Forms.TextBox();
            this.textBox_VerifiedData = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button_RequestForAesKey
            // 
            this.button_RequestForAesKey.Location = new System.Drawing.Point(12, 274);
            this.button_RequestForAesKey.Name = "button_RequestForAesKey";
            this.button_RequestForAesKey.Size = new System.Drawing.Size(433, 73);
            this.button_RequestForAesKey.TabIndex = 0;
            this.button_RequestForAesKey.Text = "Request for AES Key";
            this.button_RequestForAesKey.UseVisualStyleBackColor = true;
            this.button_RequestForAesKey.Click += new System.EventHandler(this.button_RequestForAesKey_Click);
            // 
            // textBox_PrivateKey
            // 
            this.textBox_PrivateKey.Location = new System.Drawing.Point(12, 71);
            this.textBox_PrivateKey.Multiline = true;
            this.textBox_PrivateKey.Name = "textBox_PrivateKey";
            this.textBox_PrivateKey.Size = new System.Drawing.Size(947, 162);
            this.textBox_PrivateKey.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Private Key";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(491, 258);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "AES Key";
            // 
            // textBox_AESKey
            // 
            this.textBox_AESKey.Location = new System.Drawing.Point(494, 274);
            this.textBox_AESKey.Multiline = true;
            this.textBox_AESKey.Name = "textBox_AESKey";
            this.textBox_AESKey.ReadOnly = true;
            this.textBox_AESKey.Size = new System.Drawing.Size(465, 73);
            this.textBox_AESKey.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 393);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "User Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(228, 393);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Password:";
            // 
            // textBox_UserName
            // 
            this.textBox_UserName.Location = new System.Drawing.Point(76, 390);
            this.textBox_UserName.Name = "textBox_UserName";
            this.textBox_UserName.Size = new System.Drawing.Size(102, 20);
            this.textBox_UserName.TabIndex = 7;
            // 
            // textBox_Password
            // 
            this.textBox_Password.Location = new System.Drawing.Point(290, 390);
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.Size = new System.Drawing.Size(155, 20);
            this.textBox_Password.TabIndex = 8;
            // 
            // textBox_JwtToken
            // 
            this.textBox_JwtToken.Location = new System.Drawing.Point(494, 389);
            this.textBox_JwtToken.Multiline = true;
            this.textBox_JwtToken.Name = "textBox_JwtToken";
            this.textBox_JwtToken.ReadOnly = true;
            this.textBox_JwtToken.Size = new System.Drawing.Size(465, 73);
            this.textBox_JwtToken.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(491, 373);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "JWT Token";
            // 
            // button_Submit
            // 
            this.button_Submit.Location = new System.Drawing.Point(12, 432);
            this.button_Submit.Name = "button_Submit";
            this.button_Submit.Size = new System.Drawing.Size(433, 30);
            this.button_Submit.TabIndex = 11;
            this.button_Submit.Text = "Submit";
            this.button_Submit.UseVisualStyleBackColor = true;
            this.button_Submit.Click += new System.EventHandler(this.button_Submit_Click);
            // 
            // button_VerifyJwtToken
            // 
            this.button_VerifyJwtToken.Location = new System.Drawing.Point(12, 496);
            this.button_VerifyJwtToken.Name = "button_VerifyJwtToken";
            this.button_VerifyJwtToken.Size = new System.Drawing.Size(433, 30);
            this.button_VerifyJwtToken.TabIndex = 12;
            this.button_VerifyJwtToken.Text = "Verify JWT Token";
            this.button_VerifyJwtToken.UseVisualStyleBackColor = true;
            this.button_VerifyJwtToken.Click += new System.EventHandler(this.button_VerifyJwtToken_Click);
            // 
            // button_CallDoSomethingAction
            // 
            this.button_CallDoSomethingAction.Location = new System.Drawing.Point(12, 549);
            this.button_CallDoSomethingAction.Name = "button_CallDoSomethingAction";
            this.button_CallDoSomethingAction.Size = new System.Drawing.Size(947, 30);
            this.button_CallDoSomethingAction.TabIndex = 13;
            this.button_CallDoSomethingAction.Text = "Call DoSomething Action";
            this.button_CallDoSomethingAction.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Api Url:";
            // 
            // textBox_ApiUrl
            // 
            this.textBox_ApiUrl.Location = new System.Drawing.Point(65, 17);
            this.textBox_ApiUrl.Name = "textBox_ApiUrl";
            this.textBox_ApiUrl.Size = new System.Drawing.Size(894, 20);
            this.textBox_ApiUrl.TabIndex = 15;
            // 
            // textBox_VerifiedData
            // 
            this.textBox_VerifiedData.Location = new System.Drawing.Point(494, 496);
            this.textBox_VerifiedData.Multiline = true;
            this.textBox_VerifiedData.Name = "textBox_VerifiedData";
            this.textBox_VerifiedData.ReadOnly = true;
            this.textBox_VerifiedData.Size = new System.Drawing.Size(465, 30);
            this.textBox_VerifiedData.TabIndex = 16;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 608);
            this.Controls.Add(this.textBox_VerifiedData);
            this.Controls.Add(this.textBox_ApiUrl);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button_CallDoSomethingAction);
            this.Controls.Add(this.button_VerifyJwtToken);
            this.Controls.Add(this.button_Submit);
            this.Controls.Add(this.textBox_JwtToken);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox_Password);
            this.Controls.Add(this.textBox_UserName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_AESKey);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_PrivateKey);
            this.Controls.Add(this.button_RequestForAesKey);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "BilanApiUsageSampleCode";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_RequestForAesKey;
        private System.Windows.Forms.TextBox textBox_PrivateKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_AESKey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_UserName;
        private System.Windows.Forms.TextBox textBox_Password;
        private System.Windows.Forms.TextBox textBox_JwtToken;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_Submit;
        private System.Windows.Forms.Button button_VerifyJwtToken;
        private System.Windows.Forms.Button button_CallDoSomethingAction;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_ApiUrl;
        private System.Windows.Forms.TextBox textBox_VerifiedData;
    }
}

