namespace RexHubApp
{
    partial class Form1_Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1_Login));
            text_user = new TextBox();
            text_pass = new TextBox();
            lbl_user = new Label();
            lbl_pass = new Label();
            lbl_subtitle = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // text_user
            // 
            text_user.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            text_user.Location = new Point(848, 547);
            text_user.Name = "text_user";
            text_user.Size = new Size(230, 38);
            text_user.TabIndex = 0;
            // 
            // text_pass
            // 
            text_pass.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            text_pass.Location = new Point(848, 608);
            text_pass.Name = "text_pass";
            text_pass.Size = new Size(230, 38);
            text_pass.TabIndex = 1;
            // 
            // lbl_user
            // 
            lbl_user.AutoSize = true;
            lbl_user.BackColor = Color.Transparent;
            lbl_user.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_user.ForeColor = SystemColors.ButtonHighlight;
            lbl_user.Location = new Point(711, 554);
            lbl_user.Name = "lbl_user";
            lbl_user.Size = new Size(122, 31);
            lbl_user.TabIndex = 2;
            lbl_user.Text = "Username:";
            // 
            // lbl_pass
            // 
            lbl_pass.AutoSize = true;
            lbl_pass.BackColor = Color.Transparent;
            lbl_pass.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_pass.ForeColor = SystemColors.ButtonHighlight;
            lbl_pass.Location = new Point(718, 615);
            lbl_pass.Name = "lbl_pass";
            lbl_pass.Size = new Size(115, 31);
            lbl_pass.TabIndex = 3;
            lbl_pass.Text = "Password:";
            // 
            // lbl_subtitle
            // 
            lbl_subtitle.AutoSize = true;
            lbl_subtitle.BackColor = Color.Transparent;
            lbl_subtitle.ForeColor = SystemColors.ButtonHighlight;
            lbl_subtitle.Location = new Point(1000, 477);
            lbl_subtitle.Name = "lbl_subtitle";
            lbl_subtitle.Size = new Size(169, 20);
            lbl_subtitle.TabIndex = 4;
            lbl_subtitle.Text = "Project Manager System";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(974, 666);
            button1.Name = "button1";
            button1.Size = new Size(104, 39);
            button1.TabIndex = 5;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(848, 667);
            button2.Name = "button2";
            button2.Size = new Size(99, 38);
            button2.TabIndex = 6;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1_Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1262, 753);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lbl_subtitle);
            Controls.Add(lbl_pass);
            Controls.Add(lbl_user);
            Controls.Add(text_pass);
            Controls.Add(text_user);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1_Login";
            Text = "RexHub Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox text_user;
        private TextBox text_pass;
        private Label lbl_user;
        private Label lbl_pass;
        private Label lbl_subtitle;
        private Button button1;
        private Button button2;
    }
}
