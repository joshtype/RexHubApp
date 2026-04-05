namespace RexHubApp
{
    partial class Form2_Overview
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2_Overview));
            pic_banner = new PictureBox();
            lbl_title = new Label();
            btn_newProject = new Button();
            lbl_activeHeader = new Label();
            pnl_numberProjects = new Panel();
            lbl_activeNumber = new Label();
            pnl_activeHeader = new Panel();
            tbl_projects = new TableLayoutPanel();
            btn_row1Open = new Button();
            lbl_name = new Label();
            lbl_descr = new Label();
            lbl_date = new Label();
            lbl_Id = new Label();
            lbl_row1Id = new Label();
            lbl_row1Name = new Label();
            lbl_row1Descr = new Label();
            lbl_row1Date = new Label();
            label2 = new Label();
            pnl_activeProjects = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pic_banner).BeginInit();
            pnl_numberProjects.SuspendLayout();
            pnl_activeHeader.SuspendLayout();
            tbl_projects.SuspendLayout();
            pnl_activeProjects.SuspendLayout();
            SuspendLayout();
            // 
            // pic_banner
            // 
            pic_banner.BorderStyle = BorderStyle.FixedSingle;
            pic_banner.Dock = DockStyle.Top;
            pic_banner.Image = (Image)resources.GetObject("pic_banner.Image");
            pic_banner.Location = new Point(0, 0);
            pic_banner.Margin = new Padding(4);
            pic_banner.Name = "pic_banner";
            pic_banner.Size = new Size(1262, 175);
            pic_banner.TabIndex = 0;
            pic_banner.TabStop = false;
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.BackColor = Color.Black;
            lbl_title.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_title.ForeColor = SystemColors.ButtonHighlight;
            lbl_title.Location = new Point(898, 120);
            lbl_title.Margin = new Padding(4, 0, 4, 0);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(364, 54);
            lbl_title.TabIndex = 1;
            lbl_title.Text = "Projects Overview";
            // 
            // btn_newProject
            // 
            btn_newProject.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_newProject.Location = new Point(1083, 289);
            btn_newProject.Margin = new Padding(4);
            btn_newProject.Name = "btn_newProject";
            btn_newProject.Size = new Size(162, 47);
            btn_newProject.TabIndex = 3;
            btn_newProject.Text = "Create Project";
            btn_newProject.UseVisualStyleBackColor = true;
            btn_newProject.Click += btn_newProject_Click;
            // 
            // lbl_activeHeader
            // 
            lbl_activeHeader.Anchor = AnchorStyles.Left;
            lbl_activeHeader.AutoSize = true;
            lbl_activeHeader.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_activeHeader.Location = new Point(4, 15);
            lbl_activeHeader.Margin = new Padding(4, 0, 4, 0);
            lbl_activeHeader.Name = "lbl_activeHeader";
            lbl_activeHeader.Size = new Size(242, 25);
            lbl_activeHeader.TabIndex = 4;
            lbl_activeHeader.Text = "Number of Active Projects:";
            // 
            // pnl_numberProjects
            // 
            pnl_numberProjects.BackColor = SystemColors.ButtonHighlight;
            pnl_numberProjects.BorderStyle = BorderStyle.FixedSingle;
            pnl_numberProjects.Controls.Add(lbl_activeNumber);
            pnl_numberProjects.Controls.Add(pnl_activeHeader);
            pnl_numberProjects.Location = new Point(20, 214);
            pnl_numberProjects.Margin = new Padding(4);
            pnl_numberProjects.Name = "pnl_numberProjects";
            pnl_numberProjects.Size = new Size(259, 122);
            pnl_numberProjects.TabIndex = 5;
            // 
            // lbl_activeNumber
            // 
            lbl_activeNumber.Anchor = AnchorStyles.Left;
            lbl_activeNumber.AutoSize = true;
            lbl_activeNumber.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_activeNumber.ForeColor = SystemColors.HotTrack;
            lbl_activeNumber.Location = new Point(12, 59);
            lbl_activeNumber.Margin = new Padding(4, 0, 4, 0);
            lbl_activeNumber.Name = "lbl_activeNumber";
            lbl_activeNumber.Size = new Size(110, 41);
            lbl_activeNumber.TabIndex = 1;
            lbl_activeNumber.Text = "1 / 100";
            // 
            // pnl_activeHeader
            // 
            pnl_activeHeader.Controls.Add(lbl_activeHeader);
            pnl_activeHeader.Location = new Point(0, 0);
            pnl_activeHeader.Margin = new Padding(4);
            pnl_activeHeader.Name = "pnl_activeHeader";
            pnl_activeHeader.Size = new Size(259, 50);
            pnl_activeHeader.TabIndex = 0;
            // 
            // tbl_projects
            // 
            tbl_projects.AutoScroll = true;
            tbl_projects.AutoSize = true;
            tbl_projects.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tbl_projects.ColumnCount = 5;
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.00157F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0039063F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.0062447F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.9915619F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.996718F));
            tbl_projects.Controls.Add(btn_row1Open, 4, 1);
            tbl_projects.Controls.Add(lbl_name, 1, 0);
            tbl_projects.Controls.Add(lbl_descr, 2, 0);
            tbl_projects.Controls.Add(lbl_date, 3, 0);
            tbl_projects.Controls.Add(lbl_Id, 0, 0);
            tbl_projects.Controls.Add(lbl_row1Id, 0, 1);
            tbl_projects.Controls.Add(lbl_row1Name, 1, 1);
            tbl_projects.Controls.Add(lbl_row1Descr, 2, 1);
            tbl_projects.Controls.Add(lbl_row1Date, 3, 1);
            tbl_projects.Controls.Add(label2, 4, 0);
            tbl_projects.Dock = DockStyle.Fill;
            tbl_projects.Location = new Point(0, 0);
            tbl_projects.Margin = new Padding(4);
            tbl_projects.Name = "tbl_projects";
            tbl_projects.RowCount = 3;
            tbl_projects.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tbl_projects.RowStyles.Add(new RowStyle());
            tbl_projects.RowStyles.Add(new RowStyle());
            tbl_projects.Size = new Size(1225, 349);
            tbl_projects.TabIndex = 2;
            // 
            // btn_row1Open
            // 
            btn_row1Open.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_row1Open.Location = new Point(1142, 74);
            btn_row1Open.Margin = new Padding(4);
            btn_row1Open.Name = "btn_row1Open";
            btn_row1Open.Size = new Size(79, 59);
            btn_row1Open.TabIndex = 6;
            btn_row1Open.Text = "Open";
            btn_row1Open.UseVisualStyleBackColor = true;
            // 
            // lbl_name
            // 
            lbl_name.Anchor = AnchorStyles.Left;
            lbl_name.AutoSize = true;
            lbl_name.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_name.Location = new Point(126, 25);
            lbl_name.Margin = new Padding(4, 0, 4, 0);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(116, 20);
            lbl_name.TabIndex = 1;
            lbl_name.Text = "Project Name:";
            // 
            // lbl_descr
            // 
            lbl_descr.Anchor = AnchorStyles.Left;
            lbl_descr.AutoSize = true;
            lbl_descr.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_descr.Location = new Point(432, 25);
            lbl_descr.Margin = new Padding(4, 0, 4, 0);
            lbl_descr.Name = "lbl_descr";
            lbl_descr.Size = new Size(158, 20);
            lbl_descr.TabIndex = 2;
            lbl_descr.Text = "Project Description:";
            // 
            // lbl_date
            // 
            lbl_date.Anchor = AnchorStyles.Left;
            lbl_date.AutoSize = true;
            lbl_date.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_date.Location = new Point(922, 25);
            lbl_date.Margin = new Padding(4, 0, 4, 0);
            lbl_date.Name = "lbl_date";
            lbl_date.Size = new Size(114, 20);
            lbl_date.TabIndex = 3;
            lbl_date.Text = "Date Created:";
            // 
            // lbl_Id
            // 
            lbl_Id.Anchor = AnchorStyles.Left;
            lbl_Id.AutoSize = true;
            lbl_Id.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_Id.Location = new Point(4, 25);
            lbl_Id.Margin = new Padding(4, 0, 4, 0);
            lbl_Id.Name = "lbl_Id";
            lbl_Id.Size = new Size(89, 20);
            lbl_Id.TabIndex = 0;
            lbl_Id.Text = "Project ID:";
            // 
            // lbl_row1Id
            // 
            lbl_row1Id.Anchor = AnchorStyles.Left;
            lbl_row1Id.AutoSize = true;
            lbl_row1Id.Font = new Font("Microsoft Sans Serif", 7.8F);
            lbl_row1Id.Location = new Point(3, 95);
            lbl_row1Id.Name = "lbl_row1Id";
            lbl_row1Id.Size = new Size(54, 16);
            lbl_row1Id.TabIndex = 7;
            lbl_row1Id.Text = "PRJ000";
            // 
            // lbl_row1Name
            // 
            lbl_row1Name.Anchor = AnchorStyles.Left;
            lbl_row1Name.AutoSize = true;
            lbl_row1Name.Font = new Font("Microsoft Sans Serif", 7.8F);
            lbl_row1Name.Location = new Point(125, 95);
            lbl_row1Name.Name = "lbl_row1Name";
            lbl_row1Name.Size = new Size(105, 16);
            lbl_row1Name.TabIndex = 8;
            lbl_row1Name.Text = "Example Project";
            // 
            // lbl_row1Descr
            // 
            lbl_row1Descr.Anchor = AnchorStyles.Left;
            lbl_row1Descr.AutoSize = true;
            lbl_row1Descr.Font = new Font("Microsoft Sans Serif", 7.8F);
            lbl_row1Descr.Location = new Point(431, 95);
            lbl_row1Descr.Name = "lbl_row1Descr";
            lbl_row1Descr.Size = new Size(219, 16);
            lbl_row1Descr.TabIndex = 9;
            lbl_row1Descr.Text = "Example project based on RexHub.";
            // 
            // lbl_row1Date
            // 
            lbl_row1Date.Anchor = AnchorStyles.Left;
            lbl_row1Date.AutoSize = true;
            lbl_row1Date.Font = new Font("Microsoft Sans Serif", 7.8F);
            lbl_row1Date.Location = new Point(921, 95);
            lbl_row1Date.Name = "lbl_row1Date";
            lbl_row1Date.Size = new Size(71, 16);
            lbl_row1Date.TabIndex = 10;
            lbl_row1Date.Text = "2026-03-22";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1141, 25);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 11;
            label2.Text = "Edit:";
            // 
            // pnl_activeProjects
            // 
            pnl_activeProjects.AutoScroll = true;
            pnl_activeProjects.BackColor = SystemColors.ButtonHighlight;
            pnl_activeProjects.Controls.Add(tbl_projects);
            pnl_activeProjects.Location = new Point(20, 392);
            pnl_activeProjects.Name = "pnl_activeProjects";
            pnl_activeProjects.Size = new Size(1225, 349);
            pnl_activeProjects.TabIndex = 6;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 364);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(147, 25);
            label1.TabIndex = 5;
            label1.Text = "Active Projects:";
            // 
            // Form2_Overview
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 753);
            Controls.Add(label1);
            Controls.Add(pnl_activeProjects);
            Controls.Add(pnl_numberProjects);
            Controls.Add(btn_newProject);
            Controls.Add(lbl_title);
            Controls.Add(pic_banner);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Form2_Overview";
            Text = "Projects Overview";
            Load += Form2_Overview_Load;
            ((System.ComponentModel.ISupportInitialize)pic_banner).EndInit();
            pnl_numberProjects.ResumeLayout(false);
            pnl_numberProjects.PerformLayout();
            pnl_activeHeader.ResumeLayout(false);
            pnl_activeHeader.PerformLayout();
            tbl_projects.ResumeLayout(false);
            tbl_projects.PerformLayout();
            pnl_activeProjects.ResumeLayout(false);
            pnl_activeProjects.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pic_banner;
        private Label lbl_title;
        private Button btn_newProject;
        private Label lbl_activeHeader;
        private Panel pnl_numberProjects;
        private Panel pnl_activeHeader;
        private Label lbl_activeNumber;
        private TableLayoutPanel tbl_projects;
        private Button btn_row1Open;
        private Label lbl_name;
        private Label lbl_descr;
        private Label lbl_date;
        private Label lbl_Id;
        private Label lbl_row1Id;
        private Label lbl_row1Name;
        private Label lbl_row1Descr;
        private Label lbl_row1Date;
        private Panel pnl_activeProjects;
        private Label label1;
        private Label label2;
    }
}