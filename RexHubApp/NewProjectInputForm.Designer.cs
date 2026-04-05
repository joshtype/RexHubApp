namespace RexHubApp
{
    partial class NewProjectInputForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewProjectInputForm));
            pnl_projectInfo = new Panel();
            lbl_slash2 = new Label();
            text_mgr = new TextBox();
            lbl_mgr = new Label();
            lbl_slash1 = new Label();
            lbl_heading1 = new Label();
            text_yyyy = new TextBox();
            lbl_date = new Label();
            text_descr = new TextBox();
            text_dd = new TextBox();
            text_name = new TextBox();
            text_mm = new TextBox();
            lbl_descr = new Label();
            lbl_name = new Label();
            pnl_teamInfo = new Panel();
            btn_addMember = new Button();
            lbl_headerCol1 = new Label();
            lbl_headerCol0 = new Label();
            tbl_team = new TableLayoutPanel();
            btn_removeMember = new Button();
            text_member = new TextBox();
            lbl_addMember = new Label();
            lbl_teamMembers = new Label();
            lbl_heading2 = new Label();
            pnl_note = new Panel();
            lbl_note = new Label();
            btn_createProject = new Button();
            btn_clearForm = new Button();
            btn_backCancel = new Button();
            pnl_projectInfo.SuspendLayout();
            pnl_teamInfo.SuspendLayout();
            tbl_team.SuspendLayout();
            pnl_note.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_projectInfo
            // 
            pnl_projectInfo.BackColor = SystemColors.ButtonHighlight;
            pnl_projectInfo.BorderStyle = BorderStyle.FixedSingle;
            pnl_projectInfo.Controls.Add(lbl_slash2);
            pnl_projectInfo.Controls.Add(text_mgr);
            pnl_projectInfo.Controls.Add(lbl_mgr);
            pnl_projectInfo.Controls.Add(lbl_slash1);
            pnl_projectInfo.Controls.Add(lbl_heading1);
            pnl_projectInfo.Controls.Add(text_yyyy);
            pnl_projectInfo.Controls.Add(lbl_date);
            pnl_projectInfo.Controls.Add(text_descr);
            pnl_projectInfo.Controls.Add(text_dd);
            pnl_projectInfo.Controls.Add(text_name);
            pnl_projectInfo.Controls.Add(text_mm);
            pnl_projectInfo.Controls.Add(lbl_descr);
            pnl_projectInfo.Controls.Add(lbl_name);
            pnl_projectInfo.Location = new Point(12, 12);
            pnl_projectInfo.Name = "pnl_projectInfo";
            pnl_projectInfo.Size = new Size(533, 296);
            pnl_projectInfo.TabIndex = 0;
            // 
            // lbl_slash2
            // 
            lbl_slash2.AutoSize = true;
            lbl_slash2.Location = new Point(291, 249);
            lbl_slash2.Name = "lbl_slash2";
            lbl_slash2.Size = new Size(15, 20);
            lbl_slash2.TabIndex = 9;
            lbl_slash2.Text = "/";
            // 
            // text_mgr
            // 
            text_mgr.Font = new Font("Microsoft Sans Serif", 10.2F);
            text_mgr.Location = new Point(170, 200);
            text_mgr.MaxLength = 75;
            text_mgr.Name = "text_mgr";
            text_mgr.PlaceholderText = "1 - 75 characters";
            text_mgr.Size = new Size(238, 27);
            text_mgr.TabIndex = 2;
            // 
            // lbl_mgr
            // 
            lbl_mgr.AutoSize = true;
            lbl_mgr.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_mgr.Location = new Point(39, 209);
            lbl_mgr.Name = "lbl_mgr";
            lbl_mgr.Size = new Size(114, 18);
            lbl_mgr.TabIndex = 0;
            lbl_mgr.Text = "Manager Name:";
            // 
            // lbl_slash1
            // 
            lbl_slash1.AutoSize = true;
            lbl_slash1.Location = new Point(219, 249);
            lbl_slash1.Name = "lbl_slash1";
            lbl_slash1.Size = new Size(15, 20);
            lbl_slash1.TabIndex = 8;
            lbl_slash1.Text = "/";
            // 
            // lbl_heading1
            // 
            lbl_heading1.AutoSize = true;
            lbl_heading1.Font = new Font("Microsoft Sans Serif", 12F);
            lbl_heading1.Location = new Point(180, 5);
            lbl_heading1.Name = "lbl_heading1";
            lbl_heading1.Size = new Size(109, 25);
            lbl_heading1.TabIndex = 2;
            lbl_heading1.Text = "Project Info";
            // 
            // text_yyyy
            // 
            text_yyyy.Font = new Font("Microsoft Sans Serif", 10.2F);
            text_yyyy.Location = new Point(312, 245);
            text_yyyy.MaxLength = 4;
            text_yyyy.Name = "text_yyyy";
            text_yyyy.PlaceholderText = "yyyy";
            text_yyyy.Size = new Size(96, 27);
            text_yyyy.TabIndex = 7;
            // 
            // lbl_date
            // 
            lbl_date.AutoSize = true;
            lbl_date.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_date.Location = new Point(54, 254);
            lbl_date.Name = "lbl_date";
            lbl_date.Size = new Size(99, 18);
            lbl_date.TabIndex = 4;
            lbl_date.Text = "Date Created:";
            // 
            // text_descr
            // 
            text_descr.Font = new Font("Microsoft Sans Serif", 10.2F);
            text_descr.Location = new Point(170, 90);
            text_descr.MaxLength = 500;
            text_descr.Multiline = true;
            text_descr.Name = "text_descr";
            text_descr.PlaceholderText = "1 - 500 characters";
            text_descr.Size = new Size(301, 91);
            text_descr.TabIndex = 3;
            // 
            // text_dd
            // 
            text_dd.Font = new Font("Microsoft Sans Serif", 10.2F);
            text_dd.Location = new Point(240, 245);
            text_dd.MaxLength = 2;
            text_dd.Name = "text_dd";
            text_dd.PlaceholderText = "dd";
            text_dd.Size = new Size(48, 27);
            text_dd.TabIndex = 6;
            // 
            // text_name
            // 
            text_name.Font = new Font("Microsoft Sans Serif", 10.2F);
            text_name.Location = new Point(170, 50);
            text_name.MaxLength = 100;
            text_name.Name = "text_name";
            text_name.PlaceholderText = "1 - 100 characters";
            text_name.Size = new Size(301, 27);
            text_name.TabIndex = 2;
            // 
            // text_mm
            // 
            text_mm.Font = new Font("Microsoft Sans Serif", 10.2F);
            text_mm.Location = new Point(170, 245);
            text_mm.MaxLength = 2;
            text_mm.Name = "text_mm";
            text_mm.PlaceholderText = "mm";
            text_mm.Size = new Size(48, 27);
            text_mm.TabIndex = 5;
            // 
            // lbl_descr
            // 
            lbl_descr.AutoSize = true;
            lbl_descr.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_descr.Location = new Point(66, 89);
            lbl_descr.Name = "lbl_descr";
            lbl_descr.Size = new Size(87, 18);
            lbl_descr.TabIndex = 1;
            lbl_descr.Text = "Description:";
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_name.Location = new Point(50, 58);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(103, 18);
            lbl_name.TabIndex = 0;
            lbl_name.Text = "Project Name:";
            // 
            // pnl_teamInfo
            // 
            pnl_teamInfo.BackColor = SystemColors.ButtonHighlight;
            pnl_teamInfo.BorderStyle = BorderStyle.FixedSingle;
            pnl_teamInfo.Controls.Add(btn_addMember);
            pnl_teamInfo.Controls.Add(lbl_headerCol1);
            pnl_teamInfo.Controls.Add(lbl_headerCol0);
            pnl_teamInfo.Controls.Add(tbl_team);
            pnl_teamInfo.Controls.Add(text_member);
            pnl_teamInfo.Controls.Add(lbl_addMember);
            pnl_teamInfo.Controls.Add(lbl_teamMembers);
            pnl_teamInfo.Controls.Add(lbl_heading2);
            pnl_teamInfo.Location = new Point(12, 314);
            pnl_teamInfo.Name = "pnl_teamInfo";
            pnl_teamInfo.Size = new Size(533, 260);
            pnl_teamInfo.TabIndex = 1;
            // 
            // btn_addMember
            // 
            btn_addMember.Font = new Font("Microsoft Sans Serif", 10.2F);
            btn_addMember.Location = new Point(412, 50);
            btn_addMember.Name = "btn_addMember";
            btn_addMember.Size = new Size(59, 27);
            btn_addMember.TabIndex = 9;
            btn_addMember.Text = "Add";
            btn_addMember.UseVisualStyleBackColor = true;
            btn_addMember.Click += btn_addMember_Click;
            // 
            // lbl_headerCol1
            // 
            lbl_headerCol1.AutoSize = true;
            lbl_headerCol1.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_headerCol1.Location = new Point(407, 96);
            lbl_headerCol1.Name = "lbl_headerCol1";
            lbl_headerCol1.Size = new Size(64, 18);
            lbl_headerCol1.TabIndex = 2;
            lbl_headerCol1.Text = "Remove";
            // 
            // lbl_headerCol0
            // 
            lbl_headerCol0.AutoSize = true;
            lbl_headerCol0.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_headerCol0.Location = new Point(170, 96);
            lbl_headerCol0.Name = "lbl_headerCol0";
            lbl_headerCol0.Size = new Size(104, 18);
            lbl_headerCol0.TabIndex = 1;
            lbl_headerCol0.Text = "Member name";
            // 
            // tbl_team
            // 
            tbl_team.ColumnCount = 2;
            tbl_team.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.40199F));
            tbl_team.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.5980072F));
            tbl_team.Controls.Add(btn_removeMember, 1, 0);
            tbl_team.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbl_team.Location = new Point(170, 118);
            tbl_team.Name = "tbl_team";
            tbl_team.RowCount = 2;
            tbl_team.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tbl_team.RowStyles.Add(new RowStyle(SizeType.Percent, 72F));
            tbl_team.Size = new Size(301, 125);
            tbl_team.TabIndex = 8;
            // 
            // btn_removeMember
            // 
            btn_removeMember.Dock = DockStyle.Fill;
            btn_removeMember.Font = new Font("Microsoft Sans Serif", 10.2F);
            btn_removeMember.Location = new Point(242, 3);
            btn_removeMember.Name = "btn_removeMember";
            btn_removeMember.Size = new Size(56, 29);
            btn_removeMember.TabIndex = 0;
            btn_removeMember.Text = "X";
            btn_removeMember.UseVisualStyleBackColor = true;
            // 
            // text_member
            // 
            text_member.Location = new Point(170, 50);
            text_member.MaxLength = 75;
            text_member.Name = "text_member";
            text_member.PlaceholderText = "1 - 75 characters";
            text_member.Size = new Size(238, 27);
            text_member.TabIndex = 7;
            // 
            // lbl_addMember
            // 
            lbl_addMember.AutoSize = true;
            lbl_addMember.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_addMember.Location = new Point(57, 59);
            lbl_addMember.Name = "lbl_addMember";
            lbl_addMember.Size = new Size(96, 18);
            lbl_addMember.TabIndex = 6;
            lbl_addMember.Text = "Add Member:";
            // 
            // lbl_teamMembers
            // 
            lbl_teamMembers.AutoSize = true;
            lbl_teamMembers.Font = new Font("Microsoft Sans Serif", 9F);
            lbl_teamMembers.Location = new Point(36, 118);
            lbl_teamMembers.Name = "lbl_teamMembers";
            lbl_teamMembers.Size = new Size(117, 18);
            lbl_teamMembers.TabIndex = 5;
            lbl_teamMembers.Text = "Team Members:";
            // 
            // lbl_heading2
            // 
            lbl_heading2.AutoSize = true;
            lbl_heading2.Font = new Font("Microsoft Sans Serif", 12F);
            lbl_heading2.Location = new Point(185, 5);
            lbl_heading2.Name = "lbl_heading2";
            lbl_heading2.Size = new Size(100, 25);
            lbl_heading2.TabIndex = 3;
            lbl_heading2.Text = "Team Info";
            // 
            // pnl_note
            // 
            pnl_note.BackColor = SystemColors.ButtonHighlight;
            pnl_note.BorderStyle = BorderStyle.FixedSingle;
            pnl_note.Controls.Add(lbl_note);
            pnl_note.Location = new Point(12, 580);
            pnl_note.Name = "pnl_note";
            pnl_note.Size = new Size(533, 72);
            pnl_note.TabIndex = 2;
            // 
            // lbl_note
            // 
            lbl_note.AutoSize = true;
            lbl_note.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_note.Location = new Point(77, 17);
            lbl_note.Name = "lbl_note";
            lbl_note.Size = new Size(359, 36);
            lbl_note.TabIndex = 3;
            lbl_note.Text = "Use Risks Tracker, Requirements Tracker, and Effort\r\nTracker to add risks, requirements, and effort logs.";
            // 
            // btn_createProject
            // 
            btn_createProject.Font = new Font("Microsoft Sans Serif", 10.2F);
            btn_createProject.Location = new Point(402, 658);
            btn_createProject.Name = "btn_createProject";
            btn_createProject.Size = new Size(143, 38);
            btn_createProject.TabIndex = 4;
            btn_createProject.Text = "Create Project >";
            btn_createProject.UseVisualStyleBackColor = true;
            // 
            // btn_clearForm
            // 
            btn_clearForm.Font = new Font("Microsoft Sans Serif", 10.2F);
            btn_clearForm.Location = new Point(211, 658);
            btn_clearForm.Name = "btn_clearForm";
            btn_clearForm.Size = new Size(143, 38);
            btn_clearForm.TabIndex = 5;
            btn_clearForm.Text = "Clear Form";
            btn_clearForm.UseVisualStyleBackColor = true;
            btn_clearForm.Click += btn_clearForm_Click;
            // 
            // btn_backCancel
            // 
            btn_backCancel.Font = new Font("Microsoft Sans Serif", 10.2F);
            btn_backCancel.Location = new Point(12, 658);
            btn_backCancel.Name = "btn_backCancel";
            btn_backCancel.Size = new Size(143, 38);
            btn_backCancel.TabIndex = 6;
            btn_backCancel.Text = "< Cancel";
            btn_backCancel.UseVisualStyleBackColor = true;
            btn_backCancel.Click += btn_backCancel_Click;
            // 
            // NewProjectInputForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(557, 703);
            Controls.Add(btn_backCancel);
            Controls.Add(btn_clearForm);
            Controls.Add(btn_createProject);
            Controls.Add(pnl_note);
            Controls.Add(pnl_teamInfo);
            Controls.Add(pnl_projectInfo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "NewProjectInputForm";
            Text = "Create Project";
            pnl_projectInfo.ResumeLayout(false);
            pnl_projectInfo.PerformLayout();
            pnl_teamInfo.ResumeLayout(false);
            pnl_teamInfo.PerformLayout();
            tbl_team.ResumeLayout(false);
            pnl_note.ResumeLayout(false);
            pnl_note.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_projectInfo;
        private Panel pnl_teamInfo;
        private TextBox text_name;
        private Label lbl_descr;
        private Label lbl_name;
        private TextBox text_descr;
        private Label lbl_date;
        private Label lbl_heading1;
        private Label lbl_heading2;
        private TextBox text_mgr;
        private Label lbl_mgr;
        private TextBox text_dd;
        private TextBox text_mm;
        private Label lbl_slash2;
        private Label lbl_slash1;
        private TextBox text_yyyy;
        private Panel pnl_note;
        private Label lbl_note;
        private Button btn_createProject;
        private Button btn_clearForm;
        private TableLayoutPanel tbl_team;
        private TextBox text_member;
        private Label lbl_addMember;
        private Label lbl_teamMembers;
        private Button btn_removeMember;
        private Button btn_addMember;
        private Label lbl_headerCol1;
        private Label lbl_headerCol0;
        private Button btn_backCancel;
    }
}