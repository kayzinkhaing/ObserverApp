using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObserverApp
{
    public partial class Form2 : Form , IObserver
    {
        public Form2()
        {
            InitializeComponent();
            FileWatcher fileWatcher = new FileWatcher();
            fileWatcher.Add(this);
        }
        public void Update(string message)
        {
            Invoke(new Action(() =>
            {
                StatusLbl.Text = message;
            }));

        }
    }
}
