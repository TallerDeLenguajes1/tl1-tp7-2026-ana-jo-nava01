namespace EspacioEmpleado
{
    public enum Cargos
    {
        Auxiliar = 0,
        Administrativo = 1,
        Ingeniero = 2,
        Especialista = 3,
        Investigador = 4
    }
    public class Empleado
    {
        private string nombre;
        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }
        private string apellido;
        public string Apellido
        {
            get => apellido;
            set => apellido = value;
        }
        private DateTime fec_nac;
        public DateTime FecNac
        {
            get => fec_nac;
            set => fec_nac = value;
        }
        private char estado_civil;
        public char EstadoCivil
        {
            get => estado_civil;
            set => estado_civil = value;
        }
        private DateTime fec_ingreso;
        public DateTime FecIngreso
        {
            get => fec_ingreso;
            set => fec_ingreso = value;
        }
        private double sueldo_basico;
        public double SueldoBasico
        {
            get => sueldo_basico;
            set => sueldo_basico = value;
        }
        private Cargos cargo;
        public Cargos Cargo
        {
            get => cargo;
            set => cargo = value;
        }

        public int Antiguedad()
        {
            return DateTime.Now.Year - fec_ingreso.Year;
        }

        public int Edad()
        {
            return DateTime.Now.Year - fec_nac.Year;
        }

        public int Jubilacion()
        {
            return 65 - Edad();
        }

        public double Salario()
        {
            double adicional = 0;
            if(Antiguedad() >= 20)
            {
                adicional = 0.25 * sueldo_basico;
            } else
            {
                adicional = 0.01 * Antiguedad() * sueldo_basico;    
            }

            if(cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)
            {
                adicional = adicional * 1.5;
            }

            if(estado_civil == 'C')
            {
                adicional += 150000;
            }

            return sueldo_basico + adicional;
        }
    }
}