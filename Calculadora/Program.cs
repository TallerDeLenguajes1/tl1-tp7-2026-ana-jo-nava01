using System.Runtime.InteropServices.Marshalling;
using EspacioCalculadora;

Calculadora miCalculadora = new Calculadora();

int opcion;
do
{
    Console.WriteLine("==Calculadora==");
    Console.WriteLine("==Operaciones entre 2 numeros==");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Limpiar");
    opcion = int.Parse(Console.ReadLine());

    if(opcion < 1 || opcion > 5)
    {
        Console.WriteLine("Error");
    }
}while(opcion < 1 || opcion > 5);

int num1 = 0;
int num2 = 0;
string entrada;
Console.WriteLine("Ingrese el primer numero: ");
entrada = Console.ReadLine();
if(!int.TryParse(entrada, out num1))
{
    Console.WriteLine("Error: ingrese un numero.");
} else
{
    Console.WriteLine("Ingrese el segundo numero: ");
    entrada = Console.ReadLine();
    if(!int.TryParse(entrada, out num2))
    {
        Console.WriteLine("Error: ingrese un numero.");
    } else
    {
        miCalculadora.Sumar(num1);
        switch(opcion)
        {
        case 1:
            miCalculadora.Sumar(num2);
            break;
        case 2:
            miCalculadora.Restar(num2);
            break;
        case 3:
            miCalculadora.Multiplicar(num2);
            break;
        case 4:
            miCalculadora.Dividir(num2);
            break;
        case 5:
            miCalculadora.Limpiar();
            break;
        }

        Console.WriteLine($"Resultado = {miCalculadora.Resultado}");
    }
}

int continuar;
do
{
    Console.WriteLine("Desea continuar operando? 1/0");
    continuar = int.Parse(Console.ReadLine());
    if(continuar != 1 && continuar != 0)
    {
        Console.WriteLine("ERROR.");
    }
}while(continuar != 1 && continuar != 0);
if(continuar == 0)
{
    Console.WriteLine("== ADIOS :> ==");
} else
{
    do
    {
        do
        {
            Console.WriteLine("==Calculadora==");
            Console.WriteLine("==Operaciones entre 2 numeros==");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Limpiar");
            opcion = int.Parse(Console.ReadLine());

            if(opcion < 1 || opcion > 5)
            {
                Console.WriteLine("Error");
            }
        }while(opcion < 1 || opcion > 5);

        int num3 = 0;
        string entrada2;
        Console.WriteLine("Ingrese el siguiente numero: ");
        entrada2 = Console.ReadLine();
        if(!int.TryParse(entrada2, out num3))
        {
            Console.WriteLine("Error: ingrese un numero.");
        } else
        {
            switch(opcion)
            {
            case 1:
                miCalculadora.Sumar(num3);
                break;
            case 2:
                miCalculadora.Restar(num3);
                break;
            case 3:
                miCalculadora.Multiplicar(num3);
                break;
            case 4:
                miCalculadora.Dividir(num3);
                break;
            case 5:
                miCalculadora.Limpiar();
                break;
            }

            Console.WriteLine($"Resultado = {miCalculadora.Resultado}");
        }      

        do
        {
            Console.WriteLine("Desea continuar operando? 1/0");
            continuar = int.Parse(Console.ReadLine());
            if(continuar != 1 && continuar != 0)
            {
                Console.WriteLine("ERROR.");
            }
        }while(continuar != 1 && continuar != 0);
    }while(continuar != 0);
}

