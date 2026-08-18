using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monoploy
{
    public partial class Form5 : Form
    {
        private Form1 mainform;
        ImageClass imageClass = new();
        public int displayplayer = 0;
        public List<Label> rentTextBoxes;
        public List<Button> playertabs;
        public string currentdeed = "0,0,0,0,0,0";
        public string selectedProperty;

        public Form5(Form1 form)
        {
            mainform = form;
            InitializeComponent();
            rentTextBoxes = new() { txt_rent1, txt_rent2, txt_rent3, txt_rent4, txt_rent5, txt_rent6, txt_rent7 };
            playertabs = new() { btn_bank, btn_player1, btn_player2, btn_player3, btn_player4 };
            UpdateList();
            UpdatePlayerMoney();
        }

        private void LoadForm(object sender, EventArgs e)
        {
            playertabs[0].BackColor = Color.LightBlue;
            UpdateList();
            UpdatePlayerMoney();
            UpdateScreen();
            if (mainform.numberofplayers > 2) { btn_player3.Visible = true; txt_p3money.Visible = true; txt_p3value.Visible = true; }
            if (mainform.numberofplayers > 3) { btn_player4.Visible = true; txt_p4money.Visible = true; txt_p4value.Visible = true; }
        }

        private void ChangePlayer(object sender, EventArgs e)
        {
            playertabs[displayplayer].BackColor = Color.White;
            displayplayer = playertabs.IndexOf(sender as Button);
            playertabs[displayplayer].BackColor = Color.LightBlue;
            currentdeed = "0,0,0,0,0,0";
            UpdateList();
            UpdatePlayerMoney();
            UpdateScreen();
        }

        public void UpdateList()
        {
            list_properties.Items.Clear();
            currentdeed = "0,0,0,0,0,0";
            pic_card.Image = null;
            for (int i = 0; i < rentTextBoxes.Count; i++) rentTextBoxes[i].Visible = false;
            pnl_price.Visible = false;
            mainform.properties[displayplayer].Sort();
            foreach (var property in mainform.properties[displayplayer])
            {
                string[] bits = property.Split(',');
                string output = bits[2];
                if (displayplayer != 0)
                {
                    if (bits[0] == "8")
                    {
                        switch (bits[5])
                        {
                            case "1":
                                output += ": 🚂";
                                break;
                            case "2":
                                output += ": 🚂🚂";
                                break;
                            case "3":
                                output += ": 🚂🚂🚂";
                                break;
                            case "4":
                                output += ": 🚂🚂🚂🚂";
                                break;
                        }
                    }
                    else
                    {
                        switch (bits[5])
                        {
                            case "1":
                                output += ": 🟦";
                                break;
                            case "2":
                                output += ": 🏠";
                                break;
                            case "3":
                                output += ": 🏠🏠";
                                break;
                            case "4":
                                output += ": 🏠🏠🏠";
                                break;
                            case "5":
                                output += ": 🏠🏠🏠🏠";
                                break;
                            case "6":
                                output += ": 🏢";
                                break;
                        }
                    }
                }
                list_properties.Items.Add(output);
            }
        }

        public void UpdatePlayerMoney()
        {
            txt_p1value.Text = mainform.playermoney[1].ToString("C");
            txt_p2value.Text = mainform.playermoney[2].ToString("C");
            if (mainform.numberofplayers >= 3) { txt_p3value.Text = mainform.playermoney[3].ToString("C"); }
            if (mainform.numberofplayers >= 4) { txt_p4value.Text = mainform.playermoney[4].ToString("C"); }
        }

        private void PropertySelect(object sender, EventArgs e)
        {
            selectedProperty = list_properties.Text;
            UpdateForm();
        }

        public void UpdateForm()
        {
            string[] parts = selectedProperty.Split(':');
            mainform.properties[displayplayer].Sort();
            foreach (var property in mainform.properties[displayplayer])
            {
                string[] bits = property.Split(',');
                if (bits[2] == parts[0])
                {
                    currentdeed = property;
                    pic_card.Image = imageClass.GetPropertyImage(bits[1]); ;
                    if (bits[0] != "10" && bits[0] != "8" && bits[0] != "9")
                    {
                        pnl_price.Visible = true;
                        for (int i = 0; i < rentTextBoxes.Count; i++)
                        {
                            rentTextBoxes[i].Text = (int.Parse(bits[4]) * mainform.rentmulti[i]).ToString("$#");
                            rentTextBoxes[i].Visible = true;
                            rentTextBoxes[i].Font = new Font(rentTextBoxes[i].Font, FontStyle.Regular);
                        }
                        rentTextBoxes[int.Parse(bits[5])].Font = new Font(rentTextBoxes[int.Parse(bits[5])].Font, FontStyle.Bold);
                    }
                    else
                    {
                        pnl_price.Visible = false;
                        for (int i = 0; i < rentTextBoxes.Count; i++) rentTextBoxes[i].Visible = false;
                    }
                    UpdatePlayerMoney();
                    UpdateScreen();
                }
            }
        }

        public void UpdateScreen()
        {
            string[] bits = currentdeed.Split(',');
            int level = int.Parse(bits[5]);
            if (mainform.currentplayer == displayplayer && currentdeed != "0,0,0,0,0,0")
            {
                btn_sell.Visible = true;
                if (level >= 0) { btn_sell.Text = "Auction Property"; btn_buy.Visible = false; }
                if (level >= 1) { btn_buy.Text = "Buy House"; btn_buy.Visible = true; }
                if (level >= 2) { btn_sell.Text = "Sell House"; }
                if (level >= 5) { btn_buy.Text = "Buy Hotel"; }
                if (level == 6) { btn_sell.Text = "Sell Hotel"; btn_buy.Visible = false; }
            }
            else if (bits[0] != "8" && bits[0] != "9" && bits[0] != "10")
            {
                btn_sell.Text = "Auction Property";
                btn_buy.Visible = false;
            }
            else
            {
                btn_sell.Visible = false;
                btn_buy.Visible = false;
            }
            if (mainform.currentplayer == displayplayer)
            {
                btn_bankrupt.Visible = true;
                btn_trade.Visible = true;
            }
            else
            {
                btn_bankrupt.Visible = false;
                btn_trade.Visible = false;
            }
        }

        private void Upgrade(object sender, EventArgs e)
        {
            int upcost = 0;
            string[] bits = currentdeed.Split(',');
            switch (bits[0])
            {
                case "0":
                case "1":
                    upcost = 50;
                    break;
                case "2":
                case "3":
                    upcost = 100;
                    break;
                case "4":
                case "5":
                    upcost = 150;
                    break;
                case "6":
                case "7":
                    upcost = 200;
                    break;
            }
            mainform.playermoney[displayplayer] -= upcost;
            int deedindex = mainform.properties[displayplayer].IndexOf(currentdeed);
            mainform.properties[displayplayer][deedindex] = $"{bits[0]},{bits[1]},{bits[2]},{bits[3]},{bits[4]},{int.Parse(bits[5]) + 1}";
            UpdateList();
            UpdateForm();
        }

        private void Downgrade(object sender, EventArgs e)
        {
            int downcost = 0;
            string[] bits = currentdeed.Split(',');
            if (bits[5] == "0" || bits[5] == "1")
            {
                AuctionProperty(currentdeed);
                return;
            }
            switch (bits[0])
            {
                case "0":
                case "1":
                    downcost = 25;
                    break;
                case "2":
                case "3":
                    downcost = 50;
                    break;
                case "4":
                case "5":
                    downcost = 75;
                    break;
                case "6":
                case "7":
                    downcost = 100;
                    break;
            }
            mainform.playermoney[displayplayer] += downcost;
            int deedindex = mainform.properties[displayplayer].IndexOf(currentdeed);
            mainform.properties[displayplayer][deedindex] = $"{bits[0]},{bits[1]},{bits[2]},{bits[3]},{bits[4]},{int.Parse(bits[5]) - 1}";

        }

        private void OfferTrade(object sender, EventArgs e)
        {
            Form6 trade = new(mainform, this);
            trade.Show();
        }

        public void AuctionProperty(string property)
        {
            string[] bits = property.Split(',');
            Form4 form4 = new(mainform, false, bits[1]);
            form4.ShowDialog();
            mainform.properties[displayplayer].Remove(currentdeed);
            UpdateList();
        }

        private void Bankrupt(object sender, EventArgs e)
        {
            mainform.outgame[mainform.currentplayer] = true;
            while (mainform.properties[mainform.currentplayer].Count != 0)
            {
                AuctionProperty(mainform.properties[mainform.currentplayer][0]);
                mainform.properties[mainform.currentplayer].RemoveAt(0);
            }
            mainform.playermoney[mainform.currentplayer] = 0;
            playertabs[mainform.currentplayer].Visible = false;
            displayplayer = 0;
            mainform.players[mainform.currentplayer - 1].Visible = false;
            mainform.NextTurn();
        }

        private void CheckMoney(object sender, EventArgs e)
        {
            if (mainform.playermoney[displayplayer] > 0)
            {
                MessageBox.Show("You have gathered enough money to contine");
                btn_check.Visible = false;
                mainform.Dice1.Visible = true;
                mainform.Dice2.Visible = true;
                return;
            }
            else
            {
                MessageBox.Show("You do not have enough money to continue, please bankrupt or trade your properties");
            }
        }

        private void Close(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}