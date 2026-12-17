using NetCoreDatos;
using NetCoreDatos.Repositories;

//Data01FirstConnection data01 = new Data01FirstConnection();
//data01.Conectar();
//
//data01.leerDatos();
//
//data01.Desconectar();

// --

//Console.Write("Introduce el número de departamento: ");
//string depa = Console.ReadLine();
//Console.WriteLine();
//
//Data02Parametros data02 = new Data02Parametros();
//await data02.BuscarEmpleadosDepaAsync(int.Parse(depa));

// --

// Data03DeleteEnfermo data03 = new Data03DeleteEnfermo();
// await data03.readEnfermosAsync();
// Console.WriteLine();
// 
// Console.Write("Introduce la inscripción del enfermo a eliminar: ");
// string inscripcion = Console.ReadLine();
// Console.WriteLine();
// await data03.EliminarEnfermoAsync(int.Parse(inscripcion));

// --

// Data04Salas data04 = new Data04Salas();
// await data04.readSalasAsync();
// Console.WriteLine();
// 
// Console.Write("Introduce el código de la sala: ");
// int salaCod = int.Parse(Console.ReadLine());
// Console.WriteLine();
// 
// Console.Write("Introduce el nombre de la sala a cambiar: ");
// string nombreAntiguo = Console.ReadLine();
// Console.WriteLine();
// 
// Console.Write("Introduce el nuevo nombre de la sala: ");
// string nuevoNombre = Console.ReadLine();
// Console.WriteLine();
// 
// await data04.cambiarNombreSala(nombreAntiguo, nuevoNombre, salaCod);
// await data04.readSalasAsync();

// --

SalasRepository salasRepo = new SalasRepository();
List<string> salas = await salasRepo.readSalasAsync();

foreach (string sala in salas) {
    Console.WriteLine(sala);
}

Console.WriteLine();
Console.Write("Introduce el código del hospital: ");
int hospCod = int.Parse(Console.ReadLine());
Console.WriteLine();

Console.Write("Introduce el nombre de la sala a cambiar: ");
string nombreAntiguo = Console.ReadLine();
Console.WriteLine();

Console.Write("Introduce el nuevo nombre de la sala: ");
string nuevoNombre = Console.ReadLine();
Console.WriteLine();

int filasAfectadas = await salasRepo.cambiarNombreSalaAsync(nombreAntiguo, nuevoNombre, hospCod);
Console.WriteLine($"Número de filas afectadas: {filasAfectadas}");