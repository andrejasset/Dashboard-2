using LiveCharts.Defaults;
using LiveCharts.Wpf;
using LiveCharts;

namespace Dashboard_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
           
            SetupTxt();

         
            SetupCartesiano();

           
            SetupPizza();
        }

        private void SetupCartesiano()
        {
            // Cria uma nova série do tipo Line (Linha)
            var lineSeries = new LineSeries
            {
                Title = "Evolução do Consumo de Café em Rondônia (2020–2025)",
                // Usaremos valores numéricos (double) para o eixo Y
                Values = new ChartValues<double> { 1.200, 850, 600, 700, 1.300, 900, 1.450, 740, 950, 640, 780, 1.600, 1.000, 670, 820, 1.750, 1.050, 700, 860, 1.900, 1.100, 730, 900 },
                // Preenche a área sob a linha
                Fill = System.Windows.Media.Brushes.Transparent,
                // Espessura da linha
                StrokeThickness = 3,
                // Desenha pontos em cada valor
                PointGeometry = DefaultGeometries.Circle,
                PointGeometrySize = 10,
                PointForeground = System.Windows.Media.Brushes.White
            };
            // Adiciona a série ao gráfico
            Cartesiano.Series = new SeriesCollection { lineSeries };
            // Define os rótulos (labels) para o eixo X (Meses)
            Cartesiano.AxisX.Add(new Axis
            {
                Title = "Ano",
                Labels = new[] { "2020", "2021", "2022", "2023", "2024", "2025"}
            });
            // Define o eixo Y
            Cartesiano.AxisY.Add(new Axis
            {
                Title = "Cidades",
                Labels = new[] { "JIPA, PVH, VLH, COAL "}

            });
            // Adiciona uma legenda
            Cartesiano.LegendLocation = LegendLocation.Top;
        }

        private void Form1_Load(object sender, EventArgs e)
        {



        }

        private void SetupTxt()
        {
            label1.Text = "Cidade com maior volume:";
            label2.Text = "Porto Velho";

            label3.Text = "Consumo total em 2025:";
            label4.Text = "4.630";

            label5.Text = "Sorvete mais popular:";
            label6.Text = "Chocolate";

            label7.Text = "Total de pessoas entrevistadas:";
            label8.Text = "1000";
        }
        
        private void SetupPizza()
        { 
            
            var pieSeriesCollection = new SeriesCollection();
            
            pieSeriesCollection.Add(new PieSeries
                {
                    Title = "Chocolate",
                    Values = new ChartValues<ObservableValue> { new ObservableValue(30) },
                    DataLabels = true,
                    LabelPoint = chartPoint => $"{chartPoint.Y}%" 
                });
                pieSeriesCollection.Add(new PieSeries
                {
                    Title = "Morango",
                    Values = new ChartValues<ObservableValue> { new ObservableValue(25) },
                    DataLabels = true,
                    LabelPoint = chartPoint => $"{chartPoint.Y}%"
                });
                pieSeriesCollection.Add(new PieSeries
                {
                    Title = "Baunilha",
                    Values = new ChartValues<ObservableValue> { new ObservableValue(20) },
                    DataLabels = true,
                    LabelPoint = chartPoint => $"{chartPoint.Y}%"
                });
                pieSeriesCollection.Add(new PieSeries
                {
                    Title = "Pistache",
                    Values = new ChartValues<ObservableValue> { new ObservableValue(10) },
                    DataLabels = true,
                    LabelPoint = chartPoint => $"{chartPoint.Y}%"
                });

            pieSeriesCollection.Add(new PieSeries
            {
                Title = "Manga",
                Values = new ChartValues<ObservableValue> { new ObservableValue(8) },
                DataLabels = true,
                LabelPoint = chartPoint => $"{chartPoint.Y}%"
            });

            pieSeriesCollection.Add(new PieSeries
            {
                Title = "Outros",
                Values = new ChartValues<ObservableValue> { new ObservableValue(7) },
                DataLabels = true,
                LabelPoint = chartPoint => $"{chartPoint.Y}%"
            });

            
            Pizza.Series = pieSeriesCollection;

               
                Pizza.InnerRadius = 50; // 50 pixels de raio interno (buraco)

               
                Pizza.LegendLocation = LegendLocation.Bottom;
            
        }
    }
}
