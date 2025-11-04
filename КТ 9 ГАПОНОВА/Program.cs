using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КТ_9_ГАПОНОВА
{
    internal class Program
    {
        //unsafe static void Main(string[] args)
        //{
        //      int x = 15;
        //    int* y = &x;
        //  Console.WriteLine(*y);
        // x += 15;
        // Console.WriteLine(*y);
        unsafe static void Main(string[] args)
        {
            Console.WriteLine("1: Модификация массива через указатель");
            Case1_ArrayModification();

            Console.WriteLine("\n2: Работа с указателем на указатель");
            Case2_PointerToPointer();
        }
        unsafe static void Case1_ArrayModification()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine("До: ");
            foreach (int num in numbers)
            {
                Console.WriteLine(num + " ");
            }
            Console.WriteLine();
            //ФИКСИРУЕМ массив в памяти и получаем указатель
            // fixed НЕОБХОДИМ, чтобы сборщик мусора не переместил массив
            fixed (int* p = numbers)
            {
                //ПРОХОДИМ по всем элементам массива через указатель
                for (int i = 0; i < numbers.Length; i++)
                {
                    // *(p + i) - получаем доступ к i элементу массива
                    // p - указатель на начало массива
                    // (p + i) - смещаем указатель на i позиций
                    // *(p + i) - разыменовываем, чтобы получить ЗНАЧЕНИЕ элемента
                    *(p + i) += 10;
                    // увеличиваем значение на 10
                }
            }
            Console.WriteLine("После: ");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
        unsafe static void Case2_PointerToPointer()
        {
            int x = 50;
            //СОЗДАЕМ УКАЗАТЕЛЬ на переменную x
            // &x - оператор взятия адреса, получаем АДРЕС переменной x в памяти
            // int* p - объявляем указатель, который будет хранить адрес
            int* p = &x;
            //СОЗДАЕМ УКАЗАТЕЛЬ НА УКАЗАТЕЛЬ
            // &p - берем адрес самого указателя p
            // int** pp - указатель, который хранит адрес другого указателя
            int** pp = &p;
            //ВЫВОДИМ АДРЕСА и начальное значение
            Console.WriteLine($"Адрес x: 0x{(ulong)&x:X}");
            Console.WriteLine($"Адрес p: 0x{(ulong)&p:X}");
            Console.WriteLine($"Значение x до: {x}");
            //ИЗМЕНЯЕМ значение x через двойной указатель
            // **pp - двойное разыменование
            //   *pp - получаем указатель p (значение pp - это адрес p)
            //   **pp - получаем значение x (значение p - это адрес x)
            **pp = 999;
            Console.WriteLine($"Значение x после изменения через **pp: {x}");



        }
    }
}