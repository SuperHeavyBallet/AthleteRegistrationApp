using System.Runtime.InteropServices.Marshalling;

namespace AthleteRegistrationApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            SetupClubComboBox();

            InitializePool(0, 200);
            SetupTreeViewCategories();
        }

        private List<Athlete> athletes = new List<Athlete>();

        private void SetupClubComboBox()
        {
            comboBoxClub.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxClub.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBoxClub.DropDownStyle = ComboBoxStyle.DropDown;
        }

        private void buttonSubmitData_Click(object sender, EventArgs e)
        {

            try
            {
                string firstName = textBoxFirstName.Text.Trim();
                string lastName = textBoxLastName.Text.Trim();
                string club = comboBoxClub.Text.Trim();

                decimal bodyweight = decimal.Parse(textBoxBodyweight.Text);
                DateTime dob = DateTime.Parse(dateTimePickerDoB.Text);

                var groups = Groups.Empty;

                if (checkBoxMaster.Checked) groups = Groups.Master;
                if (checkBoxSenior.Checked) groups = Groups.Senior;
                if (checkBoxAmateur.Checked) groups = Groups.Amateur;
                if (checkBoxJunior23.Checked) groups = Groups.Junior23;
                if (checkBoxJunior19.Checked) groups = Groups.Junior19;
                if (checkBoxFemale.Checked) groups = Groups.Female;

                var arms = new List<Arm>();
                if (checkBoxLeft.Checked) arms.Add(Arm.Left);
                if (checkBoxRight.Checked) arms.Add(Arm.Right);

                int number = DrawRandomNumber();
                

                Athlete athlete = new Athlete(
                    firstName,
                    lastName,
                    bodyweight,
                    dob,
                    club,
                    groups,
                    arms
             
                );

                athlete.Number = number;

                athletes.Add(athlete);

                string key = $"{athlete.Group}|{Arm.Right}|{athlete.WeightCategory}";
                categoryNodes[key].Nodes.Add(athlete.ToString());

                if(!NodeExists(athlete.Club, treeViewClubs.Nodes))
                {
                    AddNewClubNode(athlete.Club);
                }

                clubNodes[athlete.Club].Nodes.Add(athlete.ToString());
                

                ClearInputForm();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public bool NodeExists(string nodeText, TreeNodeCollection nodes)
        {
            foreach(TreeNode node in nodes)
            {
                if(node.Text == nodeText) return true;

                if(NodeExists(nodeText, node.Nodes)) return true;
                
            }
            return false;
        }

        private Dictionary<string, TreeNode> categoryNodes = new Dictionary<string, TreeNode>();
        private Dictionary<string, TreeNode> clubNodes = new Dictionary<string, TreeNode>();

        private void AddNewClubNode(string newClub)
        {
            TreeNode clubNode = treeViewClubs.Nodes.Add(newClub);
            string key = newClub;
            clubNodes[key] = clubNode;

            comboBoxClub.Items.Add(newClub);

        }

        private void SetupTreeViewCategories()
        {
            treeViewAllAthletes.Nodes.Clear();
            categoryNodes.Clear();

            string[] standardCategories = { "-60", "-70", "-80", "-90", "-100", "-110", "+110" };
            string[] amateurCategories = { "-70", "-80", "-90", "+90" };
            string[] femaleCategories = { "-50", "-60", "-70", "+70" };
            Arm[] arms = { Arm.Right, Arm.Left };

            var groupConfigs = new[]
            {
                    new { Groups = new[] { Groups.Master, Groups.Senior, Groups.Junior23, Groups.Junior19 }, Categories = standardCategories },
                    new { Groups = new[] { Groups.Amateur }, Categories = amateurCategories },
                    new { Groups = new[] { Groups.Female }, Categories = femaleCategories }
            };

            

            foreach (var config in groupConfigs)
            {
                foreach (Groups group in config.Groups)
                {
                    TreeNode groupNode = treeViewAllAthletes.Nodes.Add(group.ToString());

                    foreach (Arm arm in arms)
                    {
                        TreeNode armNode = groupNode.Nodes.Add(arm.ToString());

                        foreach (string category in config.Categories)
                        {
                            TreeNode categoryNode = armNode.Nodes.Add(category);

                            string key = $"{group}|{arm}|{category}";
                            categoryNodes[key] = categoryNode;
                        }
                    }
                }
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
            comboBoxClub.Text = string.Empty;

            checkBoxMaster.Checked = false;
            checkBoxJunior19.Checked = false;
            checkBoxJunior23.Checked = false;
            checkBoxSenior.Checked = false;
            checkBoxFemale.Checked = false;
            checkBoxAmateur.Checked = false;
            checkBoxLeft.Checked = false;
            checkBoxRight.Checked = false;
        }

        private List<int> numberPool = new List<int>();
        private Random rng = new Random();

        private void InitializePool(int min, int max)
        {
            numberPool.Clear();

            for (int i = min; i <= max; i++)
            {
                numberPool.Add(i);
            }
        }

        private int DrawRandomNumber()
        {
            if (numberPool.Count == 0)
                throw new InvalidOperationException("No numbers left in pool");

            int index = rng.Next(0, numberPool.Count);
            int value = numberPool[index];

            numberPool.RemoveAt(index);

            return value;
        }



    }
}
