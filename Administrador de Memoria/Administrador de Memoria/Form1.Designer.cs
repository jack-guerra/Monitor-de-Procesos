namespace MonitorMemoriaGrafico
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblUsada;
        private System.Windows.Forms.Label lblLibre;
        private System.Windows.Forms.Label lblPorcentaje;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            progressBar1 = new ProgressBar();
            lblTotal = new Label();
            lblUsada = new Label();
            lblLibre = new Label();
            lblPorcentaje = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(30, 150);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(400, 30);
            progressBar1.TabIndex = 0;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(30, 30);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(86, 15);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Memoria Total:";
            // 
            // lblUsada
            // 
            lblUsada.AutoSize = true;
            lblUsada.Location = new Point(30, 60);
            lblUsada.Name = "lblUsada";
            lblUsada.Size = new Size(93, 15);
            lblUsada.TabIndex = 2;
            lblUsada.Text = "Memoria Usada:";
            // 
            // lblLibre
            // 
            lblLibre.AutoSize = true;
            lblLibre.Location = new Point(30, 90);
            lblLibre.Name = "lblLibre";
            lblLibre.Size = new Size(87, 15);
            lblLibre.TabIndex = 3;
            lblLibre.Text = "Memoria Libre:";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Location = new Point(30, 120);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(30, 15);
            lblPorcentaje.TabIndex = 4;
            lblPorcentaje.Text = "Uso:";
            // 
            // button1
            // 
            button1.Location = new Point(343, 46);
            button1.Name = "button1";
            button1.Size = new Size(100, 43);
            button1.TabIndex = 5;
            button1.Text = "Detalle de procesos";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(480, 220);
            Controls.Add(button1);
            Controls.Add(lblPorcentaje);
            Controls.Add(lblLibre);
            Controls.Add(lblUsada);
            Controls.Add(lblTotal);
            Controls.Add(progressBar1);
            Name = "Form1";
            Text = "Monitor de Memoria";
            ResumeLayout(false);
            PerformLayout();
        }

        private Button button1;
    }
}