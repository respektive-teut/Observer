using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Observer
{
    public partial class Form1 : Form
    {
        private Magnet magnet;
        private List<GameObject> objects;

        public Form1()
        {
            InitializeComponent();

            magnet = new Magnet(50);

            magnet.AddObserver(new IronObjectObserver(Log));
            magnet.AddObserver(new NonIronObjectObserver(Log));
            magnet.AddObserver(new DistanceObserver(Log));

            objects = new List<GameObject>()
            {
                new GameObject("Цвях", true, 30),
                new GameObject("Камінь", false, 20),
                new GameObject("Гвинт", true, 70),
                new GameObject("Дерево", false, 10)
            };

            UpdateTable();
        }

        private void buttonActivate_Click(object sender, EventArgs e)
        {
            listBoxLog.Items.Clear();

            foreach (var obj in objects)
                obj.Status = "Обробка...";

            magnet.ActivateMagnet(objects);

            UpdateTable();
        }
        private void UpdateTable()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = objects;
        }

        private void Log(string message)
        {
            listBoxLog.Items.Add(message);
        }

        private void listBoxLog_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
