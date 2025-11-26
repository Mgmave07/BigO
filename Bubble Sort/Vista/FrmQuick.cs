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
    public partial class FrmQuick : Form
    {
        List<int> numeros = new List<int>();
        public FrmQuick()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(tbAgregar.Text, out int numero))
            {
                numeros.Add(numero);
                ShowNumbers();
                tbAgregar.Clear();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (numeros.Count == 0)
            {
                MessageBox.Show("No hay números para ordenar.");
                return;
            }

            QuickSort(numeros, 0, numeros.Count - 1);
            ShowNumbers();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            numeros.Clear();
            lbNumeros.Items.Clear();
        }
        void QuickSort(List<int> list, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Particion(list, low, high);

                QuickSort(list, low, pivotIndex - 1);
                QuickSort(list, pivotIndex + 1, high);
            }
        }

        int Particion(List<int> list, int low, int high)
        {
            int pivot = list[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (list[j] < pivot)
                {
                    i++;
                    int temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }

            int temp2 = list[i + 1];
            list[i + 1] = list[high];
            list[high] = temp2;

            return i + 1;
        }

        
        void ShowNumbers()
        {
            lbNumeros.Items.Clear();
            foreach (int n in numeros)
            {
                lbNumeros.Items.Add(n);
            }
        }
    }
}
