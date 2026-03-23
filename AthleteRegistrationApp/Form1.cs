using System.Runtime.InteropServices.Marshalling;

namespace AthleteRegistrationApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private List<Athlete> athletes = new List<Athlete>();

        private void buttonSubmitData_Click(object sender, EventArgs e)
        {

            try
            {
                string firstName = textBoxFirstName.Text;
                string lastName = textBoxLastName.Text;
                string club = textBoxClub.Text;

                decimal bodyweight = decimal.Parse(textBoxBodyweight.Text);
                DateTime dob = DateTime.Parse(dateTimePickerDoB.Text);

                var groups = new List<Group>();
                if (checkBoxMaster.Checked) groups.Add(Group.Master);
                if (checkBoxSenior.Checked) groups.Add(Group.Senior);
                if (checkBoxAmateur.Checked) groups.Add(Group.Amateur);
                if (checkBoxJunior23.Checked) groups.Add(Group.Junior23);
                if (checkBoxJunior19.Checked) groups.Add(Group.Junior19);
                if (checkBoxFemale.Checked) groups.Add(Group.Female);

                var arms = new List<Arm>();
                if (checkBoxLeft.Checked) arms.Add(Arm.Left);
                if (checkBoxRight.Checked) arms.Add(Arm.Right);

                Athlete athlete = new Athlete(
                    firstName,
                    lastName,
                    bodyweight,
                    dob,
                    club,
                    groups,
                    arms
                );

                athletes.Add(athlete);
                RefreshLists();

                ClearInputForm();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void RefreshLists()
        {
            listBoxAllAthletes.Items.Clear();
            listBoxAllMaster.Items.Clear();
            listBoxAllSenior.Items.Clear();
            listBoxAllAmateur.Items.Clear();

            foreach (var athlete in athletes)
            {
                listBoxAllAthletes.Items.Add(athlete);

                if (athlete.Groups.Contains(Group.Master))
                    listBoxAllMaster.Items.Add(athlete);

                if (athlete.Groups.Contains(Group.Senior))
                    listBoxAllSenior.Items.Add(athlete);

                if (athlete.Groups.Contains(Group.Amateur))
                    listBoxAllAmateur.Items.Add(athlete);
            }
        }

        private void buttonClearForm_Click(object sender, EventArgs e)
        {
            ClearInputForm();
        }

        private void ClearInputForm()
        {
            textBoxFirstName.Text = string.Empty;
            textBoxLastName.Text = string.Empty;
            textBoxBodyweight.Text = string.Empty;
            dateTimePickerDoB.Text = string.Empty;
            textBoxClub.Text = string.Empty;

            checkBoxMaster.Checked = false;
            checkBoxJunior19.Checked = false;
            checkBoxJunior23.Checked = false;
            checkBoxSenior.Checked = false;
            checkBoxFemale.Checked = false;
            checkBoxAmateur.Checked = false;
            checkBoxLeft.Checked = false;
            checkBoxRight.Checked = false;
        }

   
    }
}
