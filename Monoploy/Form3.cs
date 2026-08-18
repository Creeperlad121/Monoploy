using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Monoploy
{
    public partial class Form3 : Form
    {
        private Form1 mainform;
        public bool move;

        public Form3(bool chance, int cardnumber, Form1 form)
        {
            mainform = form;
            InitializeComponent();
            int currentplayer = mainform.currentplayer;
            Image card = null;
            if (chance)
            {
                switch (cardnumber)
                {
                    case 0:
                        card = Properties.Resources.Advance_To_Boardwalk;
                        int locationvalue = 39;
                        if (mainform.playerpositions[currentplayer] > locationvalue) mainform.playermoney[currentplayer] += 200;
                        mainform.playerpositions[currentplayer] = locationvalue;
                        move = true;
                        break;

                    case 1:
                        card = Properties.Resources.Advance_To_Go;
                        mainform.playerpositions[currentplayer] = 0;
                        mainform.playermoney[currentplayer] += 200;
                        move = true;
                        break;

                    case 2:
                        card = Properties.Resources.Chance_ATIA;
                        locationvalue = 24;
                        if (mainform.playerpositions[currentplayer] > locationvalue) mainform.playermoney[currentplayer] += 200;
                        mainform.playerpositions[currentplayer] = locationvalue;
                        move = true;
                        break;

                    case 3:
                        card = Properties.Resources.Chance_ATSCP;
                        locationvalue = 11;
                        if (mainform.playerpositions[currentplayer] > locationvalue) mainform.playermoney[currentplayer] += 200;
                        mainform.playerpositions[currentplayer] = locationvalue;
                        move = true;
                        break;
                    case 4:
                        card = Properties.Resources.Chance_ATTNR;
                        if (mainform.playerpositions[currentplayer] < 5 || mainform.playerpositions[currentplayer] > 35)
                        {
                            mainform.playermoney[currentplayer] += 200;
                            mainform.playerpositions[currentplayer] = 5;
                        }
                        else if (mainform.playerpositions[currentplayer] > 5 && mainform.playerpositions[currentplayer] < 15) mainform.playerpositions[currentplayer] = 15;
                        else if (mainform.playerpositions[currentplayer] > 15 && mainform.playerpositions[currentplayer] < 25) mainform.playerpositions[currentplayer] = 25;
                        else if (mainform.playerpositions[currentplayer] > 25 && mainform.playerpositions[currentplayer] < 35) mainform.playerpositions[currentplayer] = 35;
                        move = true;
                        break;
                    case 5:
                        card = Properties.Resources.Chance_ATTNU;
                        if (mainform.playerpositions[currentplayer] < 12 || mainform.playerpositions[currentplayer] > 28)
                        {
                            mainform.playermoney[currentplayer] += 200;
                            mainform.playerpositions[currentplayer] = 12;
                        }
                        else if (mainform.playerpositions[currentplayer] > 12 && mainform.playerpositions[currentplayer] < 28) mainform.playerpositions[currentplayer] = 28;
                        move = true;
                        break;
                    case 6:
                        card = Properties.Resources.Chance_BPYD;
                        mainform.playermoney[currentplayer] += 50;
                        break;
                    case 7:
                        card = Properties.Resources.Chance_GB3S;
                        mainform.playerpositions[currentplayer] -= 3;
                        move = true;
                        break;

                    case 8:
                        card = Properties.Resources.Chance_GOOJF;
                        mainform.properties[currentplayer].Add("10,40-1,Get Out of Jail,50,0,0");
                        break;

                    case 9:
                        card = Properties.Resources.Chance_GTJ;
                        locationvalue = 40;
                        mainform.playerpositions[currentplayer] = locationvalue;
                        move = true;
                        break;

                    case 10:
                        card = Properties.Resources.Chance_MGR;
                        foreach (var property in mainform.properties[currentplayer])
                        {
                            string[] bits = property.Split(',');
                            if (bits[0] != "8" && bits[0] != "9")
                            {
                                switch (bits[5])
                                {
                                    case "2":
                                        mainform.playermoney[currentplayer] -= 25;
                                        break;
                                    case "3":
                                        mainform.playermoney[currentplayer] -= 25 * 2;
                                        break;
                                    case "4":
                                        mainform.playermoney[currentplayer] -= 25 * 3;
                                        break;
                                    case "5":
                                        mainform.playermoney[currentplayer] -= 25 * 4;
                                        break;
                                    case "6":
                                        mainform.playermoney[currentplayer] -= 100;
                                        break;
                                }
                            }
                        }
                        break;
                    case 11:
                        card = Properties.Resources.Chance_PPT;
                        mainform.playermoney[currentplayer] -= 15;
                        break;
                    case 12:
                        card = Properties.Resources.Chance_TAROTR;
                        locationvalue = 5;
                        if (mainform.playerpositions[currentplayer] > locationvalue) mainform.playermoney[currentplayer] += 200;
                        mainform.playerpositions[currentplayer] = locationvalue;
                        move = true;
                        break;
                    case 13:
                        card = Properties.Resources.Chance_YBALM;
                        mainform.playermoney[currentplayer] += 150;
                        break;
                    case 14:
                        card = Properties.Resources.Chance_YHBAECOTB;
                        for (int i = 1; i < mainform.numberofplayers; i++)
                        {
                            if (mainform.outgame[i]) continue;
                            mainform.playermoney[currentplayer] -= 50;
                            mainform.playermoney[i] += 50;
                        }
                        break;
                }
            }
            else
            {
                switch (cardnumber)
                {
                    case 0:
                        card = Properties.Resources.CC_Advance_to_Go;
                        mainform.playerpositions[currentplayer] = 0;
                        mainform.playermoney[currentplayer] += 200;
                        move = true;
                        break;
                    case 1:
                        card = Properties.Resources.Community_Chest_BEIYF;
                        mainform.playermoney[currentplayer] += 200;
                        break;
                    case 2:
                        card = Properties.Resources.Community_Chest_DF;
                        mainform.playermoney[currentplayer] -= 50;
                        break;
                    case 3:
                        card = Properties.Resources.Community_Chest_FSOS;
                        mainform.playermoney[currentplayer] += 45;
                        break;
                    case 4:
                        card = Properties.Resources.Chance_YHBAECOTB;
                        for (int i = 1; i < mainform.numberofplayers; i++)
                        {
                            if (mainform.outgame[i]) continue;
                            mainform.playermoney[currentplayer] += 50;
                            mainform.playermoney[i] -= 50;
                        }
                        break;
                    case 5:
                        card = Properties.Resources.Community_Chest_GOOJF;
                        mainform.properties[currentplayer].Add("11,40-2,Get Out of Jail,50,0,0");
                        break;
                    case 6:
                        card = Properties.Resources.Community_Chest_GTJ;
                        mainform.playerpositions[currentplayer] = 40;
                        move = true;
                        break;
                    case 7:
                        card = Properties.Resources.Community_Chest_ITR;
                        mainform.playermoney[currentplayer] += 20;
                        break;
                    case 8:
                        card = Properties.Resources.Community_Chest_LIM;
                        mainform.playermoney[currentplayer] += 100;
                        break;
                    case 9:
                        card = Properties.Resources.Community_Chest_PH;
                        mainform.playermoney[currentplayer] -= 100;
                        break;
                    case 10:
                        card = Properties.Resources.Community_Chest_PST;
                        mainform.playermoney[currentplayer] -= 150;
                        break;
                    case 11:
                        card = Properties.Resources.Community_Chest_RFS;
                        mainform.playermoney[currentplayer] += 25;
                        break;
                    case 12:
                        card = Properties.Resources.Community_Chest_XFM;
                        mainform.playermoney[currentplayer] += 100;
                        break;
                    case 13:
                        card = Properties.Resources.Community_Chest_YAAFSR;
                        foreach (var property in mainform.properties[currentplayer])
                        {
                            string[] bits = property.Split(',');
                            if (bits[0] != "8" && bits[0] != "9")
                            {
                                switch (bits[5])
                                {
                                    case "2":
                                        mainform.playermoney[currentplayer] -= 40;
                                        break;
                                    case "3":
                                        mainform.playermoney[currentplayer] -= 40 * 2;
                                        break;
                                    case "4":
                                        mainform.playermoney[currentplayer] -= 40 * 3;
                                        break;
                                    case "5":
                                        mainform.playermoney[currentplayer] -= 40 * 4;
                                        break;
                                    case "6":
                                        mainform.playermoney[currentplayer] -= 115;
                                        break;
                                }
                            }
                        }
                        break;
                    case 14:
                        card = Properties.Resources.Community_Chest_YHWSPIABC;
                        mainform.playermoney[currentplayer] += 10;
                        break;
                    case 15:
                        card = Properties.Resources.Community_Chest_YI;
                        mainform.playermoney[currentplayer] += 100;
                        break;
                }
            }

            if (card != null)
            {
                this.BackgroundImage = card;
            }
            else
            {
                MessageBox.Show("Card image not found.\nCard: " + cardnumber);
            }
        }

        private void CloseCard(object sender, EventArgs e)
        {
            //if (move) { mainform.MoveToken(1, true); mainform.CheckSpot(); }
            this.Close();
        }
    }
}

