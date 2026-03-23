using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class GameObject
    {
        public string Name { get; set; }
        public bool IsIron { get; set; }
        public float Distance { get; set; }
        public string Status { get; set; } 

        public GameObject(string name, bool isIron, float distance)
        {
            Name = name;
            IsIron = isIron;
            Distance = distance;
            Status = "Очікує";
        }
    }
}
