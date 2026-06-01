using EspacioEmpleado;

Empleado[] empleados = new Empleado[3];

empleados[0] = new Empleado();
empleados[0].Nombre = "Nicole";
empleados[0].Apellido = "Weyerstall";
empleados[0].FecNac = new DateTime(2005, 2, 28);
empleados[0].EstadoCivil = 'S';
empleados[0].FecIngreso = new DateTime(2025, 12, 25);
empleados[0].SueldoBasico = 150000;
empleados[0].Cargo = Cargos.Especialista;

empleados[1] = new Empleado();
empleados[1].Nombre = "Agustin";
empleados[1].Apellido = "Rodriguez";
empleados[1].FecNac = new DateTime(2005, 4, 15);
empleados[1].EstadoCivil = 'C';
empleados[1].FecIngreso = new DateTime(2025, 11, 9);
empleados[1].SueldoBasico = 20500;
empleados[1].Cargo = Cargos.Ingeniero;

empleados[2] = new Empleado();
empleados[2].Nombre = "Luca Valentin";
empleados[2].Apellido = "Borja";
empleados[2].FecNac = new DateTime(2003, 9, 16);
empleados[2].EstadoCivil = 'S';
empleados[2].FecIngreso = new DateTime(2040, 3, 21);
empleados[2].SueldoBasico = 150000;
empleados[2].Cargo = Cargos.Auxiliar;

double monto_total = 0;
int indice_viejo = 0;
int para_jubilar = 0;

for(int i = 0; i < 3; i++)
{
    monto_total += empleados[i].Salario();
    if(empleados[i].Jubilacion() > para_jubilar)
    {
        indice_viejo = i;
    }
}

Console.WriteLine($"Monto total de salarios: {monto_total}");
Console.WriteLine("==Mas proximo a jubilarse==");
Console.WriteLine($"Nombre: {empleados[indice_viejo].Nombre}");
Console.WriteLine($"Apellido: {empleados[indice_viejo].Apellido}");
Console.WriteLine($"Fecha de nacimiento: {empleados[indice_viejo].FecNac}");
Console.WriteLine($"Estado civil: {empleados[indice_viejo].EstadoCivil}");
Console.WriteLine($"Fecha de ingreso: {empleados[indice_viejo].FecIngreso}");
Console.WriteLine($"Sueldo basico: {empleados[indice_viejo].SueldoBasico}");
Console.WriteLine($"Cargo: {empleados[indice_viejo].Cargo}");
