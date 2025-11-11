using System;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
internal class Program
{
    static List<Empleados> empleados = new List<Empleados>();
    static void Main()
    {
        int Opcion;
        do
        {
            Console.WriteLine("\nGestion de Empleados.");
            Console.WriteLine("[1]: Agregar (Empleado).");
            Console.WriteLine("[2]: Modificar (Empleados).");
            Console.WriteLine("[3] Eliminar (Empleado).");
            Console.WriteLine("[4]: Mostrar (Empleado).");
            Console.WriteLine("[5]: [Salir].");
            Console.WriteLine("Ingrese una opcción valida.");
            if (!int.TryParse(Console.ReadLine(), out Opcion))
            {
                Console.WriteLine("Opción inválida. Ingrese un número del 1 al 5.");
                continue;
            }
            switch (Opcion)
            {
                case 1: AgregarEmpleado(empleados); break;
                case 2: ModificarEmpleado(empleados); break;
                case 3: EliminarEmpleado(empleados); break;
                case 4: MostrarEmpleados(empleados); break;
                case 5: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("(Opción invalida) Por favor ingresá una opción valida."); break;
            }
        } while (Opcion != 5);
    }
    static void AgregarEmpleado(List<Empleados> empleados)
    {
        Console.WriteLine("     [Añade empleado]");
        Console.WriteLine("Tipo de empleado: [1] empleadoPermanente [2] empleadoTemporal");
        if (!int.TryParse(Console.ReadLine(), out int Tipo) || (Tipo < 1 || Tipo > 2))
        {
            Console.WriteLine("Tipo de empleado inválido. Debe ingresar 1 o 2.");
            return;
        }
        Console.Write("Identificador: ");
        if (!int.TryParse(Console.ReadLine(), out int ID))
        {
            Console.WriteLine("Identificador inválido. Debe ser un número entero.");
            return;
        }
        if (empleados.Exists(empleados => empleados.ID == ID))
        {
            Console.WriteLine("Ya existe el empleado con el ID ingresado. Intente nuevamente con otro número.");
        }
        Console.Write("Nombre: ");
        string Nombre = Console.ReadLine();
        Console.Write("Apellido: ");
        string Apellido = Console.ReadLine();
        Console.Write("Sueldo base: ");
        if (!double.TryParse(Console.ReadLine(), out double SueldoBase))
        {
            Console.WriteLine("Dato inválido. Agregue el sueldo base.");
            return;
        }

        Empleados nuevoEmpleado = null;
        if (Tipo == 1)
        {
            Console.Write("Años de antiguedad: ");
            if (!int.TryParse(Console.ReadLine(), out int antiguedad))
            {
                Console.WriteLine("Dato inválido. Intente nuevamente, ingrese años de antiguedad laboral.");
                return;
            }
            nuevoEmpleado = new EmpleadoPermanente(ID, Nombre, Apellido, SueldoBase, antiguedad);
        }
        else
        {
            Console.Write("Meses de contrato: ");
            if (!int.TryParse(Console.ReadLine(), out int meses))
            {
                Console.WriteLine("Dato inválido. Intente nuevamente.");
                return;
            }
            nuevoEmpleado = new EmpleadoTemporal(ID, Nombre, Apellido, SueldoBase, meses);
        }
        empleados.Add(nuevoEmpleado);
        Console.WriteLine("Empleado añadido correctamente.");
    }
    static void ModificarEmpleado(List<Empleados> empleados)
    {
        Console.WriteLine("Ingrese el ID del empleado a modificar: ");
        if (!int.TryParse(Console.ReadLine(), out int ID))
        {
            Console.WriteLine("Identificador inválido. Intente nuevamente.");
            return;
        }
        Empleados empleado = empleados.Find(empleado => empleado.ID == ID);
        if (empleado != null)
        {
            Console.WriteLine("No existe ningún empleado con ese ID.");
        }
        empleado.Modificar();
        Console.WriteLine("Cuenta modificada correctamente.");
    }
    static void EliminarEmpleado(List<Empleados> empleados)
    {
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }
        Console.WriteLine("Ingrese el ID del empleado por eliminar:");
        if (!int.TryParse(Console.ReadLine(), out int ID))
        {
            Console.WriteLine("Identificador inválido, no existe en la carpeta. Intente nuevamente.");
            return;
        }
        Empleados empleado = empleados.Find(empleado => empleado.ID == ID);

        if (empleado != null)
        {
            Console.WriteLine("No existe ningún empleado con ese número.");
            return;
        }
        Console.WriteLine($"¿Seguro desea eliminar el empleado con el ID {ID}? [si] [no].");
        string confirmacion = Console.ReadLine().ToLower();
        if (confirmacion == "si")
        {
            Console.WriteLine("Cuenta eliminada correctamente.");
        }
        else
        {
            Console.WriteLine("Operación cancelada.");
        }
    }
    static void MostrarEmpleados(List<Empleados> empleados)
    {
        Console.WriteLine("\nLista de empleados");
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados cargados.");
            return;
        }
        foreach (Empleados empleado in empleados)
        {

            empleado.MostrarInformacion();
        }
    }
}
abstract class Empleados
{
    protected int id;
    protected string nombre;
    protected string apellido;
    protected double sueldoBase;
    public int ID { get => id; set => id = value; }
    public string Nombre { get => nombre;  set => nombre = value;} 
    public string Apellido { get => apellido; set => apellido = value; }
    public double SueldoBase { get => sueldoBase; set => sueldoBase = value; }
    public Empleados() { }
    public Empleados(int id, string nombre, string apellido, double sueldoBase)
    {
        this.ID = id;
        this.Nombre = nombre;
        this.Apellido = apellido;
        this.SueldoBase = sueldoBase;
    }

    public virtual double CalcularSueldo()
    {
        return sueldoBase;
    }
    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"Identificador: {id}");
        Console.WriteLine($"Nombre y apellido: {nombre} {apellido}");
        Console.WriteLine($"Sueldo base: {sueldoBase}");
    }
    public virtual void Modificar()
    {
        Console.WriteLine("Ingrese nuevo nombre: ");
        string Nombre = Console.ReadLine();
        Console.WriteLine("Ingrese nuevo apellido: ");
        string Apellido = Console.ReadLine();
        Console.WriteLine("Ingrese nuevo saldo: ");
        if (!double.TryParse(Console.ReadLine(), out double sueldoBase))
        {
            Console.WriteLine("Sueldo base inválido.");
            return;
        }
    }
}
class EmpleadoPermanente : Empleados
{
    protected int antiguedad { get; set; }
    public int Antiguedad { get => antiguedad; set => antiguedad = value; }
    public EmpleadoPermanente(int id, string nombre, string apellido, double sueldoBase, int antiguedad) : base(id, nombre, apellido, sueldoBase)
    {
        this.antiguedad = antiguedad;
    }
    public override double CalcularSueldo()
    {
        return sueldoBase + (antiguedad * 500);
    }
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Tipo: Permanente | Años de antiguedad: {antiguedad}");
        Console.WriteLine($"Sueldo total: {CalcularSueldo()}");
    }
}
class EmpleadoTemporal : Empleados
{
    protected int meses { get; set; }
    public int Meses { get => meses; set => meses = value; }
    public EmpleadoTemporal(int id, string nombre, string apellido, double sueldoBase, int meses) : base(id, nombre, apellido, sueldoBase)
    {
        this.meses = meses;
    }
    public override double CalcularSueldo()
    {
        return sueldoBase + (sueldoBase * 0.10);
    }
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Meses de contrato: {meses}");
        Console.WriteLine($"Sueldo total: {CalcularSueldo}");
    }
}