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
    public partial class FrmFusion : Form
    {
        private List<int> numeros = new List<int>();
        public FrmFusion()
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

            numeros = MergeSort(numeros);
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

       
        private List<int> MergeSort(List<int> list)
        {
            if (list.Count <= 1)
                return list;

            int mid = list.Count / 2;

            List<int> left = list.GetRange(0, mid);
            List<int> right = list.GetRange(mid, list.Count - mid);

            left = MergeSort(left);
            right = MergeSort(right);

            return Merge(left, right);
        }

        private List<int> Merge(List<int> left, List<int> right)
        {
            List<int> result = new List<int>();

            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (left[i] <= right[j])
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }

            while (i < left.Count)
            {
                result.Add(left[i]);
                i++;
            }

            while (j < right.Count)
            {
                result.Add(right[j]);
                j++;
            }

            return result;
        }
    }
}

