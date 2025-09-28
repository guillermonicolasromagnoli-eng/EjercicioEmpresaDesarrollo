using PreParcialObjetos;

namespace PreParcialObjetos
{
    public enum Especialidad
    {
        Desarrollo,
        Tecnico,
        BaseDatos
    }

    public abstract class Empleado
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }


        protected Empleado(string nombre, string apellido)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;

        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Nombre: {Nombre}, Apellido: {Apellido}");

        }
    }


    public class Administrativo : Empleado
    {
        public string Area { get; set; }
        public string Puesto { get; set; }
        public Administrativo(string nombre, string apellido, string area, string puesto) : base(nombre, apellido)
        {
            this.Area = area;
            this.Puesto = puesto;
        }
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Administrativo: {Nombre} {Apellido}, Área: {Area}, Puesto: {Puesto}");
        }
    }
    public class Tecnico : Empleado
    {
        public Especialidad Especialidad { get; set; }
        public string LenguajePrincipal { get; set; }
        public Tecnico(string nombre, string apellido, Especialidad especialidad, string lenguaje) : base(nombre, apellido)
        {
            this.Especialidad = especialidad;
            this.LenguajePrincipal = lenguaje;
        }
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Técnico: {Nombre} {Apellido}, Especialidad: {Especialidad}, LenguajePrincipal: {LenguajePrincipal}");
        }
    }

    public class Gerente : Empleado
    {
        public int AniosExperiencia { get; set; }
        public int CantidadAreasACargo { get; set; }

        public Gerente(string nombre, string apellido, int aniosExperiencia, int cantidadAreasACargo) : base(nombre, apellido)
        {
            this.AniosExperiencia = aniosExperiencia;
            this.CantidadAreasACargo = cantidadAreasACargo;
        }
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Gerente: {Nombre} {Apellido}, AniosExperiencia: {AniosExperiencia}, CantidadAreasACargo: {CantidadAreasACargo}");
        }
    }

    public class Empresa
    {
        private List<Empleado> empleados = new List<Empleado>();
        public void AgregarEmpleado(Empleado e)
        {
            empleados.Add(e);
        }

        public void ListarEmpleados()
        {
            foreach (var empleado in empleados)
                empleado.MostrarInfo();
            Console.WriteLine("---------------------------------------------------------------------");
        }

        public void ContarTecnicosPorEspecialidad()
        {
            int desarrolloCount = 0, tecnicoCount = 0, baseDatosCount = 0;
            foreach (var empleado in empleados) 
            {
                if (empleado is Tecnico t)
                {
                    switch (t.Especialidad)
                    {
                        case Especialidad.Desarrollo:
                            desarrolloCount++;
                            break;
                        case Especialidad.Tecnico:
                            tecnicoCount++;
                            break;
                        case Especialidad.BaseDatos:
                            baseDatosCount++;
                            break;
                    }

                }
                
            }

            Console.WriteLine($"Cantidad de Desarrolladores: {desarrolloCount}");
            Console.WriteLine($"Cantidad de Técnicos: {tecnicoCount}");
            Console.WriteLine($"Cantidad de Especialistas en Base de Datos: {baseDatosCount}");

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Empresa empresa = new Empresa();
            empresa.AgregarEmpleado(new Administrativo("Pedro", "Ramirez", "Contable", "Cadete"));
            empresa.AgregarEmpleado(new Administrativo("Juan", "Gonzalez", "Contable", "Contador"));
            empresa.AgregarEmpleado(new Administrativo("Luis", "Martinez", "RecursosHumanos", "Personal"));
            empresa.AgregarEmpleado(new Gerente("Miguel", "Torres", 5, 2));
            empresa.AgregarEmpleado(new Gerente("Laura", "Diaz", 7, 4));
            empresa.AgregarEmpleado(new Tecnico("Ana", "Lopez", Especialidad.Desarrollo, "C#"));
            empresa.AgregarEmpleado(new Tecnico("Maria", "Garcia", Especialidad.Desarrollo, "Java"));
            empresa.AgregarEmpleado(new Tecnico("Sofia", "Fernandez", Especialidad.Tecnico, "Pyton"));
            empresa.AgregarEmpleado(new Tecnico("Jorge", "Hernandez", Especialidad.Tecnico, "C#"));
            empresa.AgregarEmpleado(new Tecnico("Elena", "Ruiz", Especialidad.BaseDatos, "SQL"));


            empresa.ListarEmpleados();
            empresa.ContarTecnicosPorEspecialidad();
        }
    }
}

              
