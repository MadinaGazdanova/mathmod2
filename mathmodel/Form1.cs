using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MatModel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double p(double x)
        {
            return Math.Log(x + 1);
        }

        double q(double x)
        {
            return x;
        }

        double f(double x)
        {
            return Math.Sin(x);
        }

       

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int N = int.Parse(textBoxN.Text);
            double L = double.Parse(textBoxL.Text);

            double h = L / N;

            double[] x = new double[N + 1];
            double[] y = new double[N + 1];

            double[] a = new double[N + 1];
            double[] b = new double[N + 1];
            double[] c = new double[N + 1];
            double[] d = new double[N + 1];

            double[] A = new double[N + 1];
            double[] B = new double[N + 1];

            for (int i = 0; i <= N; i++)
                x[i] = i * h;

            for (int i = 1; i < N; i++)
            {
                double px = p(x[i]);

                a[i] = 1 / (h * h) - px / (2 * h);
                b[i] = -2 / (h * h) + q(x[i]);
                c[i] = 1 / (h * h) + px / (2 * h);

                d[i] = f(x[i]);
            }

            A[1] = 0;
            B[1] = 0;

            for (int i = 1; i < N; i++)
            {
                double denom = b[i] - a[i] * A[i];

                A[i + 1] = c[i] / denom;
                B[i + 1] = (a[i] * B[i] - d[i]) / denom;
            }

            y[N] = B[N] / (1 - A[N]);

            for (int i = N - 1; i >= 1; i--)
            {
                y[i] = A[i + 1] * y[i + 1] + B[i + 1];
            }

            y[0] = y[1];

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("x", "x");
            dataGridView1.Columns.Add("y", "y");

            for (int i = 0; i <= N; i++)
            {
                dataGridView1.Rows.Add(x[i], y[i]);
            }

            chart1.Series.Clear();

            Series series = new Series();
            series.ChartType = SeriesChartType.Line;

            for (int i = 0; i <= N; i++)
            {
                series.Points.AddXY(x[i], y[i]);
            }

            chart1.Series.Add(series);
        }
    }
}
