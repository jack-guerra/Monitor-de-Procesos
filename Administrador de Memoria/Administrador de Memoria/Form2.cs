using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;
using ListView = System.Windows.Forms.ListView;

namespace MonitorRecursos
{
    public partial class Form2 : Form
    {
        private System.Windows.Forms.Timer timer;
        private PerformanceCounter cpuCounter;
        private PerformanceCounter memCounter;

        public Form2()
        {
            InitializeComponent();
            InicializarControles();
            InicializarContadores();
            InicializarTimer();
        }

        // =============================
        // 1️⃣ CREAR CONTROLES DEL FORM
        // =============================
        private void InicializarControles()
        {
            // Botón
            Button btnCargar = new Button
            {
                Text = "Cargar Procesos",
                Location = new System.Drawing.Point(10, 10),
                Width = 150
            };
            btnCargar.Click += BtnCargar_Click;
            this.Controls.Add(btnCargar);

            // ListView
            listView1 = new ListView
            {
                Location = new System.Drawing.Point(10, 50),
                Size = new System.Drawing.Size(500, 350),
                View = View.Details,
                FullRowSelect = true
            };
            listView1.Columns.Add("Nombre del Proceso", 200);
            listView1.Columns.Add("ID", 80);
            listView1.Columns.Add("Memoria (MB)", 150);
            this.Controls.Add(listView1);

            // Gráfica
            chart1 = new Chart
            {
                Location = new System.Drawing.Point(530, 50),
                Size = new System.Drawing.Size(500, 350)
            };
            ChartArea area = new ChartArea("MainArea");
            chart1.ChartAreas.Add(area);

            // Serie de CPU
            Series serieCPU = new Series("CPU (%)");
            serieCPU.ChartType = SeriesChartType.Line;
            serieCPU.Color = System.Drawing.Color.OrangeRed;
            serieCPU.BorderWidth = 2;
            chart1.Series.Add(serieCPU);

            // Serie de Memoria
            Series serieMem = new Series("Memoria (%)");
            serieMem.ChartType = SeriesChartType.Line;
            serieMem.Color = System.Drawing.Color.DeepSkyBlue;
            serieMem.BorderWidth = 2;
            chart1.Series.Add(serieMem);

            this.Controls.Add(chart1);
        }

        // =============================
        // 2️⃣ CONFIGURAR CONTADORES
        // =============================
        private void InicializarContadores()
        {
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            memCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
        }

        // =============================
        // 3️⃣ CONFIGURAR TIMER
        // =============================
        private void InicializarTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 segundo
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        // =============================
        // 4️⃣ EVENTOS
        // =============================
        private void BtnCargar_Click(object sender, EventArgs e)
        {
            CargarProcesos();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ActualizarGrafico();
        }

        // =============================
        // 5️⃣ CARGAR PROCESOS
        // =============================
        private void CargarProcesos()
        {
            listView1.Items.Clear();

            Process[] procesos = Process.GetProcesses();
            foreach (Process p in procesos)
            {
                try
                {
                    ListViewItem item = new ListViewItem(p.ProcessName);
                    item.SubItems.Add(p.Id.ToString());
                    item.SubItems.Add((p.WorkingSet64 / 1024f / 1024f).ToString("0.00"));
                    listView1.Items.Add(item);
                }
                catch { }
            }
        }

        // =============================
        // 6️⃣ ACTUALIZAR GRAFICO
        // =============================
        private void ActualizarGrafico()
        {
            float usoCPU = cpuCounter.NextValue();
            float usoMemoria = memCounter.NextValue();

            // Mantener solo los últimos 30 puntos
            if (chart1.Series["CPU (%)"].Points.Count > 30)
            {
                chart1.Series["CPU (%)"].Points.RemoveAt(0);
                chart1.Series["Memoria (%)"].Points.RemoveAt(0);
            }

            chart1.Series["CPU (%)"].Points.AddY(usoCPU);
            chart1.Series["Memoria (%)"].Points.AddY(usoMemoria);

            chart1.ChartAreas[0].RecalculateAxesScale();
        }
    }
}
