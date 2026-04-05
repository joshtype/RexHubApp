using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RexHubApp
{
    public partial class NewProjectInputForm : Form
    {
        public NewProjectInputForm()
        {
            InitializeComponent();
        }

        private void btn_backCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_clearForm_Click(object sender, EventArgs e)
        {
            text_name.Clear();
            text_descr.Clear();
            text_mgr.Clear();
            text_mm.Clear();
            text_dd.Clear();
            text_yyyy.Clear();
            text_member.Clear();

            tbl_team.Controls.Clear();
            tbl_team.RowStyles.Clear();
            tbl_team.RowCount = 0;
        }

        private void btn_addMember_Click(object sender, EventArgs e)
        {
            // Check if empty
            if (string.IsNullOrWhiteSpace(text_member.Text))
            {
                MessageBox.Show("Please enter a team member name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string name = text_member.Text.Trim();
                AddMemberToTeamTable(name);
                text_member.Clear();
            }
        }

        private void AddMemberToTeamTable(string name)
        {
            int row = tbl_team.RowCount++;  // get current row count
            tbl_team.RowStyles.Add(new RowStyle(SizeType.AutoSize));  // add next row

            Label lbl_name = new Label  // config name lbl for col0
            {
                Text = name,
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };

            Button btn_remove = new Button  // config X btn for col1
            {
                Text = "X",
                AutoSize = true,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Microsoft Sans Serif", 10),
                FlatStyle = FlatStyle.Flat
            };

            btn_remove.Click += (s, e) =>
            {
                RemoveMemberFromTeamTable(lbl_name);  // remove member method
            };

            tbl_team.Controls.Add(lbl_name, 0, row);    // add name lbl to col0 of new row
            tbl_team.Controls.Add(btn_remove, 1, row);  // add X btn to col1 of new row
        }

        private void RemoveMemberFromTeamTable(Label lbl_name)
        {
            int row = tbl_team.GetRow(lbl_name);  // get row index with name

            // Remove controls in row
            for (int i = tbl_team.Controls.Count - 1; i>= 0; i--)
            {
                Control cntrl = tbl_team.Controls[i];
                if (tbl_team.GetRow(cntrl) == row)
                {
                    tbl_team.Controls.Remove(cntrl);
                    cntrl.Dispose();
                }
            }

            // Shift rows up
            for (int i = row + 1; i < tbl_team.RowCount; i++)
            {
                for (int j = 0; j < tbl_team.ColumnCount; j++)
                {
                    Control cntrl = tbl_team.GetControlFromPosition(j, i);
                    
                    if (cntrl != null) tbl_team.SetRow(cntrl, i - 1);
                }
            }
        }
    }
}
