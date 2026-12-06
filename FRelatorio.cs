using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_4_Bim
{
    public partial class FRelatorio : Form
    {
        PrintDocument document = new PrintDocument();
        PrintDialog dialog = new PrintDialog();

        Font fonte;
        String texto;
        public FRelatorio()
        {
            InitializeComponent();
            LPAEntities contexto;
            IEnumerable<locacao> lista;
            string s;

            try
            {
                fonte = new Font("Arial", 12, FontStyle.Regular); //font padrao
                txtRelatorio.Font = fonte;
                document.PrintPage += new PrintPageEventHandler(document_PrintPage);

                contexto = new LPAEntities();
                lista = from c in contexto.locacao select c; //pesquisa do conteudo de locacao 
                s = txtRelatorio.Text;

                foreach (var item in lista)
                {
                    s = s + "locado por " + item.cliente.nome.ToString() + "Veiculo " + item.veiculo.modelo.ToString() +
                        " da marca " + item.veiculo.marca.ToString() + " do dia " + item.inicio.Value.ToShortDateString().ToString() +
                        " até " + item.fim.Value.ToShortDateString().ToString() + " com o total de R$" + item.valortotal.ToString() + Environment.NewLine + Environment.NewLine;
                }

                txtRelatorio.Text = s;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void document_PrintPage(object sender, PrintPageEventArgs e)
        {
            int caracterPorPagina = 0;
            int linhasPorPagina = 0;

            // configura os caracteres por página
            e.Graphics.MeasureString(texto, fonte, e.MarginBounds.Size, StringFormat.GenericTypographic,
                out caracterPorPagina, out linhasPorPagina);

            // Gera a impressão da página
            e.Graphics.DrawString(texto, fonte, Brushes.Black,
                e.MarginBounds, StringFormat.GenericTypographic);

            // retira o que já foi impresso do texto
            if (caracterPorPagina < texto.Length)
                texto = texto.Substring(caracterPorPagina);
            else
                texto = "";

            // Check to see if more pages are to be printed.
            e.HasMorePages = (texto.Length > 0);
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            texto = this.txtRelatorio.Text;//Botão Imprimir funcionando
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                dialog.Document = document;
                document.Print();
            }
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog printDialog = new PrintPreviewDialog();//Botão Visualizar funcionando
            texto = this.txtRelatorio.Text;
            printDialog.Document = document;
            printDialog.ShowDialog();
        }

        private void btnFonte_Click(object sender, EventArgs e)
        {
            DialogResult r;
            r = fontDialog1.ShowDialog();
            if (r == DialogResult.OK)
            {
                fonte = fontDialog1.Font;
                txtRelatorio.Font = fontDialog1.Font;
            }
        }
    }
}
