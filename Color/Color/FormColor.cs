using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Color
{
    public partial class FormColor : Form
    {
        public FormColor()
        {
            InitializeComponent();
            comboBoxColors.Items.AddRange(new object[] { "Красный", "Зеленый", "Синий", "Желтый", "Оранжевый", "Фиолетовый" });
            comboBoxColors.SelectedIndex = 0;
        }
        private void FormColor_Load(object sender, EventArgs e)
        {

        }

        private void comboBoxColors_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            var key = comboBoxColors.SelectedItem.ToString();

            var colorNames = new[] { "Красный", "Зеленый", "Синий", "Желтый", "Оранжевый", "Фиолетовый" };
            var colorValues = new[] { System.Drawing.Color.Red, System.Drawing.Color.Green, System.Drawing.Color.Blue, System.Drawing.Color.Yellow, System.Drawing.Color.Orange, System.Drawing.Color.Purple };

            var index = comboBoxColors.SelectedIndex;
            labelText.ForeColor = colorValues[index];
        }
    }
}
