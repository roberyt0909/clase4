// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// aprendiendo estructura de datos
string[] dias_semana = { "lunes", "martes", "miercoles", "jueves" };
Console.WriteLine(dias_semana);
// recorrer toda la lista
for (int i = 0; i < dias_semana.Length; i++)
{
    Console.WriteLine($"el día es: {i} - {dias_semana[i]} ");
}
// recorriendo con foreach
foreach (var x in dias_semana)
{
    Console.WriteLine($"desde foreach: {x} ");
}
// imprimiendo solo un dato
Console.WriteLine($"solo un dato: {dias_semana[1]} ");

// un array vacío
int[] vacio = { };

// usando metodos de array
decimal[] precios = { 4.5m, 3.3m, 2.0m, 4.6m };
// ordenar de forma ascendente
Array.Sort(precios);
Console.Write($"ordenando: {string.Join(", ", precios)}");
// revertir el array
Array.Reverse(precios);
Console.Write($"revertido: {string.Join(", ", precios)}");

// listas en c#
List<decimal> notas = new List<decimal>();
foreach (var item in notas)
{
    Console.Write($"mis notas: {item} ");
}
// agregando notas
notas.Add(6.8m);
notas.Add(4.5m);
notas.Add(5.0m);

Console.Write($"\n mis notas: {string.Join("- ", notas)} \n ");
// promedio de notas
decimal promedio = notas.Average();
Console.WriteLine($"El promedio de notas es: {promedio:F2} ");

// Aprendiendo diccionarios
Dictionary<string, int> estudiantes = new Dictionary<string, int>();
// agregando datos
estudiantes["Julio"] = 16;
estudiantes["Lucia"] = 19;
estudiantes["Juan"] = 18;
// recorrer todo el diccionario
foreach (var item in estudiantes)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} años ");
}

// buscar en base a la clave
if (estudiantes.ContainsKey("Juan"))
{
    Console.WriteLine("Si existe");
}
else
{
    Console.WriteLine("No existe en la data");
}

// eliminar un dato
estudiantes.Remove("Juan");
foreach (var item in estudiantes)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} años ");
}

// actualizar datos
estudiantes["Julio"] = 21;
foreach (var item in estudiantes)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} años ");
}

// creando un CRUD básico
List<Dictionary<string, object>> productos = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("Programa para productos");
    Console.WriteLine("1. Agregar Id");
    Console.WriteLine("2. obtener el producto");
    Console.WriteLine("3. Actualizar un dato");
    Console.WriteLine("4. Eliminar un dato");
    Console.WriteLine("5. Salir");
    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a Agregar ID");
        Console.WriteLine("Agregar  ID: ");
        int Id = int.Parse(Console.ReadLine()!);
        var producto = new Dictionary<string, object>();
        producto["Nombre"] = nombre;
        producto["Precio"] = precio;
        producto["Cantidad"] = cantidad;
        productos.Add(producto);
        Console.WriteLine("Producto agreado  ");

    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a Obtener Productos");
        foreach (var item in productos)
        {
            Console.WriteLine($"nombre: {item["Nombre"]} - {item["Precio"]} -  {item["Cantidad"]} ");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("Bienvenido a actualizar Productos");
        Console.WriteLine("Ingrese el nombre para actualizar: ");
        string actualizar = Console.ReadLine()!;
        var producto = productos.Find(x => x["Nombre"].ToString() == actualizar);
        if (producto != null)
        {
            Console.WriteLine("Ingresa nuevo nombre: ");
            producto["Nombre"] = Console.ReadLine()!;
            Console.WriteLine("Ingresa nuevo precio: ");
            producto["Precio"] = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("Ingrese nueva cantidad: ");
            producto["Cantidad"] = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Producto actualizado");
        }

    }
    else if (opcion == "4")
    {
        Console.WriteLine("Bienvenido a Eliminar Productos");
        Console.WriteLine("Ingrese nombre a eliminar");
        string eliminar = Console.ReadLine()!;
        var producto = productos.RemoveAll(d => d["Nombre"].ToString() == eliminar);
        Console.WriteLine("Producto eliminado");

    }
    else if (opcion == "5")
    {
        Console.WriteLine("Saliendo ... ");
        break;
    }
    else
    {
        Console.WriteLine("Datos invalidos, elige uno correcto ");
    }

}

