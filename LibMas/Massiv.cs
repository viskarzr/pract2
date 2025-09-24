
using Microsoft.Win32;
using System;
using System.Data.Common;
using System.IO;

namespace LibMas
{
    public static class Massiv
    {

        /// <summary>
        /// Создание пустой матрицы
        /// </summary>
        /// <param name="matr"> Матрица </param>
        /// <param name="colomn"> кол-во столбцов </param>
        /// <param name="row"> кол-во строк </param>
        public static void CrMatr(out int[,] matr, int colomn, int row)
        {
            matr = new int[row, colomn];
        }

        /// <summary>
        /// Заполнение матрицы рандомными значениями
        /// </summary>
        /// <param name="matr">матрица</param>
        /// <param name="row">кол-во строк</param>
        /// <param name="colomn">кол-во колонок</param>
        /// <param name="RndMax">Диапозон случайных значений - 0 - RndMax </param>
        public static void InitMatr(out int[,] matr, int row, int colomn, int RndMax)
        {
            Random rnd = new Random();
            matr = new int[row, colomn];
            for (int i = 0; i < matr.GetLength(0); i++)
            {
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    matr[i, j] = rnd.Next(0, RndMax);
                }
            }
        }

        /// <summary>
        /// Сохранение матрицы 
        /// </summary>
        /// <param name="matr">Матрица</param>
        public static void SaveMatr(ref int[,] matr) // проверить это рпм
        {
            SaveFileDialog save = new SaveFileDialog();
            save.DefaultExt = ".txt";
            save.Filter = "Все файлы(*.*) | *.* |Текстовые файлы | *.txt";
            save.FilterIndex = 2;
            save.Title = "Сохранение таблицы";

            if (save.ShowDialog() == true)
            {
                StreamWriter file = new StreamWriter(save.FileName);
                file.WriteLine(matr.GetLength(0));
                file.WriteLine(matr.GetLength(1));
                for (int i = 0; i < matr.GetLength(0); i++)
                {
                    for (int j = 0; j < matr.GetLength(1); j++)
                    {
                        file.WriteLine(matr[i, j]);
                    }
                }
                file.Close();
            }
        }

        /// <summary>
        /// Открытие матрицы 
        /// </summary>
        /// <param name="matr">Матрица</param>
        public static void OpMatr(ref int[,] matr) // не работает
        {
            OpenFileDialog open = new OpenFileDialog();
            open.DefaultExt = ".txt";
            open.Filter = "Все файлы(*.*) | *.* |Текстовые файлы | *.txt";
            open.FilterIndex = 2;
            open.Title = "Открытие таблицы";

            if (open.ShowDialog() == true)
            {
                StreamReader file = new StreamReader(open.FileName);
                int row = Convert.ToInt32(file.ReadLine()); 
                int colomn = Convert.ToInt32(file.ReadLine());

                matr = new int [row, colomn];
                for (int i = 0; i < row; i++)
                {
                    for (int j = 0; j < colomn; j++)
                    {
                        matr[i, j] = Convert.ToInt32(file.ReadLine());
                    }
                }
                file.Close();
            }
        }
    }

}
