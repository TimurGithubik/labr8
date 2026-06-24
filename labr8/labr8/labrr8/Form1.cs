using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Practica_8.FolderModel;

namespace Practica_8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        ModelEF database = new ModelEF();

        List<Pavilion> pavilions = new List<Pavilion>();
        List<Pavilion> pavilionsChange = new List<Pavilion>();
        List<string> pavilionsProp = new List<string>();

        private void loadStartData()
        {
            pavilionBindingSource.DataSource = pavilionsChange;
        }

        private void LoadDataCombo()
        {
            pavilionsProp = typeof(Pavilion).GetProperties().Select(p => p.Name).ToList();
            pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);
            comboBox1.DataSource = pavilionsProp;
            comboBox1.SelectedIndex = 0;
        }

        private void LoadOrder()
        {
            if (checkBox1.Checked == false)
            {
                switch (comboBox1.SelectedItem)
                {
                    case "Num_pav": pavilionsChange = pavilionsChange.OrderBy(p => p.Num_pav).ToList(); break;
                    case "ID_mall": pavilionsChange = pavilionsChange.OrderBy(p => p.ID_mall).ToList(); break;
                    case "Floor": pavilionsChange = pavilionsChange.OrderBy(p => p.Floor).ToList(); break;
                    case "Status": pavilionsChange = pavilionsChange.OrderBy(p => p.Status).ToList(); break;
                    case "Square": pavilionsChange = pavilionsChange.OrderBy(p => p.Square).ToList(); break;
                    case "Cost_meter": pavilionsChange = pavilionsChange.OrderBy(p => p.Cost_meter).ToList(); break;
                    case "Coeff_cost": pavilionsChange = pavilionsChange.OrderBy(p => p.Coeff_cost).ToList(); break;
                }
            }
            else if (checkBox1.Checked == true)
            {
                switch (comboBox1.SelectedItem)
                {
                    case "Num_pav": pavilionsChange = pavilionsChange.OrderByDescending(p => p.Num_pav).ToList(); break;
                    case "ID_mall": pavilionsChange = pavilionsChange.OrderByDescending(p => p.ID_mall).ToList(); break;
                    case "Floor": pavilionsChange = pavilionsChange.OrderByDescending(p => p.Floor).ToList(); break;
                    case "Status": pavilionsChange = pavilionsChange.OrderByDescending(p => p.Status).ToList(); break;
                    case "Square": pavilionsChange = pavilionsChange.OrderByDescending(p => p.Square).ToList(); break;
                    case "Cost_meter": pavilionsChange = pavilionsChange.OrderByDescending(p => p.Cost_meter).ToList(); break;
                    case "Coeff_cost": pavilionsChange = pavilionsChange.OrderByDescending(p => p.Coeff_cost).ToList(); break;
                }
            }
            loadStartData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pavilionsChange = pavilions = database.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            pavilionsChange = pavilions.Where(x => x.Status.Contains(textBox1.Text)).ToList();
            LoadOrder();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }

    }
}
