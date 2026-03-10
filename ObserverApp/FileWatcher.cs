using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverApp
{
    internal class FileWatcher
    {
        List<IObserver> _observers = new List<IObserver>();
        public FileWatcher()
        {
            System.Timers.Timer timer = new System.Timers.Timer();
            timer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimerElapsed);
            timer.Interval = 300;
            timer.Enabled=true;
        }
        private void OnTimerElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //string desktopPath =Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //string fileName = "test.txt";
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "topsecret.txt");
            bool fileExists = File.Exists(filePath);
            NotifyObservers(fileExists);
        }
        public void Add(IObserver observer)
        {
            _observers.Add(observer);
        }
        public void Remove(IObserver observer)
        {
            _observers.Remove(observer);
        }
        public void NotifyObservers(bool fileExists)
        {
            foreach (var observer in _observers)
            {
                observer.Update("File statues: "+fileExists);
            }
        }
    }
}
