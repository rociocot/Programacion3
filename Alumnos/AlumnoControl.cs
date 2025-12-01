using System;
using System.Windows.Forms;

namespace Alumnos
{
    public partial class AlumnoControl : UserControl
    {
        public AlumnoControl()
        {
            InitializeComponent();
        }

        
        public void CargarAlumno(Alumno alumno)
        {
            lblNombre.Text = alumno.Nombre;
            lblApellido.Text = alumno.Apellido;
            lblPais.Text = alumno.Pais;
            lblFechaNacimiento.Text = alumno.FechaNacimiento.ToShortDateString();
            lblEdad.Text = alumno.Edad.ToString();
        }

        private void AlumnoControl_Load(object sender, EventArgs e)
        {

        }
    }
}

