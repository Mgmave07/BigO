using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bubble_Sort.Vista
{
    public partial class FrmSelection : Form
    {
     new List<int> numeros = new List<int>();
        public FrmSelection()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(tbAgregar.Text.Trim(), out int num))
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

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (numeros.Count <= 1)
            {
                MessageBox.Show("Agrega al menos 2 números.");
                return;
            }

            SelectionSort(numeros);
            ShowNumbers();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            numeros.Clear();
            ShowNumbers();
        }
        private void ShowNumbers()
        {
            lbNumeros.Items.Clear();
            foreach (var n in numeros)
            {
                lbNumeros.Items.Add(n);
            }
        }

        
        private void SelectionSort(List<int> list)
        {
            int n = list.Count;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (list[j] < list[minIndex])
                    {
                        minIndex = j;
                    }
                }

                
                int temp = list[minIndex];
                list[minIndex] = list[i];
                list[i] = temp;
            }
        }
    }
}
