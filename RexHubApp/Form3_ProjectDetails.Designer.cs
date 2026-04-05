namespace RexHubApp
{
    partial class Form3_ProjectDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3_ProjectDetails));
            pic_banner = new PictureBox();
            lbl_projectTitle = new Label();
            tab_risksTable = new TabControl();
            tab_activeProjects = new TabPage();
            panel1 = new Panel();
            tbl_risks = new TableLayoutPanel();
            btn_editProject = new Button();
            lbl_name = new Label();
            lbl_descr = new Label();
            lbl_date = new Label();
            lbl_ID = new Label();
            lbl_teamHeading = new Label();
            lbl_risksHeading = new Label();
            pnl_team = new Panel();
            splitContainerTeam = new SplitContainer();
            btn_newRisk = new Button();
            btn_overview = new Button();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            ((System.ComponentModel.ISupportInitialize)pic_banner).BeginInit();
            tab_risksTable.SuspendLayout();
            tab_activeProjects.SuspendLayout();
            panel1.SuspendLayout();
            tbl_risks.SuspendLayout();
            pnl_team.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerTeam).BeginInit();
            splitContainerTeam.SuspendLayout();
            SuspendLayout();
            // 
            // pic_banner
            // 
            pic_banner.BorderStyle = BorderStyle.FixedSingle;
            pic_banner.Dock = DockStyle.Top;
            pic_banner.Image = (Image)resources.GetObject("pic_banner.Image");
            pic_banner.Location = new Point(0, 0);
            pic_banner.Name = "pic_banner";
            pic_banner.Size = new Size(1262, 175);
            pic_banner.TabIndex = 1;
            pic_banner.TabStop = false;
            // 
            // lbl_projectTitle
            // 
            lbl_projectTitle.Anchor = AnchorStyles.Right;
            lbl_projectTitle.AutoSize = true;
            lbl_projectTitle.BackColor = Color.Black;
            lbl_projectTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_projectTitle.ForeColor = SystemColors.ButtonHighlight;
            lbl_projectTitle.Location = new Point(912, 121);
            lbl_projectTitle.Name = "lbl_projectTitle";
            lbl_projectTitle.Size = new Size(338, 54);
            lbl_projectTitle.TabIndex = 2;
            lbl_projectTitle.Text = "Project: Example";
            // 
            // tab_risksTable
            // 
            tab_risksTable.Controls.Add(tab_activeProjects);
            tab_risksTable.Controls.Add(tabPage1);
            tab_risksTable.Controls.Add(tabPage2);
            tab_risksTable.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tab_risksTable.Location = new Point(12, 181);
            tab_risksTable.Name = "tab_risksTable";
            tab_risksTable.SelectedIndex = 0;
            tab_risksTable.Size = new Size(1238, 571);
            tab_risksTable.TabIndex = 4;
            // 
            // tab_activeProjects
            // 
            tab_activeProjects.Controls.Add(panel1);
            tab_activeProjects.Controls.Add(lbl_teamHeading);
            tab_activeProjects.Controls.Add(lbl_risksHeading);
            tab_activeProjects.Controls.Add(pnl_team);
            tab_activeProjects.Controls.Add(btn_newRisk);
            tab_activeProjects.Controls.Add(btn_overview);
            tab_activeProjects.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tab_activeProjects.Location = new Point(4, 34);
            tab_activeProjects.Name = "tab_activeProjects";
            tab_activeProjects.Padding = new Padding(3);
            tab_activeProjects.Size = new Size(1230, 533);
            tab_activeProjects.TabIndex = 1;
            tab_activeProjects.Text = "Project Details";
            tab_activeProjects.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(tbl_risks);
            panel1.Location = new Point(6, 208);
            panel1.Name = "panel1";
            panel1.Size = new Size(1218, 264);
            panel1.TabIndex = 10;
            // 
            // tbl_risks
            // 
            tbl_risks.ColumnCount = 5;
            tbl_risks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.00157F));
            tbl_risks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0039063F));
            tbl_risks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.0062447F));
            tbl_risks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.9915619F));
            tbl_risks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.996718F));
            tbl_risks.Controls.Add(btn_editProject, 4, 1);
            tbl_risks.Controls.Add(lbl_name, 1, 0);
            tbl_risks.Controls.Add(lbl_descr, 2, 0);
            tbl_risks.Controls.Add(lbl_date, 3, 0);
            tbl_risks.Controls.Add(lbl_ID, 0, 0);
            tbl_risks.Dock = DockStyle.Fill;
            tbl_risks.Location = new Point(0, 0);
            tbl_risks.Name = "tbl_risks";
            tbl_risks.RowCount = 3;
            tbl_risks.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tbl_risks.RowStyles.Add(new RowStyle());
            tbl_risks.RowStyles.Add(new RowStyle());
            tbl_risks.Size = new Size(1216, 262);
            tbl_risks.TabIndex = 2;
            // 
            // btn_editProject
            // 
            btn_editProject.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_editProject.Location = new Point(1132, 53);
            btn_editProject.Name = "btn_editProject";
            btn_editProject.Size = new Size(81, 42);
            btn_editProject.TabIndex = 6;
            btn_editProject.Text = "Edit";
            btn_editProject.UseVisualStyleBackColor = true;
            // 
            // lbl_name
            // 
            lbl_name.Anchor = AnchorStyles.Left;
            lbl_name.AutoSize = true;
            lbl_name.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_name.Location = new Point(124, 15);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(133, 20);
            lbl_name.TabIndex = 1;
            lbl_name.Text = "Risk Description";
            // 
            // lbl_descr
            // 
            lbl_descr.Anchor = AnchorStyles.Left;
            lbl_descr.AutoSize = true;
            lbl_descr.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_descr.Location = new Point(428, 15);
            lbl_descr.Name = "lbl_descr";
            lbl_descr.Size = new Size(97, 20);
            lbl_descr.TabIndex = 2;
            lbl_descr.Text = "Risk Impact";
            // 
            // lbl_date
            // 
            lbl_date.Anchor = AnchorStyles.Left;
            lbl_date.AutoSize = true;
            lbl_date.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_date.Location = new Point(914, 15);
            lbl_date.Name = "lbl_date";
            lbl_date.Size = new Size(95, 20);
            lbl_date.TabIndex = 3;
            lbl_date.Text = "Risk Status";
            // 
            // lbl_ID
            // 
            lbl_ID.Anchor = AnchorStyles.Left;
            lbl_ID.AutoSize = true;
            lbl_ID.Font = new Font("Microsoft Sans Serif", 10.2F);
            lbl_ID.Location = new Point(3, 15);
            lbl_ID.Name = "lbl_ID";
            lbl_ID.Size = new Size(64, 20);
            lbl_ID.TabIndex = 0;
            lbl_ID.Text = "Risk ID";
            // 
            // lbl_teamHeading
            // 
            lbl_teamHeading.AutoSize = true;
            lbl_teamHeading.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_teamHeading.Location = new Point(6, 9);
            lbl_teamHeading.Name = "lbl_teamHeading";
            lbl_teamHeading.Size = new Size(189, 25);
            lbl_teamHeading.TabIndex = 9;
            lbl_teamHeading.Text = "Development Team:";
            // 
            // lbl_risksHeading
            // 
            lbl_risksHeading.AutoSize = true;
            lbl_risksHeading.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_risksHeading.Location = new Point(6, 180);
            lbl_risksHeading.Name = "lbl_risksHeading";
            lbl_risksHeading.Size = new Size(137, 25);
            lbl_risksHeading.TabIndex = 8;
            lbl_risksHeading.Text = "Risks Tracker:";
            // 
            // pnl_team
            // 
            pnl_team.BorderStyle = BorderStyle.FixedSingle;
            pnl_team.Controls.Add(splitContainerTeam);
            pnl_team.Location = new Point(6, 37);
            pnl_team.Name = "pnl_team";
            pnl_team.Size = new Size(1218, 118);
            pnl_team.TabIndex = 7;
            // 
            // splitContainerTeam
            // 
            splitContainerTeam.Dock = DockStyle.Fill;
            splitContainerTeam.Location = new Point(0, 0);
            splitContainerTeam.Name = "splitContainerTeam";
            splitContainerTeam.Size = new Size(1216, 116);
            splitContainerTeam.SplitterDistance = 405;
            splitContainerTeam.TabIndex = 0;
            // 
            // btn_newRisk
            // 
            btn_newRisk.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_newRisk.Location = new Point(1070, 478);
            btn_newRisk.Name = "btn_newRisk";
            btn_newRisk.Size = new Size(154, 45);
            btn_newRisk.TabIndex = 6;
            btn_newRisk.Text = "New Risk";
            btn_newRisk.UseVisualStyleBackColor = true;
            // 
            // btn_overview
            // 
            btn_overview.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_overview.Location = new Point(6, 478);
            btn_overview.Name = "btn_overview";
            btn_overview.Size = new Size(154, 45);
            btn_overview.TabIndex = 5;
            btn_overview.Text = "< Overview";
            btn_overview.UseVisualStyleBackColor = true;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1230, 533);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Requirements Tracker";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1230, 533);
            tabPage2.TabIndex = 3;
            tabPage2.Text = "Effort Tracker";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // Form3_ProjectDetails
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 753);
            Controls.Add(tab_risksTable);
            Controls.Add(lbl_projectTitle);
            Controls.Add(pic_banner);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Form3_ProjectDetails";
            Text = "Project Details";
            ((System.ComponentModel.ISupportInitialize)pic_banner).EndInit();
            tab_risksTable.ResumeLayout(false);
            tab_activeProjects.ResumeLayout(false);
            tab_activeProjects.PerformLayout();
            panel1.ResumeLayout(false);
            tbl_risks.ResumeLayout(false);
            tbl_risks.PerformLayout();
            pnl_team.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerTeam).EndInit();
            splitContainerTeam.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pic_banner;
        private Label lbl_projectTitle;
        private TabControl tab_risksTable;
        private TabPage tab_activeProjects;
        private TableLayoutPanel tbl_risks;
        private Button btn_editProject;
        private Label lbl_name;
        private Label lbl_descr;
        private Label lbl_date;
        private Label lbl_ID;
        private Button btn_newRisk;
        private Button btn_overview;
        private Panel pnl_team;
        private SplitContainer splitContainerTeam;
        private Label lbl_teamHeading;
        private Label lbl_risksHeading;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Panel panel1;
    }
}