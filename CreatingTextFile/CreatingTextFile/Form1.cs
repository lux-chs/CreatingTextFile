using OrganizationProfile;
using System;
using System.IO;
using System.Windows.Forms;

namespace CreatingTextFile
{
    public partial class FrmLab1 : Form
    {
        public FrmLab1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            FrmFileName frm = new FrmFileName();
            frm.ShowDialog();

            string getInput = txtInput.Text;

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, FrmFileName.SetFileName)))
            {
                outputFile.WriteLine(getInput);
                MessageBox.Show("File successfully created at: " + docPath);
            }

            try
            {
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, FrmFileName.SetFileName)))
                {
                    outputFile.WriteLine(getInput);
                }

                MessageBox.Show("File created successfully at: " + docPath,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                frmRegistration regForm = new frmRegistration();
                regForm.ShowDialog();

                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating file: " + ex.Message);
            }
        }
    }
}
