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
            pnl_activeHeader = new Panel();
            lbl_activeNumber = new Label();
            tab_risksTable = new TabControl();
            tab_activeProjects = new TabPage();
            tbl_projects = new TableLayoutPanel();
            btn_editProject = new Button();
            lbl_name = new Label();
            lbl_descr = new Label();
            lbl_date = new Label();
            lbl_ID = new Label();
            ((System.ComponentModel.ISupportInitialize)pic_banner).BeginInit();
            pnl_numberProjects.SuspendLayout();
            pnl_activeHeader.SuspendLayout();
            tab_risksTable.SuspendLayout();
            tab_activeProjects.SuspendLayout();
            tbl_projects.SuspendLayout();
            SuspendLayout();
            // 
            // pic_banner
            // 
            pic_banner.BorderStyle = BorderStyle.FixedSingle;
            pic_banner.Dock = DockStyle.Top;
            pic_banner.Image = (Image)resources.GetObject("pic_banner.Image");
            pic_banner.Location = new Point(0, 0);
            pic_banner.Margin = new Padding(4, 4, 4, 4);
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
            btn_newProject.Font = new Font("Segoe UI", 12F);
            btn_newProject.Location = new Point(1037, 274);
            btn_newProject.Margin = new Padding(4, 4, 4, 4);
            btn_newProject.Name = "btn_newProject";
            btn_newProject.Size = new Size(208, 63);
            btn_newProject.TabIndex = 3;
            btn_newProject.Text = "New Project";
            btn_newProject.UseVisualStyleBackColor = true;
            // 
            // lbl_activeHeader
            // 
            lbl_activeHeader.AutoSize = true;
            lbl_activeHeader.Font = new Font("Segoe UI", 12F);
            lbl_activeHeader.Location = new Point(4, 4);
            lbl_activeHeader.Margin = new Padding(4, 0, 4, 0);
            lbl_activeHeader.Name = "lbl_activeHeader";
            lbl_activeHeader.Size = new Size(244, 28);
            lbl_activeHeader.TabIndex = 4;
            lbl_activeHeader.Text = "Number of Active Projects:";
            // 
            // pnl_numberProjects
            // 
            pnl_numberProjects.BackColor = SystemColors.ButtonHighlight;
            pnl_numberProjects.Controls.Add(lbl_activeNumber);
            pnl_numberProjects.Controls.Add(pnl_activeHeader);
            pnl_numberProjects.Location = new Point(20, 214);
            pnl_numberProjects.Margin = new Padding(4, 4, 4, 4);
            pnl_numberProjects.Name = "pnl_numberProjects";
            pnl_numberProjects.Size = new Size(363, 122);
            pnl_numberProjects.TabIndex = 5;
            // 
            // pnl_activeHeader
            // 
            pnl_activeHeader.Controls.Add(lbl_activeHeader);
            pnl_activeHeader.Location = new Point(0, 0);
            pnl_activeHeader.Margin = new Padding(4, 4, 4, 4);
            pnl_activeHeader.Name = "pnl_activeHeader";
            pnl_activeHeader.Size = new Size(363, 50);
            pnl_activeHeader.TabIndex = 0;
            // 
            // lbl_activeNumber
            // 
            lbl_activeNumber.Anchor = AnchorStyles.Left;
            lbl_activeNumber.AutoSize = true;
            lbl_activeNumber.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_activeNumber.ForeColor = SystemColors.HotTrack;
            lbl_activeNumber.Location = new Point(12, 60);
            lbl_activeNumber.Margin = new Padding(4, 0, 4, 0);
            lbl_activeNumber.Name = "lbl_activeNumber";
            lbl_activeNumber.Size = new Size(32, 41);
            lbl_activeNumber.TabIndex = 1;
            lbl_activeNumber.Text = "x";
            // 
            // tab_risksTable
            // 
            tab_risksTable.Controls.Add(tab_activeProjects);
            tab_risksTable.Location = new Point(16, 378);
            tab_risksTable.Margin = new Padding(4, 4, 4, 4);
            tab_risksTable.Name = "tab_risksTable";
            tab_risksTable.SelectedIndex = 0;
            tab_risksTable.Size = new Size(1233, 362);
            tab_risksTable.TabIndex = 6;
            // 
            // tab_activeProjects
            // 
            tab_activeProjects.Controls.Add(tbl_projects);
            tab_activeProjects.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tab_activeProjects.Location = new Point(4, 37);
            tab_activeProjects.Margin = new Padding(4, 4, 4, 4);
            tab_activeProjects.Name = "tab_activeProjects";
            tab_activeProjects.Padding = new Padding(4, 4, 4, 4);
            tab_activeProjects.Size = new Size(1225, 321);
            tab_activeProjects.TabIndex = 1;
            tab_activeProjects.Text = "Active Projects";
            tab_activeProjects.UseVisualStyleBackColor = true;
            // 
            // tbl_projects
            // 
            tbl_projects.ColumnCount = 5;
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.00157F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0039063F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.0062447F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.9915619F));
            tbl_projects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.996718F));
            tbl_projects.Controls.Add(btn_editProject, 4, 1);
            tbl_projects.Controls.Add(lbl_name, 1, 0);
            tbl_projects.Controls.Add(lbl_descr, 2, 0);
            tbl_projects.Controls.Add(lbl_date, 3, 0);
            tbl_projects.Controls.Add(lbl_ID, 0, 0);
            tbl_projects.Location = new Point(5, 8);
            tbl_projects.Margin = new Padding(4, 4, 4, 4);
            tbl_projects.Name = "tbl_projects";
            tbl_projects.RowCount = 3;
            tbl_projects.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tbl_projects.RowStyles.Add(new RowStyle());
            tbl_projects.RowStyles.Add(new RowStyle());
            tbl_projects.Size = new Size(1212, 305);
            tbl_projects.TabIndex = 2;
            // 
            // btn_editProject
            // 
            btn_editProject.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_editProject.Location = new Point(1130, 74);
            btn_editProject.Margin = new Padding(4, 4, 4, 4);
            btn_editProject.Name = "btn_editProject";
            btn_editProject.Size = new Size(78, 59);
            btn_editProject.TabIndex = 6;
            btn_editProject.Text = "Edit";
            btn_editProject.UseVisualStyleBackColor = true;
            // 
            // lbl_name
            // 
            lbl_name.Anchor = AnchorStyles.Left;
            lbl_name.AutoSize = true;
            lbl_name.Font = new Font("Segoe UI", 12F);
            lbl_name.Location = new Point(125, 21);
            lbl_name.Margin = new Padding(4, 0, 4, 0);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(130, 28);
            lbl_name.TabIndex = 1;
            lbl_name.Text = "Project Name";
            // 
            // lbl_descr
            // 
            lbl_descr.Anchor = AnchorStyles.Left;
            lbl_descr.AutoSize = true;
            lbl_descr.Font = new Font("Segoe UI", 12F);
            lbl_descr.Location = new Point(428, 21);
            lbl_descr.Margin = new Padding(4, 0, 4, 0);
            lbl_descr.Name = "lbl_descr";
            lbl_descr.Size = new Size(178, 28);
            lbl_descr.TabIndex = 2;
            lbl_descr.Text = "Project Description";
            // 
            // lbl_date
            // 
            lbl_date.Anchor = AnchorStyles.Left;
            lbl_date.AutoSize = true;
            lbl_date.Font = new Font("Segoe UI", 12F);
            lbl_date.Location = new Point(912, 21);
            lbl_date.Margin = new Padding(4, 0, 4, 0);
            lbl_date.Name = "lbl_date";
            lbl_date.Size = new Size(126, 28);
            lbl_date.TabIndex = 3;
            lbl_date.Text = "Date Created";
            // 
            // lbl_ID
            // 
            lbl_ID.Anchor = AnchorStyles.Left;
            lbl_ID.AutoSize = true;
            lbl_ID.Font = new Font("Segoe UI", 12F);
            lbl_ID.Location = new Point(4, 21);
            lbl_ID.Margin = new Padding(4, 0, 4, 0);
            lbl_ID.Name = "lbl_ID";
            lbl_ID.Size = new Size(97, 28);
            lbl_ID.TabIndex = 0;
            lbl_ID.Text = "Project ID";
            // 
            // Form2_Overview
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 753);
            Controls.Add(tab_risksTable);
            Controls.Add(pnl_numberProjects);
            Controls.Add(btn_newProject);
            Controls.Add(lbl_title);
            Controls.Add(pic_banner);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form2_Overview";
            Text = "Projects Overview";
            ((System.ComponentModel.ISupportInitialize)pic_banner).EndInit();
            pnl_numberProjects.ResumeLayout(false);
            pnl_numberProjects.PerformLayout();
            pnl_activeHeader.ResumeLayout(false);
            pnl_activeHeader.PerformLayout();
            tab_risksTable.ResumeLayout(false);
            tab_activeProjects.ResumeLayout(false);
            tbl_projects.ResumeLayout(false);
            tbl_projects.PerformLayout();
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
        private TabControl tab_risksTable;
        private TabPage tab_activeProjects;
        private TableLayoutPanel tbl_projects;
        private Button btn_editProject;
        private Label lbl_name;
        private Label lbl_descr;
        private Label lbl_date;
        private Label lbl_ID;
    }
}