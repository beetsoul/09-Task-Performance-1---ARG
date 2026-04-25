using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {

        }

        private void submitbtn_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(IDtextbox.Text.Trim(),
                firstnametextbox.Text.Trim(), 
                lastnametextbox.Text.Trim(), 
                positiontextbox.Text.Trim()
            );

            if (string.IsNullOrWhiteSpace(IDtextbox.Text)
                || string.IsNullOrWhiteSpace(firstnametextbox.Text)
                || string.IsNullOrWhiteSpace(lastnametextbox.Text)
                || string.IsNullOrWhiteSpace(positiontextbox.Text))
            {
                MessageBox.Show("Please enter all information needed.",
                    "Missing Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            else
            {

                listEmployee.Rows.Add(emp.id, emp.firstname, emp.lastname, emp.position);
            }
        }
    }
}
