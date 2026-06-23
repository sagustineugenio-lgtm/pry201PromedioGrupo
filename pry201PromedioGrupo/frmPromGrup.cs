using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pry201PromedioGrupo
{
    public partial class frmPromGrup : Form
    {
        string[] arraygrupoA = new string[5];
        int indiceA = 0;

        string[] arraygrupoB = new string[5];
        int indiceB = 0;

        string[] arrayPromedios = new string[5];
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
            arraygrupoA[indiceA] = txtGrupoA.Text;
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
            arraygrupoB[indiceB] = txtGrupoB.Text;
            indiceB++;

            txtGrupoB.Clear();
            txtGrupoB.Focus();

            if (indiceA == arraygrupoA.Length)
            {
                MessageBox.Show("Limite Alcanzado Para Grupo B", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
