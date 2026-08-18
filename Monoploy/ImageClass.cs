using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Monoploy
{
    internal class ImageClass
    {
        public Image GetTokenImage(string tokenName)
        {
            return tokenName switch
            {
                "Car" => Properties.Resources.Car,
                "Boot" => Properties.Resources.Boot,
                "Hat" => Properties.Resources.Hat,
                "Ship" => Properties.Resources.Ship,
                "Guitar" => Properties.Resources.Guitar,
                "Man" => Properties.Resources.Man,
                "WheelBurrow" => Properties.Resources.WheelBurrow,
                _ => null
            };
        }

        public Image GetDiceImage(int roll)
        {
            return roll switch
            {
                1 => Properties.Resources.Dice1,
                2 => Properties.Resources.Dice2,
                3 => Properties.Resources.Dice3,
                4 => Properties.Resources.Dice4,
                5 => Properties.Resources.Dice5,
                6 => Properties.Resources.Dice6,
                _ => null
            };
        }

        public Image GetPropertyImage(string location)
        {
            return location switch
            {
                // Group 0 (Brown)
                "1" => Properties.Resources._0_1,
                "3" => Properties.Resources._0_3,

                // Group 1 (Light Blue)
                "6" => Properties.Resources._1_6,
                "8" => Properties.Resources._1_8,
                "9" => Properties.Resources._1_9,

                // Group 2 (Pink)
                "11" => Properties.Resources._2_11,
                "13" => Properties.Resources._2_13,
                "14" => Properties.Resources._2_14,

                // Group 3 (Orange)
                "16" => Properties.Resources._3_16,
                "18" => Properties.Resources._3_18,
                "19" => Properties.Resources._3_19,

                // Group 4 (Red)
                "21" => Properties.Resources._4_21,
                "23" => Properties.Resources._4_23,
                "24" => Properties.Resources._4_24,

                // Group 5 (Yellow)
                "26" => Properties.Resources._5_26,
                "27" => Properties.Resources._5_27,
                "29" => Properties.Resources._5_29,

                // Group 6 (Green)
                "31" => Properties.Resources._6_31,
                "32" => Properties.Resources._6_32,
                "34" => Properties.Resources._6_34,

                // Group 7 (Dark Blue)
                "37" => Properties.Resources._7_37,
                "39" => Properties.Resources._7_39,

                // Group 8 (Railroads)
                "5" => Properties.Resources._8_5,
                "15" => Properties.Resources._8_15,
                "25" => Properties.Resources._8_25,
                "35" => Properties.Resources._8_35,

                // Group 9 (Utilities)
                "12" => Properties.Resources._9_12,
                "28" => Properties.Resources._9_28,

                // Group 10 (special cards, if you’re storing them this way)
                "40-1" => Properties.Resources._10_40_1, // Chance Get Out of Jail
                "40-2" => Properties.Resources._10_40_2, // CC Get Out of Jail

                _ => null
            };
        }


    }
}
