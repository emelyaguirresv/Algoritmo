using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmo
{
    public partial class FrmNum : Form 
    {
        public FrmNum()
        {
            InitializeComponent();
        }
        OleDbConnection conBd = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\emely\OneDrive\Documentos\Practica 3\BdPelicula\Numeros.accdb;");

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            int num;

            if (int.TryParse(txtNumero.Text, out num))
            {
                if (num > 0)
                    txtResultado.Text = "Positivo";
                else if (num < 0)
                    txtResultado.Text = "Negativo";
                else
                    txtResultado.Text = "Cero";
            }
            else
            {
                MessageBox.Show("Ingrese un número válido");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                conBd.Open();

                OleDbCommand cmd = new OleDbCommand(
                "INSERT INTO Numeros (Numero, Resultado) VALUES (?,?)", conBd);

                cmd.Parameters.AddWithValue("?", txtNumero.Text);
                cmd.Parameters.AddWithValue("?", txtResultado.Text);

                cmd.ExecuteNonQuery();
                conBd.Close();

                MessageBox.Show("Datos guardados correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                conBd.Close();
            }

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {

            try
            {
                conBd.Open();

                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Numeros", conBd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dataGridView1.DataSource = dt;

                conBd.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                conBd.Close();
            }

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {




            try
            {
                conBd.Open();

                OleDbCommand cmd = new OleDbCommand(
                "UPDATE Numeros SET Numero=?, Resultado=? WHERE Id=?", conBd);

                cmd.Parameters.AddWithValue("?", txtNumero.Text);
                cmd.Parameters.AddWithValue("?", txtResultado.Text);
                cmd.Parameters.AddWithValue("?", txtId.Text);

                cmd.ExecuteNonQuery();
                conBd.Close();

                MessageBox.Show("Datos actualizados");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                conBd.Close();
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                conBd.Open();

                OleDbCommand cmd = new OleDbCommand(
                "DELETE FROM Numeros WHERE Id=?", conBd);

                cmd.Parameters.AddWithValue("?", txtId.Text);

                cmd.ExecuteNonQuery();
                conBd.Close();

                MessageBox.Show("Registro eliminado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                conBd.Close();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dataGridView1.CurrentRow != null)
            {
                txtId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtNumero.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtResultado.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            }
        }



       
    }
}
