using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_4_Bim
{
    public partial class FLocacao : Form
    {
        public FLocacao()
        {
            InitializeComponent();
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Incluir funcionado
            veiculo obj;
            try
            {
                obj = new veiculo();
                obj.modelo = txtMVeiculo.Text;
                obj.marca = txtMarcaVeiculo.Text;
                obj.valordia = Convert.ToDouble(txtValorDia.Text);

                contexto = new LPAEntities();
                contexto.veiculo.Add(obj);
                contexto.SaveChanges();
                MessageBox.Show("Incluido com sucesso!");

                txtMVeiculo.Clear();
                txtMVeiculo.Focus();
                txtMarcaVeiculo.Clear();
                txtValorDia.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao incluir" + ex.Message);
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Alterar funcionado
            veiculo obj;
            int codigo;
            try
            {
                codigo = Convert.ToInt32(txtCCliente.Text);
                contexto = new LPAEntities();
                obj = contexto.veiculo.First(c => c.codigo == codigo);
                if (obj != null)
                {
                    obj.modelo = txtMVeiculo.Text;
                    obj.marca = txtMarcaVeiculo.Text;
                    obj.valordia = Convert.ToDouble(txtValorDia.Text);
                    contexto.SaveChanges();
                    MessageBox.Show("Alterado com sucesso.");
                }
                else
                    MessageBox.Show("Veículo não encontrado.");

                txtCCliente.Clear();
                txtMVeiculo.Clear();
                txtMVeiculo.Focus();
                txtMarcaVeiculo.Clear();
                txtValorDia.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar: " + ex.Message);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {

            LPAEntities contexto;//Botão Remover funcionando
            veiculo obj;
            int codigo;
            try
            {
                codigo = Convert.ToInt32(txtCCliente.Text);
                contexto = new LPAEntities();
                obj = contexto.veiculo.First(c => c.codigo == codigo);
                if (obj != null)
                {
                    contexto.veiculo.Remove(obj);
                    contexto.SaveChanges();
                    MessageBox.Show("Removido com sucesso.");
                }
                else
                    MessageBox.Show("Veículo não encontrado.");

                txtCCliente.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao remover: " + ex.Message);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Consultar funcionando
            IEnumerable<veiculo> lista;

            try
            {
                contexto = new LPAEntities();
                lista = from c in contexto.veiculo select c;
                dgvLocacao.DataSource = lista.ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar: " + ex.Message);
            }
        }
    }
}
