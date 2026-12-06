using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_4_Bim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void gráficoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FGrafico f = new FGrafico();
            f.ShowDialog();
        }

        private void relatórioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRelatorio f = new FRelatorio();
            f.ShowDialog();
        }

        private void locaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FLocacao f = new FLocacao();
            f.ShowDialog();
        }

        private void cadastroClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FCadastroCliente f = new FCadastroCliente();
            f.ShowDialog();
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            //evento que atualiza smp o combobox

            LPAEntities contexto;
            IEnumerable<cliente> lista;
            try
            {
                contexto = new LPAEntities();
                lista = from c in contexto.cliente select c; //pesquisa todos os clientes cadastrados
                cmbCliente.Items.Clear();

                foreach (var item in lista)
                {
                    cmbCliente.Items.Add(item.nome);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro no combobox clientes: " + ex.Message);
            }
        }

        private void dtpFim_Leave(object sender, EventArgs e)
        {
            LPAEntities contexto;
            DateTime inicio, fim;
            IEnumerable<veiculo> lista;
            IEnumerable<veiculo> listaNao;
            IEnumerable<veiculo> listaSim;
            try
            {
                contexto = new LPAEntities();

                lista = from v in contexto.veiculo select v; //pesquisa de todos os veiculos cadastrados

                inicio = dtpInicio.Value;
                fim = dtpFim.Value;

                listaNao = from v in contexto.veiculo
                           join l in contexto.locacao on v.codigo equals l.codveiculo
                           where (l.inicio <= inicio && inicio <= l.fim) || (l.inicio <= fim && fim <= l.fim)
                           select v;

                listaSim = lista.Except(listaNao.Distinct()); //retira os veiculos locados dentro do intervalo 

                cmbVeiculo.Items.Clear();

                foreach (var item in listaSim)
                {
                    cmbVeiculo.Items.Add(item.modelo);
                }

                if (cmbVeiculo.Items.Count == 0)
                    MessageBox.Show("Nenhum carro disponivel neste período de tempo."); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbVeiculo_Leave(object sender, EventArgs e)
        {
            LPAEntities contexto;
            veiculo obj;
            string nome;
            DateTime inicio, fim;
            int d;
            try
            {
                nome = cmbVeiculo.Text;
                if (nome.Length > 1)
                {
                    inicio = dtpInicio.Value;
                    fim = dtpFim.Value;
                    contexto = new LPAEntities();

                    obj = contexto.veiculo.First(c => c.modelo == nome);
                    d = (fim.Date - inicio.Date).Days;
                    txtTotal.Text = (obj.valordia * d).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnConcluirLocacao_Click(object sender, EventArgs e)
        {
            SmtpClient cliente;
            MailMessage mensagem;

            LPAEntities contexto;
            locacao obj;
            veiculo obj1;
            cliente obj2;

            try
            {
                //Parte da locação
                contexto = new LPAEntities();
                obj = new locacao();
                obj1 = contexto.veiculo.First(t => t.modelo.Equals(cmbVeiculo.Text));
                obj2 = contexto.cliente.First(n => n.nome.Equals(cmbCliente.Text));

                obj.inicio = dtpInicio.Value;
                obj.fim = dtpFim.Value;
                obj.valortotal = Convert.ToDouble(txtTotal.Text);
                obj.codveiculo = obj1.codigo;
                obj.codcliente = obj2.codigo;

                contexto.locacao.Add(obj); //Salva os dados do obj da locação.
                contexto.SaveChanges();     

                MessageBox.Show("Locação efetuada com sucesso.");

                //Parte do email

                cliente = new SmtpClient();
                cliente.Host = "smtp.gmail.com";
                cliente.EnableSsl = true;
                cliente.Port = 587;
                cliente.Credentials = new NetworkCredential(txtLoginCliente.Text, txtSenha.Text);

                mensagem = new MailMessage();
                mensagem.Sender = new MailAddress(txtLoginCliente.Text, "Locação do Carro");
                mensagem.From = new MailAddress(txtLoginCliente.Text, "Locação do Carro");
                mensagem.To.Add(new MailAddress(obj2.email, "Apelido" + obj2.email));
                mensagem.Subject = "Locação do Carro!";
                mensagem.Body = "Dados do Veiculo: " + Environment.NewLine + "Modelo: " + obj1.modelo + Environment.NewLine + "Marca: " + obj1.marca + Environment.NewLine + "Data de entrega: " + dtpFim.Value.ToShortDateString();
                cliente.Send(mensagem);

                MessageBox.Show("Email enviado com sucesso!");

                cmbCliente.ResetText();
                dtpInicio.ResetText();
                dtpFim.ResetText();
                cmbVeiculo.ResetText();
                txtTotal.Clear();
                cmbCliente.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
