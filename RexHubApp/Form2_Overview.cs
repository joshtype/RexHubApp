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
    public partial class Form2_Overview : Form
    {
        public Form2_Overview()
        {
            InitializeComponent();
        }

        private void btn_newProject_Click(object sender, EventArgs e)
        {
            // Open NewProjectInputForm to create a new project
            NewProjectInputForm newProjectForm = new NewProjectInputForm();
            newProjectForm.ShowDialog();
        }

        private void Form2_Overview_Load(object sender, EventArgs e)
        {
            // Open master project file at .../Data/ProjectData/master_project.yaml

            // Loop through file to parse name, descr, date_created field from each project entry

                // Add row to tbl_projects

                // Populate table fields: col0 = name, col1 = descr, col2 = date_created, col3 = btn_openProject

            // close file
        }
    }
}
