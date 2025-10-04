using System;
using System.Diagnostics;
using System.Windows.Forms;
using MonitorMemoriaGrafico;
using MonitorRecursos;
using Microsoft.VisualBasic.Devices;

namespace MonitorMemoriaGrafico
{
    public partial class Form1 : Form
    {
        private PerformanceCounter memoriaDisponible;
        private ulong memoriaTotal;
        private System.Windows.Forms.Timer timer;

        public Form1()
        {
            InitializeComponent();

            // Configuración inicial
            memoriaDisponible = new PerformanceCounter("Memory", "Available MBytes");

            // Obtener memoria total del sistema
            ComputerInfo info = new ComputerInfo();
            memoriaTotal = info.TotalPhysicalMemory / (1024 * 1024); // MB

            // Configurar barra de progreso
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;

            // Configurar timer (1 segundo)
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 segundo
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            float libreMB = memoriaDisponible.NextValue();
            float usadaMB = memoriaTotal - libreMB;
            float porcentajeUso = (usadaMB / memoriaTotal) * 100;

            // Actualizar etiquetas
            lblTotal.Text = $"Memoria Total: {memoriaTotal} MB";
            lblUsada.Text = $"Memoria Usada: {usadaMB:0.00} MB";
            lblLibre.Text = $"Memoria Libre: {libreMB:0.00} MB";
            lblPorcentaje.Text = $"Uso: {porcentajeUso:0.00}%";

            // Actualizar barra de progreso
            progressBar1.Value = (int)Math.Min(porcentajeUso, 100);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                Form2 ventana = new Form2();
                ventana.Show();
            
        }
    }
}
