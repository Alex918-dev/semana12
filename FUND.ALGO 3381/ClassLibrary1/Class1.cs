using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Class1
    {



        static int[] Vnumeros = new int[5];        //crear vector o variable de clase (usar dentro de cualquie metodo)
        public void insertar()
        {
            for (int i = 0; i < Vnumeros.Length; i++)

            {
                Vnumeros[i] = int.Parse(Console.ReadLine());    //leer y agregar  

            }
        }
        public void mostrar()
        {

            for (int i = 0; i < Vnumeros.Length; i++)

            {
                Console.WriteLine(Vnumeros[i]);   //imprimir

            }


        }
        public void OrdenarElemento()
        {
            for (int i = 0; i < Vnumeros.Length; i++)   //ejecutar algoritmo 5 veses 
            {
                for (int j = 0; j < Vnumeros.Length - 1; j++)   //por cada ves, comapare los elementos   (añadimos -1, paraa que se detenga en el penultimo comparacion)

                {

                    if (Vnumeros[j] > Vnumeros[j + 1]) //  j=la pociion en este caso empieza en (0) 

                    {
                        int auxiliar = Vnumeros[j];
                        Vnumeros[j] = Vnumeros[j + 1];
                        Vnumeros[j + 1] = auxiliar;

                    }

                }


            }
            mostrar();  //mostras los elementos ordenados



        }
    }
}

