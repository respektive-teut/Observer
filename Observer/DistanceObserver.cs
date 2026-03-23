using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class DistanceObserver : IMagneticObserver
    {
        private Action<string> logger;

        public DistanceObserver(Action<string> logger)
        {
            this.logger = logger;
        }

        public void OnMagnetActivated(GameObject obj, float radius)
        {
            if (obj.Distance > radius)
            {
                obj.Status = "Поза радіусом";
                logger($"{obj.Name} далеко");
            }
        }
    }
}
