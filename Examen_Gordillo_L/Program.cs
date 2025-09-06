// See https://aka.ms/new-console-template for more information
using Examen_Gordillo_L.Models;
using Examen_Gordillo_L.Context;

MenuNegocios();
static void MenuNegocios()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("GESTIÓN DE NEGOCIOS");
        Console.WriteLine("1.- Ingresar nuevo Negocio");
        Console.WriteLine("2.- Consultar Negocio por ID");
        Console.WriteLine("3.- Listar todos los Negocios");
        Console.WriteLine("4.- Actualizar Negocio");
        Console.WriteLine("5.- Eliminar Negocio");
        Console.WriteLine("6.- Salir");
        Console.WriteLine("Ingrese una opción:");
        string opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1": IngresarNegocio(); 
                break;
            case "2": ConsultarNegocioPorId(); 
                break;
            case "3": ListarNegocios(); 
                break;
            case "4": ActualizarNegocio(); 
                break;
            case "5": EliminarNegocio(); 
                break;
            case "6": 
                return;
            default:
                Console.WriteLine("Opción inválida");
                Console.ReadLine();
                break;
        }
    }
}
static void IngresarNegocio()
{
    Console.Clear();
    Console.WriteLine("INGRESO DE NEGOCIO");
    Console.Write("nombre: ");
    string nombre = Console.ReadLine();
    Console.Write("ruc: ");
    string ruc = Console.ReadLine();
    Console.Write("Fecha Registro: ");
    DateTime fecha = Convert.ToDateTime(Console.ReadLine());
    Console.Write("Ingresos Mensuales: ");
    decimal ingresos = Convert.ToDecimal(Console.ReadLine());
    Console.Write("Número de Empleados: ");
    int empleados = Convert.ToInt32(Console.ReadLine());
    Console.Write("ciudad: ");
    string ciudad = Console.ReadLine();
    Console.Write("sector: ");
    string sector = Console.ReadLine();

    Negocio ng = new Negocio(nombre, ruc, fecha, ingresos, empleados, ciudad, sector);
    var db = new ContextExamen();
    db.Negocio.Add(ng);
    db.SaveChanges();
    Console.WriteLine("Negocio ingresado correctamente.");
    Console.ReadLine();
}

static void ConsultarNegocioPorId()
{
    Console.Clear();
    ListarIdsYNombresNegocios();
    Console.Write("Ingrese el ID del Negocio: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var db = new ContextExamen();
    var negocio = db.Negocio.FirstOrDefault(n => n.id == id);
    if (negocio != null) negocio.Imprimir();
    else Console.WriteLine("Negocio no encontrado.");
    Console.ReadLine();
}

static void ListarNegocios()
{
    Console.Clear();
    var db = new ContextExamen();
    var negocios = db.Negocio.ToList();
    foreach (var n in negocios)
    {
        n.Imprimir();
        Console.WriteLine("----------------------");
    }
    Console.ReadLine();
}

static void ActualizarNegocio()
{
    Console.Clear();
    ListarIdsYNombresNegocios();
    Console.Write("Ingrese el ID del Negocio a actualizar: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var db = new ContextExamen();
    var negocio = db.Negocio.FirstOrDefault(n => n.id == id);
    if (negocio != null)
    {
        
        
        
        Console.Write("Nuevos Ingresos Mensuales: ");
        negocio.ingresosMensuales = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Nuevo Número de Empleados: ");
        negocio.numEmpleados = Convert.ToInt32(Console.ReadLine());
        Console.Write("Nuevo sector: ");
        negocio.sector = Console.ReadLine();
        negocio.fechaUltimaActualizacion = DateTime.Now;

        db.SaveChanges();
        Console.WriteLine("Negocio actualizado correctamente.");
    }
    else Console.WriteLine("Negocio no encontrado.");
    Console.ReadLine();
}

static void EliminarNegocio()
{
    Console.Clear();
    ListarIdsYNombresNegocios();
    Console.Write("Ingrese el ID del Negocio a eliminar: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var db = new ContextExamen();
    var negocio = db.Negocio.FirstOrDefault(n => n.id == id);
    if (negocio != null)
    {
        db.Negocio.Remove(negocio);
        db.SaveChanges();
        Console.WriteLine("Negocio eliminado correctamente.");
    }
    else Console.WriteLine("Negocio no encontrado.");
    Console.ReadLine();
}
static void ListarIdsYNombresNegocios()
{
    Console.Clear();
    Console.WriteLine("LISTA DE NEGOCIOS");

    var db = new ContextExamen();
    var negocios = db.Negocio.ToList();

    if (negocios.Count > 0)
    {
        foreach (var negocio in negocios)
        {
            Console.WriteLine($"ID: {negocio.id} - nombre: {negocio.nombre}");
        }
    }
    else
    {
        Console.WriteLine("No hay negocios registrados.");
    }


}

