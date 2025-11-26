using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bubble_Sort.Vista;

namespace Bubble_Sort
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void burbujaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmBurbuja().ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void seleccionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmSelection().ShowDialog();
        }

        private void insercionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmInsercion().ShowDialog();
        }

        private void mergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmFusion().ShowDialog();
        }

        private void quickToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmQuick().ShowDialog();
        }
    }
}
