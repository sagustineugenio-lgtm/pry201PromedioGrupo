using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pry201PromedioGrupo
{
    public partial class frmPromGrup : Form
    {
        int[] arraygrupoA = new int[5];
        int indiceA = 0;

        int[] arraygrupoB = new int[5];
        int indiceB = 0;

        int[] arrayPromedios = new int[5];
        int indiceProm = 0;

        public frmPromGrup()
        {
            InitializeComponent();
        }

        private void frmPromGrup_Load(object sender, EventArgs e)
        {

        }

        

        private void btnAgregarA_Click(object sender, EventArgs e)
        {
           
            arraygrupoA[indiceA] = Convert.ToInt32(txtGrupoA.Text);
            if (arrayPromedios[indiceA] < arraygrupoA[indiceA])
            {
                arrayPromedios[indiceA] = arraygrupoA[indiceA];
            }
            indiceA++;

            txtGrupoA.Clear();
            txtGrupoA.Focus();

            if (indiceA == arraygrupoA.Length)
            {
                MessageBox.Show("Limite Alcanzado Para Grupo A", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnAgregarB_Click(object sender, EventArgs e)
        {
            arraygrupoB[indiceB] = Convert.ToInt32(txtGrupoB.Text);
            if (arrayPromedios[indiceB] < arraygrupoB[indiceB])
            {
                arrayPromedios[indiceB] = arraygrupoB[indiceB];
            }
            indiceB++;

            txtGrupoB.Clear();
            txtGrupoB.Focus();

            if (indiceA == arraygrupoA.Length)
            {
                MessageBox.Show("Limite Alcanzado Para Grupo B", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnRevisar_Click(object sender, EventArgs e)
        {
            for (int indicevector = 0; indicevector < arrayPromedios.Length; indicevector++)
            {
                lstPromMax.Items.Add(arrayPromedios[indicevector]);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {

        }
    }
}
