
namespace Lib_5
{

    public static class ClassLib 
    {
        /// <summary>
        /// Находит среднее арифметическое суммы эл-ов нечетных строк
        /// </summary>
        /// <param name="matr"></param>
        /// <returns>Среднее арифметическое элементов</returns>
        public static double[] ArthMatr(int[,] matr)
        {
            int rowCount =(matr.GetLength(0)+1)/2; //количетсво нечетных строк в матрице
            double[] averages = new double[rowCount];
            for (int i = 0, resultIndex = 0; i < matr.GetLength(0); i += 2, resultIndex++)
            {
                double sum = 0;
                for (int j = 0;j<matr.GetLength(1);j++)
                {
                    sum += matr[i, j];
                }
                averages[resultIndex] = sum / matr.GetLength(1);
            }
            return averages;
        }
    }

}
