namespace Monoploy
{
    public partial class Form2 : Form
    {
        int counter = 1;
        int maxCount = 4;
        public List<string> tokens = [];

        public Form2()
        {
            InitializeComponent();
            cmb_number.Items.AddRange(["2", "3", "4"]);
        }

        private void NumberofPlayers(object sender, EventArgs e)
        {
            int numberofplayers = int.Parse(cmb_number.Text);
            cmb_number.Items.Clear();
            cmb_number.Items.AddRange(["Car", "Ship", "Guitar", "Man", "Boot", "Hat", "WheelBurrow"]);
            grp_tokens.Visible = true;
            label1.Text = $"Select Player {counter} token";
            cmb_number.SelectedIndex = 0;
            maxCount = numberofplayers + 1;
            btn_next.Click -= NumberofPlayers;
            btn_next.Click += TokenSelect;
        }

        private void TokenSelect(object sender, EventArgs e)
        {
            List<PictureBox> PictureBoxes = new() { img_WheelBurrow, img_Man, img_Hat, img_Guitar, img_Car, img_Boot, img_Ship };
            foreach (PictureBox pictureBox in PictureBoxes)
            {
                if (cmb_number.Text.Equals(pictureBox.Name.Replace("img_", ""), StringComparison.OrdinalIgnoreCase))
                {
                    pictureBox.Visible = false;
                    tokens.Add(cmb_number.Text);
                    cmb_number.Items.Remove(cmb_number.Text);
                    break;
                }
            }
            if (counter < maxCount)
            {
                counter++;
                label1.Text = $"Select Player {counter} token";
                cmb_number.SelectedIndex = 0;

                if (counter == maxCount)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}
