using System;
using System.Windows.Forms;
using StudentNamespace;

namespace StudentInfoApplication
{

    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {
            InitializeComponent();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtID.Text); 
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;

                StudentInfo student = new StudentInfo(id, firstName, lastName);

                lstID.Items.Add(student.ID);
                lstFirstName.Items.Add(student.FirstName);
                lstLastName.Items.Add(student.LastName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

