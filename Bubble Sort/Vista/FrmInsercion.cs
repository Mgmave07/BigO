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
    public partial class FrmInsercion : Form
    {
        private List<int> numeros = new List<int>();

        public FrmInsercion()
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
            InsertionSort(numeros);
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
            foreach (int num in numeros)
            {
                lbNumeros.Items.Add(num);
            }
        }

       
        private void InsertionSort(List<int> list)
        {
            int n = list.Count;

            for (int i = 1; i < n; i++)
            {
                int key = list[i];
                int j = i - 1;

                while (j >= 0 && list[j] > key)
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = key;
            }
        }
    }
}
