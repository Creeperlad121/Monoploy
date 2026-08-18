using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monoploy
{
    public partial class Form6 : Form
    {
        public Form1 mainform;
        public Form5 listform;
        ImageClass imageClass = new();
        public List<Label> rentTextBoxes;
        public List<Label> getrentTextBoxes;
        public int sendingplayer;
        public int getingplayer;
        public bool seningaccepted = false;
        public bool gettingaccepted = false;

        public Form6(Form1 main, Form5 list)
        {
            mainform = main;
            listform = list;
            InitializeComponent();
            rentTextBoxes = new() { txt_rent1, txt_rent2, txt_rent3, txt_rent4, txt_rent5, txt_rent6, txt_rent7 };
            getrentTextBoxes = new() { txt_grent1, txt_grent2, txt_grent3, txt_grent4, txt_grent5, txt_grent6, txt_grent7 };
            sendingplayer = mainform.currentplayer;
        }

        private void IntValidation(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void Unaccept()
        {
            seningaccepted = false;
            gettingaccepted = false;
            pic_sendaccept.Visible = false;
            pic_getaccept.Visible = false;
            btn_bothaccept.Visible = false;
        }

        private void LoadForm(object sender, EventArgs e)
        {
            txt_sendplayer.Text = $"Player {sendingplayer} Trade offer";
            txt_sendowned.Text = mainform.playermoney[sendingplayer].ToString("C");
            if (sendingplayer != 1 && !mainform.outgame[1]) { cmb_getplayer.Items.Add("Player 1"); }
            if (sendingplayer != 2 && !mainform.outgame[2]) { cmb_getplayer.Items.Add("Player 2"); }
            if (mainform.numberofplayers > 3 && sendingplayer != 3 && !mainform.outgame[3]) { cmb_getplayer.Items.Add("Player 3"); }
            if (mainform.numberofplayers > 4 && sendingplayer != 4 && !mainform.outgame[4]) { cmb_getplayer.Items.Add("Player 4"); }
            list_sendproperties.Items.Clear();
            pic_sendcard.Image = null;
            pic_getcard.Image = null;
            for (int i = 0; i < rentTextBoxes.Count; i++) rentTextBoxes[i].Visible = false;
            pnl_price.Visible = false;
            for (int i = 0; i < getrentTextBoxes.Count; i++) getrentTextBoxes[i].Visible = false;
            pnl_gprice.Visible = false;
            mainform.properties[sendingplayer].Sort();
            txt_sendowned.Text = mainform.playermoney[sendingplayer].ToString("C");
            foreach (var property in mainform.properties[sendingplayer])
            {
                string[] bits = property.Split(',');
                if (bits[0] != "8" && bits[0] != "9" && int.Parse(bits[5]) > 1) continue;
                string output = bits[2];
                list_sendproperties.Items.Add(output);
            }
        }

        private void SendPic(object sender, EventArgs e)
        {
            ListBox listbox = sender as ListBox;
            foreach (var property in mainform.properties[sendingplayer])
            {
                string[] bits = property.Split(',');
                if (bits[2] == listbox.Text)
                {
                    pic_sendcard.Image = imageClass.GetPropertyImage(bits[1]);
                    if (bits[1] != "40" && bits[0] != "8" && bits[0] != "9")
                    {
                        pnl_price.Visible = true;
                        for (int i = 0; i < rentTextBoxes.Count; i++)
                        {
                            rentTextBoxes[i].Text = (int.Parse(bits[4]) * mainform.rentmulti[i]).ToString("$#");
                            rentTextBoxes[i].Visible = true;
                        }
                    }
                    else
                    {
                        pnl_price.Visible = false;
                        for (int i = 0; i < rentTextBoxes.Count; i++) rentTextBoxes[i].Visible = false;
                    }
                }
                txt_sendvalue.Text = "$" + bits[3];
            }
        }

        private void SendOffer(object sender, EventArgs e)
        {
            if (list_sendproperties.SelectedIndex == -1) return;
            list_sendoffer.Items.Add(list_sendproperties.SelectedItem);
            list_sendproperties.Items.Remove(list_sendproperties.SelectedItem);
            Unaccept();
        }

        private void SendUnoffer(object sender, EventArgs e)
        {
            if (list_sendoffer.SelectedIndex == -1) return;
            string[] bits = list_sendoffer.SelectedItem.ToString().Split(": $");
            if (bits[0] == "Money")
            {
                mainform.playermoney[sendingplayer] += int.Parse(bits[1]);
                txt_sendowned.Text = mainform.playermoney[sendingplayer].ToString("C");
                list_sendoffer.Items.Remove(list_sendoffer.SelectedItem);
            }
            else
            {
                list_sendproperties.Items.Add(list_sendoffer.SelectedItem);
                list_sendoffer.Items.Remove(list_sendoffer.SelectedItem);
            }
            Unaccept();
        }

        private void SendMoney(object sender, EventArgs e)
        {
            if (txt_sendmoney.Text == "")
            {
                MessageBox.Show("Please enter an amount of money to send.");
                txt_sendmoney.Text = "";
                return;
            }
            else
            {
                if (int.TryParse(txt_sendmoney.Text, out int amount) && amount > 0 && amount <= mainform.playermoney[sendingplayer])
                {
                    list_sendoffer.Items.Add($"Money: ${amount}");
                    mainform.playermoney[sendingplayer] -= amount;
                    txt_sendowned.Text = mainform.playermoney[sendingplayer].ToString("C");
                    txt_sendmoney.Text = "";
                    Unaccept();
                }
                else
                {
                    MessageBox.Show("Please enter a valid amount of money.");
                }
            }
        }

        private void SendAccept(object sender, EventArgs e)
        {
            pic_sendaccept.Visible = true;
            seningaccepted = true;
            if (gettingaccepted) btn_bothaccept.Visible = true;
        }

        private void GetPlayer(object sender, EventArgs e)
        {
            switch (cmb_getplayer.Text)
            {
                case "Player 1":
                    getingplayer = 1;
                    break;
                case "Player 2":
                    getingplayer = 2;
                    break;
                case "Player 3":
                    getingplayer = 3;
                    break;
                case "Player 4":
                    getingplayer = 4;
                    break;
                default:
                    getingplayer = 0;
                    break;
            }
            txt_getowned.Text = mainform.playermoney[getingplayer].ToString("C");
            list_getproperties.Items.Clear();
            pic_getcard.Image = null;
            for (int i = 0; i < getrentTextBoxes.Count; i++) getrentTextBoxes[i].Visible = false;
            pnl_gprice.Visible = false;
            mainform.properties[getingplayer].Sort();
            txt_getowned.Text = mainform.playermoney[getingplayer].ToString("C");
            foreach (var property in mainform.properties[getingplayer])
            {
                string[] bits = property.Split(',');
                if (bits[0] != "8" && bits[0] != "9" && int.Parse(bits[5]) > 1) continue;
                string output = bits[2];
                list_getproperties.Items.Add(output);
            }
            btn_getaccept.Visible = true;
            btn_getaddmoney.Visible = true;
            txt_getmoney.Visible = true;
            txt_getowned.Visible = true;
            label10.Visible = true;
            label3.Visible = true;
            label5.Visible = true;
            txt_getvalue.Visible = true;
        }

        private void GetPic(object sender, EventArgs e)
        {
            ListBox listbox = sender as ListBox;
            foreach (var property in mainform.properties[getingplayer])
            {
                string[] bits = property.Split(',');
                if (bits[2] == listbox.Text)
                {
                    pic_getcard.Image = imageClass.GetPropertyImage(bits[1]);
                    if (bits[0] != "10" && bits[0] != "8" && bits[0] != "9")
                    {
                        pnl_gprice.Visible = true;
                        for (int i = 0; i < getrentTextBoxes.Count; i++)
                        {
                            getrentTextBoxes[i].Text = (int.Parse(bits[4]) * mainform.rentmulti[i]).ToString("$#");
                            getrentTextBoxes[i].Visible = true;
                        }
                    }
                    else
                    {
                        pnl_price.Visible = false;
                        for (int i = 0; i < getrentTextBoxes.Count; i++) getrentTextBoxes[i].Visible = false;
                    }
                }
                txt_getvalue.Text = "$" + bits[3];
            }
        }

        private void GetOffer(object sender, EventArgs e)
        {
            if (list_getproperties.SelectedIndex == -1) return;
            list_getoffer.Items.Add(list_getproperties.SelectedItem);
            list_getproperties.Items.Remove(list_getproperties.SelectedItem);
            Unaccept();
        }

        private void GetUnoffer(object sender, EventArgs e)
        {
            if (list_getoffer.SelectedIndex == -1) return;
            string[] bits = list_getoffer.SelectedItem.ToString().Split(": $");
            if (bits[0] == "Money")
            {
                mainform.playermoney[getingplayer] += int.Parse(bits[1]);
                txt_getowned.Text = mainform.playermoney[getingplayer].ToString("C");
                list_getoffer.Items.Remove(list_getoffer.SelectedItem);
            }
            else
            {
                list_getproperties.Items.Add(list_getoffer.SelectedItem);
                list_getoffer.Items.Remove(list_getoffer.SelectedItem);
            }
            Unaccept();
        }

        private void GetMoney(object sender, EventArgs e)
        {
            if (txt_getmoney.Text == "")
            {
                MessageBox.Show("Please enter an amount of money to get.");
                txt_getmoney.Text = "";
                return;
            }
            else
            {
                if (int.TryParse(txt_getmoney.Text, out int amount) && amount > 0 && amount <= mainform.playermoney[getingplayer])
                {
                    list_getoffer.Items.Add($"Money: ${amount}");
                    mainform.playermoney[getingplayer] -= amount;
                    txt_getowned.Text = mainform.playermoney[getingplayer].ToString("C");
                    txt_getmoney.Text = "";
                    Unaccept();
                }
                else
                {
                    MessageBox.Show("Please enter a valid amount of money.");
                }
            }
        }

        private void GetAccept(object sender, EventArgs e)
        {
            pic_getaccept.Visible = true;
            gettingaccepted = true;
            if (seningaccepted) btn_bothaccept.Visible = true;
        }

        private void BothAccept(object sender, EventArgs e)
        {
            foreach (string item in list_sendoffer.Items)
            {
                string[] bits = item.Split(": $");
                if (bits[0] == "Money")
                {
                    mainform.playermoney[getingplayer] += int.Parse(bits[1]);
                }
                else
                {
                    foreach (var property in mainform.properties[sendingplayer])
                    {
                        if (property.Split(',')[2] == bits[0])
                        {
                            mainform.properties[getingplayer].Add(property);
                            mainform.properties[sendingplayer].Remove(property);
                            break;
                        }
                    }
                }
            }
            foreach (string item in list_getoffer.Items)
            {
                string[] bits = item.Split(": $");
                if (bits[0] == "Money")
                {
                    mainform.playermoney[sendingplayer] += int.Parse(bits[1]);
                }
                else
                {
                    foreach (var property in mainform.properties[getingplayer])
                    {
                        if (property.Split(',')[2] == bits[0])
                        {
                            mainform.properties[sendingplayer].Add(property);
                            mainform.properties[getingplayer].Remove(property);
                            break;
                        }
                    }
                }
            }
            listform.UpdatePlayerMoney();
            listform.UpdateList();
            mainform.FullSetCheck();
            this.Close();
        }

        private void Canel(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}