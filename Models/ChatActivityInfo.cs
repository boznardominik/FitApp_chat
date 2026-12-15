using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitApp_Test_1.Models;

public class ChatActivityInfo
{
    public string Type { get; set; }
    public string Date { get; set; }
    public double Distance { get; set; }
    public double Pace { get; set; }
    public double Elevation { get; set; }
    public double EstimatedKcal { get; set; }

}
