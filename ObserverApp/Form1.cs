namespace ObserverApp
{
    public partial class Form1 : Form , IObserver
    {
        public Form1()
        {
            InitializeComponent();
            FileWatcher fileWatcher= new FileWatcher();
            fileWatcher.Add(this);
            Form2 form2 = new Form2();
            form2.Show();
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
