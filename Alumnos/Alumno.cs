using System;


namespace Alumnos
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Pais { get; set; }
        public DateTime FechaNacimiento { get; set; }

       //Cálculo edad:
        public int Edad
        {
            get
            {
                int edad = DateTime.Now.Year - FechaNacimiento.Year;
                if (FechaNacimiento > DateTime.Now.AddYears(-edad))
                    edad--;
                return edad;
            }
        }
    }
}
