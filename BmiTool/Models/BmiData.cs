using System;
using System.Collections.Generic;
using System.Text;

namespace BmiTool.Models
{
    public class BmiData
    {
        public string Gender { get; set; } = "none";
        public int Weight { get; set; }
        public int Height { get; set; }
        public double Bmi { get; set; }
        public string BmiCategory { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
    }
}