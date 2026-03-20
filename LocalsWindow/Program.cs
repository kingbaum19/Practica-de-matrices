// See https://aka.ms/new-console-template for more information
using System;
using Microsoft.VisualBasic;





int[] numeros = new int[10];
string nombre;
string apellido;
string input;
int i;
for (i = 0; i < 10; i++)
{
    Console.WriteLine("Por favor ingrese 10 números");
    input = Console.ReadLine();
    numeros[i] = int.Parse(input);
}
Console.WriteLine("Ingrese tu nombre");
nombre = Console.ReadLine();
Console.WriteLine("Ingrese tu apellido");
apellido = Console.ReadLine();
Console.Write("Nombre Ingresado: " + nombre + "\n");
Console.Write("Apellido Ingresado: " + apellido + "\n");
for (i = 0; i < numeros.Length; i++)
{
    Console.WriteLine("Numeros ingresados a la matriz: " + numeros[i]);
}
