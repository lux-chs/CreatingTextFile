using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace OrganizationProfile
{
    public partial class frmRegistration : Form
    {

        public frmRegistration()
        {
            InitializeComponent();
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            string[] ListOfProgram = new string[]
                    {
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism Management"
                    };

            cbProgram.Items.AddRange(ListOfProgram);
            cbGender.Items.AddRange(new string[] { "Male", "Female" });
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string studentNo = txtStudentNo.Text;
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string mi = txtMiddleInitial.Text;
            string program = cbProgram.Text;
            string gender = cbGender.Text;
            string age = txtAge.Text;
            string birthday = dtpBirthday.Value.ToString("yyyy-MM-dd");
            string contact = txtContactNo.Text;

            string[] info = {
                "Student No.: " + studentNo,
                "Full Name: " + lastName + ", " + firstName + " " + mi + ".",
                "Program: " + program,
                "Gender: " + gender,
                "Age: " + age,
                "Birthday: " + birthday,
                "Contact No. " + contact
            };

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            string fileName = studentNo + ".txt";

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, fileName)))
            {
                foreach (string line in info)
                {
                    outputFile.WriteLine(line);
                }
            }

            MessageBox.Show("Registration saved successfully!\nFile created at: " + docPath,
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
