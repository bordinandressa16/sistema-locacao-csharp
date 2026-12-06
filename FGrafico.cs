using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Trabalho_4_Bim
{
    public partial class FGrafico : Form
    {
        public FGrafico()
        {
            InitializeComponent();

            Grafico.Titles.Add("Gráficos de Veiculos");
            Grafico.ChartAreas[0].AxisX.Title = "Modelo";
            Grafico.ChartAreas[0].AxisY.Title = "Quantidade de vezes locado";
            Grafico.Series[0].Name = "Locação";
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            LPAEntities contexto;
            try
            {
                contexto = new LPAEntities();
                var lista = from v in contexto.veiculo
                            join l in contexto.locacao on v.codigo equals l.codveiculo
                            group new { v, l } by new { v.codigo, v.modelo } into g
                            select new
                            {
                                Nome = g.Key.modelo,
                                Locado = g.Count(),
                            };

                Grafico.Series[0].Points.Clear();

                foreach (var item in lista)
                {
                    this.Grafico.Series[0].Points.Add(new DataPoint
                    {
                        YValues = new double[] { (double)item.Locado },
                        AxisLabel = item.Nome
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
