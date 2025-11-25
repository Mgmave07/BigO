using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bubble_Sort
{
    public partial class FrmBurbuja : Form
    {
        private List<int> numeros = new List<int>();
        public FrmBurbuja()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(tbAgregar.Text, out int num))
            {
                numeros.Add(num);
                ShowNumbers();
                tbAgregar.Clear();
                tbAgregar.Focus();
            }
            else
            {
                MessageBox.Show("Ingresa un número válido.");
            }
        }
        private void ShowNumbers()
        {
            lbNumeros.Items.Clear();
            foreach (var num in numeros)
            {
                lbNumeros.Items.Add(num);
            }
        }

        private void BubbleSort(List<int> list)
        {
            int n = list.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (list[j] > list[j + 1])
                    {
                        int temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (numeros.Count <= 1)
            {
                MessageBox.Show("Agrega al menos 2 números.");
                return;
            }

            BubbleSort(numeros);
            ShowNumbers();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            numeros.Clear();
            lbNumeros.Items.Clear();
        }
    }
}
