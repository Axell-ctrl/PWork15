//**************************************************************************************************************************************************************
//*Практическая работа №15                                                                                                                                     *
//*Сделал Егоров Н.Н, группа 2-ИСП                                                                                                                             *
//*Задание: Заполнить файл n числами [-5.00, 10.11]. Вывести содержимое файла на экран, найти наименьший чётный элемент m, увеличить на m исходные значения.   *
//**************************************************************************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Практическая_работа__15
{
    internal class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Что-то пошло не так! Ошибка: {ex.Message} Попробуйте ещё раз.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        static void WriterFile(uint count, string filepath)
        {
            Random rnd = new Random();

            FileStream fwriter = new FileStream(filepath, FileMode.Create);//создание файла
            StreamWriter writer = new StreamWriter(fwriter);//открытие потока для записи текста

            for (int i = 0; i < count; i++)
            {
                double number = rnd.Next(-500, 1012) / 100.0;
                writer.Write(number + " ");
            }
            writer.Close();//закрытие потока записи
        }
        static void ReaderFile(uint count, string filepath)
        {
            double[] arrRead = new double[count];
            string tempStr;
            double min = 0;      
            bool found = false;  
            Console.WriteLine($"--- Содержимое файла {filepath} ---");

            FileStream freader = new FileStream(filepath, FileMode.Open);//открытие файла по указанному пути
            StreamReader reader = new StreamReader(freader);//создание объекта StreamReader для чтения данных из потока

            while ((tempStr = reader.ReadLine()) != null)//цикл до того момента, пока не будет достигнут конец файла
            {
                tempStr = tempStr.Trim();
                string[] text = tempStr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);//разделение строки на массив с удалением пустых элементов
                for (int i = 0; i < text.Length; i++)
                {
                    arrRead[i] = Double.Parse(text[i]);
                    Console.Write(arrRead[i] + " ");

                    if ((int)arrRead[i] % 2 == 0)//проверка числа на чётность
                    {
                        if (found == false || arrRead[i] < min)
                        {
                            min = arrRead[i];
                            found = true;
                        }
                    }
                }
            }
            reader.Close();//закрытие потока чтения
            Console.WriteLine();

            if (found == true)
            {
                Console.WriteLine($"\nМинимальное чётное значение m (по целой части) = {min}");
                Console.Write("\nЧисла после увеличения на m: ");
                for (int i = 0; i < arrRead.Length; i++)
                {
                    arrRead[i] += min;
                    Console.Write(Math.Round(arrRead[i], 2) + " ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("В файле нет элементов с чётной целой частью.");
            }
        }
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.Title = "Практическая работа №15";
            Console.WriteLine("Здравствуйте!");
            bool exitProgram = false;

            while (true)
            {
                string filepath = "";
                uint count = 0;
                while (true)
                {
                    try
                    {
                        Console.Write("Введите количество чисел в файле: ");
                        count = UInt32.Parse(Console.ReadLine());
                        if (count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Количество чисел не может быть равно 0. Попробуйте ещё раз!");
                            Console.ForegroundColor = ConsoleColor.White;
                            continue;
                        }
                        break;
                    }
                    catch (FormatException fex)
                    {
                        HandleError(fex);
                    }
                    catch (OverflowException ofex)
                    {
                        HandleError(ofex);
                    }
                    catch (Exception ex)
                    {
                        HandleError(ex);
                    }
                }

                while (true)
                {
                    Console.Write("Укажите путь сохранения файла: ");
                    filepath = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(filepath))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Вы не указали путь сохранения файла. Попробуйте ещё раз!");
                        Console.ForegroundColor = ConsoleColor.White;
                        continue;
                    }
                    break;
                }

                try
                {
                    WriterFile(count, filepath);
                    ReaderFile(count, filepath);
                }
                catch (IOException ioex)
                {
                    HandleError(ioex);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                while (true)
                {
                    try
                    {
                        Console.Write("\nХотите продолжить выполнение? (1-Да/0-Нет): ");
                        int answer = Int32.Parse(Console.ReadLine());
                        if (answer < 0 || answer > 1)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Вы ввели некорректное число. Попробуйте ещё раз.");
                            Console.ForegroundColor = ConsoleColor.White;
                            continue;
                        }
                        else
                        {
                            if (answer == 0)
                            {
                                exitProgram = true;
                                Console.WriteLine("Завершение программы. Нажмите для продолжения...");
                            }
                            break;
                        }
                    }
                    catch (FormatException fex)
                    {
                        HandleError(fex);
                    }
                    catch (OverflowException ofex)
                    {
                        HandleError(ofex);
                    }
                    catch (Exception ex)
                    {
                        HandleError(ex);
                    }
                }

                if (exitProgram == true)
                    break;
            }
            Console.ReadKey();
        }
    }
}
