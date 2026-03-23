using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public interface IMagneticObserver
    {
        void OnMagnetActivated(GameObject obj, float radius);
    }
}
