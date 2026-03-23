using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class Magnet
    {
        private float radius;
        private List<IMagneticObserver> observers = new List<IMagneticObserver>();

        public Magnet(float radius)
        {
            this.radius = radius;
        }

        public float GetRadius()
        {
            return radius;
        }

        public void AddObserver(IMagneticObserver observer)
        {
            observers.Add(observer);
        }

        public void RemoveObserver(IMagneticObserver observer)
        {
            observers.Remove(observer);
        }

        public void ActivateMagnet(List<GameObject> objects)
        {
            foreach (var obj in objects)
            {
                Notify(obj);
            }
        }

        public void Notify(GameObject obj)
        {
            foreach (var observer in observers)
            {
                observer.OnMagnetActivated(obj, radius);
            }
        }
    }
}
