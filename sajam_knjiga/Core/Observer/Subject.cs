
using System.Collections.Generic;

namespace Core.Observer
{
    //Cuva spisak posmatraca i obavestava ih kad se podaci promene
    public class Subject
    {
        //Spisak prijavljenih posmatraca
        private List<IObserver> _observers = new List<IObserver>();

        //Dodavanje posmatraca
        public void Subscribe(IObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        // Uklanjanje posmatraca
        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
        }

        // Obavestavanje svih posmatraca
        public void NotifyObservers()
        {
            foreach (IObserver observer in _observers)
            {
                observer.Update();
            }
        }
    }
}
