using System;
using System.Collections.Generic;
using System.Text;

namespace TZ7.Models
{
    public class GState
    {
        public int Score { get; set; }
        public int ClickPower { get; set; } = 1;
        public int ClickUpCost { get; set; } = 10;
        public int AutoClickerCount { get; set; }
        public bool SwitchAutoClicker { get; set; } = true;
    }
}
