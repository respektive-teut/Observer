using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class NonIronObjectObserver : IMagneticObserver
    {
        private Action<string> logger;

        public NonIronObjectObserver(Action<string> logger)
        {
            this.logger = logger;
        }

        public void OnMagnetActivated(GameObject obj, float radius)
        {
            if (!obj.IsIron)
            {
                obj.Status = "Не залізо";
                logger($"{obj.Name} не залізо");
            }
        }
    }
}
