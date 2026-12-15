using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitApp_Test_1.Enums;

namespace FitApp_Test_1.Models
{
    public class Profile
    {
        public int Id { get; set; }

        public string Name { get; set; } = "MY PROFILE";

        public Gender Gender { get; set; }

        public double Weight { get; set; }

        public double Height { get; set; }

        public int Birth { get; set; }


        public Profile() { }

        public Profile(Gender gender, double weight, double height, int birth)
        {
            this.Gender = gender;
            this.Weight = weight;
            this.Height = height;
            this.Birth = birth;
        }
      
        

    }
}
