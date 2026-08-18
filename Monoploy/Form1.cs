using Microsoft.VisualBasic.ApplicationServices;
using System.IO;
using System.Windows.Forms;

namespace Monoploy
{
    public partial class Form1 : Form
    {
        ImageClass imageClass = new();
        Random random = new();
        public List<PictureBox> players;
        int[,] positions = {{800,650},{685,650},{615,650},{545,650},{475,650},{400,650},{330,650},{260,650},{190,650},{120,650},{5,630},{25,570},{25,515},{25,450},{25,390},
        {25,335},{25,275},{25,215},{25,160},{25,100},{25,15},{120,15},{190,15},{260,15},{330,15},{400,15},{470,15},{545,15},{615,15},{685,15},{800,15},{800,100},{800,160},
        {800,220},{800,280},{800,335},{800,395},{800,450},{800,510},{800,570},{50,630}};
        public List<List<string>> properties = [[
        "0,1,Mediterranean Avenue,60,2,0",
        "0,3,Baltic Avenue,60,4,0",
        "1,6,Oriental Avenue,100,6,0",
        "1,8,Vermont Avenue,100,6,0",
        "1,9,Connecticut Avenue,120,8,0",
        "2,11,St. Charles Place,140,10,0",
        "2,13,States Avenue,140,10,0",
        "2,14,Virginia Avenue,160,12,0",
        "3,16,St. James Place,180,14,0",
        "3,18,Tennessee Avenue,180,14,0",
        "3,19,New York Avenue,200,16,0",
        "4,21,Kentucky Avenue,220,18,0",
        "4,23,Indiana Avenue,220,18,0",
        "4,24,Illinois Avenue,240,20,0",
        "5,26,Atlantic Avenue,260,22,0",
        "5,27,Ventnor Avenue,260,22,0",
        "5,29,Marvin Gardens,280,24,0",
        "6,31,Pacific Avenue,300,26,0",
        "6,32,North Carolina Avenue,300,26,0",
        "6,34,Pennsylvania Avenue,320,28,0",
        "7,37,Park Place,350,35,0",
        "7,39,Boardwalk,400,50,0",
        "8,5,Reading Railroad,200,25,0",
        "8,15,Pennsylvania Railroad,200,25,0",
        "8,25,B. & O. Railroad,200,25,0",
        "8,35,Short Line,200,25,0",
        "9,12,Electric Company,150,4,0",
        "9,28,Water Works,150,4,0"
        ]];
        public int[] setsize = { 2, 3, 3, 3, 3, 3, 3, 2, 4, 2 };
        public int[] rentmulti = { 1, 2, 5, 15, 45, 80, 125 };
        public int[] playerpositions;
        public int[] playermoney;
        public int numberofplayers = 0;
        public int currentplayer = 1;
        public int dicetotal;
        public bool doubledice;
        public int doubledicecount = 0;
        public int[] jail;
        public bool[] outgame = { true, true, true, true, true};

        Form5 propertylist;

        public Form1()
        {
            InitializeComponent();
            Form2 form2 = new();
            form2.ShowDialog();
            players = new() { player1, player2, player3, player4 };
            List<string> tokens = form2.tokens;
            playerpositions = new int[tokens.Count + 1];
            playermoney = new int[tokens.Count + 1];
            jail = new int[tokens.Count + 1];
            for (int i = 0; i < tokens.Count; i++)
            {
                numberofplayers++;
                players[i].Visible = true;
                players[i].Image = imageClass.GetTokenImage(tokens[i]);
                playermoney[i + 1] = 1500;
                outgame[i + 1] = false;
                properties.Add(new List<string>());
            }
            propertylist = new(this);
            propertylist.Show();
        }

        private async void RollDice(object sender, EventArgs e)
        {
            int roll1 = 0, roll2 = 0;
            for (int i = 0; i < 10; i++)
            {
                roll1 = random.Next(6) + 1;
                Dice1.Image = imageClass.GetDiceImage(roll1);
                Dice1.Refresh();
                roll2 = random.Next(6) + 1;
                Dice2.Image = imageClass.GetDiceImage(roll2);
                Dice2.Refresh();
                await Task.Delay(300);
            }
            dicetotal = roll1 + roll2;
            doubledice = false;
            if (roll1 == roll2)
            {
                doubledice = true;
                jail[currentplayer] = 0;
                doubledicecount++;
                if (playerpositions[currentplayer] == 40) playerpositions[currentplayer] = 10;
            }
            if (playerpositions[currentplayer] != 40)
            {
                if (doubledicecount >= 3)
                {
                    MessageBox.Show("You rolled doubles three times in a row and are sent to jail");
                    playerpositions[currentplayer] = 40;
                    MoveToken(1, true);
                    Jail();
                    NextTurn();
                    return;
                }
                else
                {
                    if (!doubledice) doubledicecount = 0;
                    MoveToken(dicetotal, false);
                    CheckSpot(false);
                }
            }
            else
            {
                Jail();
            }
            NextTurn();
        }

        public void MoveToken(int spacesmove, bool jump)
        {
            for (int i = spacesmove; i >= 1; i--)
            {
                if (!jump)
                {
                    playerpositions[currentplayer]++;
                    if (playerpositions[currentplayer] >= positions.GetLength(0) - 1) { playerpositions[currentplayer] = 0; playermoney[currentplayer] += 200; }
                }
                int x = positions[playerpositions[currentplayer], 0];
                int y = positions[playerpositions[currentplayer], 1];
                Point newspot = new();
                switch (currentplayer)
                {
                    case 1:
                        newspot = new Point(x, y);
                        break;
                    case 2:
                        newspot = new Point(x + 25, y);
                        if (playerpositions[2] == 10) newspot = new Point(5, 655);
                        break;
                    case 3:
                        newspot = new Point(x, y + 25);
                        if (playerpositions[3] == 10) newspot = new Point(40, 690);
                        break;
                    case 4:
                        newspot = new Point(x + 25, y + 25);
                        if (playerpositions[4] == 10) newspot = new Point(65, 690);
                        break;
                }
                players[currentplayer - 1].Location = newspot;
                Thread.Sleep(500);
            }
        }

        public void NextTurn()
        {
            if (!doubledice || playerpositions[currentplayer] == 40) currentplayer++;
            if (currentplayer >= playerpositions.Length) currentplayer = 1;
            if (outgame[currentplayer])
            {
                NextTurn();
                return;
            }
            txt_player.Text = "Player " + currentplayer.ToString();
            txt_money.Text = playermoney[currentplayer].ToString("C");
            txt_jail.Visible = false;
            btn_payjail.Visible = false;
            btn_cardjail.Visible = false;
            if (jail[currentplayer] > 0)
            {
                btn_payjail.Visible = true;
                txt_jail.Visible = true;
                txt_jail.Text = "Jail Turns Left: " + jail[currentplayer];
                foreach (var owned in properties[currentplayer])
                {
                    string[] bits = owned.Split(',');
                    if (bits[0] == "10")
                    {
                        btn_cardjail.Visible = true;
                    }
                }
            }            
            propertylist.UpdateList();
            propertylist.UpdateScreen();
            propertylist.UpdatePlayerMoney();
            int wincheck = 0;
            foreach (bool player in outgame)
            {
                if (player) wincheck++;
            }
            if (wincheck == 4)
            {
                EndGame();
                return;
            }
            if (playermoney[currentplayer] <= 0) LackofMoney();
        }

        public void EndGame()
        {
            string winner = "Player " + currentplayer.ToString() + " wins!";
            MessageBox.Show(winner);
            for (int i = 1; i < numberofplayers; i++)
            {
                players[i].Visible = true;
            }
            Dice1.Enabled = false;
            Dice2.Enabled = false;
        }

        public void LackofMoney()
        {
            Dice1.Visible = false;
            Dice2.Visible = false;
            MessageBox.Show("You have run out of money, Gather more or Declare Bankrupt");
            propertylist.btn_check.Visible = true;
        }

        public void CheckSpot(bool special)
        {
            switch (playerpositions[currentplayer])
            {
                // Community Chest
                case 2:
                case 17:
                case 33:
                    ComunityChest();
                    break;
                // Chance
                case 7:
                case 22:
                case 36:
                    Chance();
                    break;
                // Income Tax
                case 4:
                    playermoney[currentplayer] -= 200;
                    break;
                // Go to Jail
                case 30:
                    playerpositions[currentplayer] = 40;
                    MoveToken(1, true);
                    Jail();
                    NextTurn();
                    break;
                // Luxury Tax
                case 38:
                    playermoney[currentplayer] -= 100;
                    break;
                // Nothing Spaces
                case 0:
                case 10:
                case 20:
                    break;
                // Jail logic
                case 40:
                    Jail();
                    break;
                // Default: Property logic
                default:
                    Form4 property = new(this, special, "0");
                    property.ShowDialog();
                    break;
            }
        }

        public void ComunityChest()
        {
            int drawncard = random.Next(16);
            Form3 community = new(false, drawncard, this);
            community.ShowDialog();
            if (community.move)
            {
                MoveToken(1, true);
                CheckSpot(true);
            }
        }

        public void Chance()
        {
            int drawncard = random.Next(15);
            Form3 chance = new(true, drawncard, this);
            chance.ShowDialog();
            if (chance.move)
            {
                MoveToken(1, true);
                CheckSpot(true);
            }
        }

        public void Jail()
        {
            if (jail[currentplayer] == 0) jail[currentplayer] = 4;
            jail[currentplayer]--;
            if (jail[currentplayer] == 0)
            {
                MessageBox.Show("You are out of attempts and a forced to pay the fine");
                JailPay(null, null);
            }
        }

        private void PropertyList(object sender, EventArgs e)
        {
            if (propertylist == null || propertylist.IsDisposed)
            {
                propertylist = new(this);
                propertylist.Show();
            }
        }

        private void JailPay(object sender, EventArgs e)
        {
            playermoney[currentplayer] -= 50;
            jail[currentplayer] = 0;
            playerpositions[currentplayer] = 10;
            MoveToken(1, true);
            txt_jail.Visible = false;
            btn_payjail.Visible = false;
            btn_payjail.Visible = false;
            btn_cardjail.Visible = false;
        }

        private void JailCard(object sender, EventArgs e)
        {
            foreach (var property in properties[currentplayer])
            {
                string[] bits = property.Split(',');
                if (bits[0] == "10")
                {
                    properties[currentplayer].Remove(property);
                    break;
                }
            }
            playerpositions[currentplayer] = 10;
            jail[currentplayer] = 0;
            MoveToken(1, true);
            txt_jail.Visible = false;
            btn_payjail.Visible = false;
            btn_cardjail.Visible = false;
        }

        public void FullSetCheck()
        {
            for (int owner = 0; owner < properties.Count; owner++)
            {
                for (int i = 0; i < properties[owner].Count; i++)
                {
                    string[] bits = properties[owner][i].Split(',');
                    int set = int.Parse(bits[0]);
                    if (set >= setsize.Length) continue;
                    int count = 0;
                    foreach (var owned in properties[owner])
                    {
                        string[] ownedBits = owned.Split(',');
                        if (ownedBits[0] == set.ToString())
                        {
                            count++;
                        }
                    }
                    if (count == setsize[set] && bits[5] == "0") { bits[5] = "1"; }
                    else if (count != setsize[set]) { bits[5] = "0"; }
                    if (set == 8) { bits[5] = count.ToString(); }
                    properties[owner][i] = $"{bits[0]},{bits[1]},{bits[2]},{bits[3]},{bits[4]},{bits[5]}";
                }
            }
            propertylist.UpdateList();
        }

        private void TestChance(object sender, EventArgs e)
        {
            playerpositions[currentplayer] = 7;
            MoveToken(1, true);
            CheckSpot(false);
            NextTurn();
        }

        private void Test(object sender, EventArgs e)
        {
            properties[currentplayer].Add("10,40-1,Get Out of Jail,50,0,0");
            playerpositions[currentplayer] = 40;
            MoveToken(1, true);
            CheckSpot(false);
            NextTurn();
        }

        private void TestSets(object sender, EventArgs e)
        {
            playerpositions[currentplayer] = 1;
            MoveToken(1, true);
            CheckSpot(false);
            playerpositions[currentplayer] = 3;
            MoveToken(1, true);
            CheckSpot(false);
            NextTurn();
        }

        private void TestTrades(object sender, EventArgs e)
        {
            properties[1].Add("1,6,Oriental Avenue,100,6,0");
            properties[0].Remove("1,6,Oriental Avenue,100,6,0");
            properties[2].Add("1,8,Vermont Avenue,100,6,0");
            properties[0].Remove("1,8,Vermont Avenue,100,6,0");
        }
    }
}
