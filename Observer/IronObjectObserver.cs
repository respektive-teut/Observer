using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class IronObjectObserver : IMagneticObserver
    {
        private Action<string> logger;

        public IronObjectObserver(Action<string> logger)
        {
            this.logger = logger;
        }

        public void OnMagnetActivated(GameObject obj, float radius)
        {
            if (obj.IsIron && obj.Distance <= radius)
            {
                obj.Status = "Притягнуто";
                logger($"{obj.Name} притягнуто");
            }
        }
    }
}
