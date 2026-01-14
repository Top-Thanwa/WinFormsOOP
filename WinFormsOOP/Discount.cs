using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsOOP
{
    internal class Discount
    {
        public double Amount {  get; set; }
        public bool IsMember { get; set; }

        public Discount()
        {
            Amount = 0;
            IsMember = false;
        }
        public Discount(double amount, bool isMember)
        {
            Amount = amount;
            IsMember = isMember;
        }

        public string Level()
        {
            if (Amount >= 5000) return "Platinum";
            if (Amount >= 3000) return "Gold";
            if (Amount >= 1000) return "Silver";
            if (Amount >= 500) return "Bronze";
            return "None";
        }

        public double LevelRate()
        {
            double rate = 0.0;

            if (Amount >= 5000) rate = 0.20;
            else if (Amount >= 3000) rate = 0.15;
            else if (Amount >= 1000) rate = 0.10;
            else if (Amount >= 500) rate = 0.05;

            if (IsMember && Amount >= 500) rate += 0.05;

            return rate;
        }

        public double DiscountAmount()
        {
            return Amount * LevelRate();
        }

        public double NetPrice()
        {
            return Amount - DiscountAmount();
        }

        public string Suggestion()
        {
            if (Amount < 500) return $"แนะนำ: ซื้อเพิ่มอีก {500 - Amount:0.00} บาท รับส่วนลด 5%";
            if (Amount < 1000) return $"แนะนำ: ซื้อเพิ่มอีก {1000 - Amount:0.00} บาท รับส่วนลด 10%";
            if (Amount < 3000) return $"แนะนำ: ซื้อเพิ่มอีก {3000 - Amount:0.00} บาท รับส่วนลด 15%";
            if (Amount < 5000) return $"แนะนำ: ซื้อเพิ่มอีก {5000 - Amount:0.00} บาท รับส่วนลด 20%";

            return "";
        }

    }
}
