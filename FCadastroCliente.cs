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
    public partial class FCadastroCliente : Form
    {
        public FCadastroCliente()
        {
            InitializeComponent();
        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Incluir funcionando
            cliente obj;
            try
            {
                obj = new cliente();
                obj.fone = txtFCliente.Text;
                obj.nome = txtNCliente.Text;
                obj.email = txtEmailCliente.Text;

                contexto = new LPAEntities();
                contexto.cliente.Add(obj);
                contexto.SaveChanges();
                MessageBox.Show("Incluido com sucesso!");

                txtNCliente.Clear();
                txtNCliente.Focus();
                txtFCliente.Clear();
                txtEmailCliente.Clear();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Alterar funcionando
            cliente obj;
            int codigo;
            try
            {
                codigo = Convert.ToInt32(txtCCliente.Text);
                contexto = new LPAEntities();
                obj = contexto.cliente.First(c => c.codigo == codigo);
                if (obj != null)
                {
                    obj.nome = txtNCliente.Text;
                    obj.fone = txtFCliente.Text;
                    obj.email = txtEmailCliente.Text;
                    contexto.SaveChanges();
                    MessageBox.Show("Alterado com sucesso!");
                }
                else
                    MessageBox.Show("Cliente não encontrado!");

                txtCCliente.Clear();
                txtNCliente.Clear();
                txtNCliente.Focus();
                txtFCliente.Clear();
                txtEmailCliente.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar: " + ex.Message);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Remover funcionando
            cliente obj;
            int codigo;
            try
            {
                codigo = Convert.ToInt32(txtCCliente.Text);
                contexto = new LPAEntities();
                obj = contexto.cliente.First(c => c.codigo == codigo);
                if (obj != null)
                {
                    contexto.cliente.Remove(obj);
                    contexto.SaveChanges();
                    MessageBox.Show("Removido com sucesso!");
                }
                else
                    MessageBox.Show("Cliente não encontrado!");

                txtCCliente.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao remover: " + ex.Message);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;//Botão Consultar funcionado
            IEnumerable<cliente> lista;

            try
            {
                contexto = new LPAEntities();
                lista = from c in contexto.cliente select c;
                dgvCliente.DataSource = lista.ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar: " + ex.Message);
            }
        }
    }
}
