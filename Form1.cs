using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace fjodnfoiwenfowiefn2026
{
    public partial class Form1 : Form
    {
        private const double NotaAprobada = 70;
        private const double NotaReprobada = 60;
        private const int CantidadPeriodos = 4;
        private const double AsistenciaMinima = 80;

        private readonly List<double> promediosRegistrados = new List<double>();
        private readonly List<string> asignaturasRegistradas = new List<string>();
        private int cantidadAprobadas;
        private int cantidadRecuperacion;
        private int cantidadReprobadas;

        public Form1()
        {
            InitializeComponent();

            if (cmbAsignatura.Items.Count == 0)
            {
                cmbAsignatura.Items.AddRange(new object[]
                {
                    "Matemática",
                    "Lengua Española",
                    "Ciencias Naturales",
                    
                });
            }

            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // Registra una asignatura y muestra el promedio
        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Escribe el nombre del estudiante.");
                txtEstudiante.Focus();
                return;
            }

            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Selecciona la tanda del estudiante.");
                return;
            }

            if (cmbAsignatura.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona una asignatura.");
                return;
            }

            string asignatura = cmbAsignatura.SelectedItem?.ToString() ?? "";
            if (asignaturasRegistradas.Contains(asignatura))
            {
                MessageBox.Show("Esa asignatura ya fue registrada.");
                return;
            }

            if (!double.TryParse(txtP1.Text, out double p1) ||
                !double.TryParse(txtP2.Text, out double p2) ||
                !double.TryParse(txtP3.Text, out double p3) ||
                !double.TryParse(txtP4.Text, out double p4))
            {
                MessageBox.Show("Escribe una calificación numérica en cada período.");
                return;
            }

            if (!NotaValida(p1) || !NotaValida(p2) ||
                !NotaValida(p3) || !NotaValida(p4))
            {
                MessageBox.Show("Cada calificación debe estar entre 0 y 100.");
                return;
            }

            double promedio = (p1 + p2 + p3 + p4) / CantidadPeriodos;
            string situacion;

            if (!chkAsistencia.Checked)
            {
                situacion = "Reprobada por asistencia";
                cantidadReprobadas++;
            }
            else if (promedio >= NotaAprobada)
            {
                situacion = "Aprobada";
                cantidadAprobadas++;
            }
            else if (promedio >= NotaReprobada)
            {
                situacion = "En recuperación";
                cantidadRecuperacion++;
            }
            else
            {
                situacion = "Reprobada";
                cantidadReprobadas++;
            }

            lstBoletin.Items.Add($"{asignatura} - {promedio:F2} - {situacion}");
            promediosRegistrados.Add(promedio);
            asignaturasRegistradas.Add(asignatura);
        }

        // la calificación esté entre 0 y 100.
        private bool NotaValida(double nota)
        {
            return nota >= 0 && nota <= 100;
        }

        // Presenta el promedio general y los conteos del boletín.
        private void btnResumen_Click(object? sender, EventArgs e)
        {
            if (promediosRegistrados.Count == 0)
            {
                MessageBox.Show("Registra al menos una asignatura antes de mostrar el resumen.");
                return;
            }

            double suma = 0;
            foreach (double promedio in promediosRegistrados)
            {
                suma += promedio;
            }

            double promedioGeneral = suma / promediosRegistrados.Count;
            lblPromedioGeneral.Text = promedioGeneral.ToString("F2");
            lblAprobadas.Text = cantidadAprobadas.ToString();
            lblRecuperacion.Text = cantidadRecuperacion.ToString();
            lblReprobadas.Text = cantidadReprobadas.ToString();

            if (cantidadReprobadas > 0)
            {
                lblSituacion.Text = "Tiene asignaturas reprobadas";
            }
            else if (cantidadRecuperacion > 0)
            {
                lblSituacion.Text = "Tiene asignaturas en recuperación";
            }
            else
            {
                lblSituacion.Text = "Aprobó todas las asignaturas";
            }
        }

        // Limpia 
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtEstudiante.Clear();
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;
            chkAsistencia.Checked = false;
            cmbAsignatura.SelectedIndex = -1;
            lstBoletin.Items.Clear();
            promediosRegistrados.Clear();
            asignaturasRegistradas.Clear();
            cantidadAprobadas = 0;
            cantidadRecuperacion = 0;
            cantidadReprobadas = 0;
            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "";
            txtEstudiante.Focus();
        }

        // Cierra la aplicación.
        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Close();
        }
        // Métodos conservados 
        private void Form1_Load(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void lblSituacion_Click(object sender, EventArgs e) { }
        private void lblPromedioGeneral_Click(object sender, EventArgs e) { }
        private void listBox3_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}



