using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Alumnos
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            CargarAlumnos();
        }

        private void CargarAlumnos()
        {
            // Lista de prueba
            List<Alumno> lista = new List<Alumno>()
            {
                new Alumno {Nombre="Fabiana", Apellido="García", Pais="Argentina", FechaNacimiento=new DateTime(2000,5,10)},
                new Alumno {Nombre="Lara", Apellido="López", Pais="Brasil", FechaNacimiento=new DateTime(1998,2,1)},
                new Alumno {Nombre="Luis", Apellido="Ramírez", Pais="México", FechaNacimiento=new DateTime(2003,7,20)}
            };

            flowPanelAlumnos.Controls.Clear();

            foreach (var al in lista)
            {
                AlumnoControl control = new AlumnoControl();
                control.CargarAlumno(al);
                flowPanelAlumnos.Controls.Add(control);
            }
        }
    }
}
