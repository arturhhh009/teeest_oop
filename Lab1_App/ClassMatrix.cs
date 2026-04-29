using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_App
{
    public class ClassMatrix
    {
        private short[,] matrix;
        public short[,] GetMatrix => matrix;

        public ClassMatrix(int row, int col) 
        {
            matrix = new short[row, col];
        }

        public void FillMatrix(short[,] A, short[,] B)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (A.GetLength(0) != rows || A.GetLength(1) != cols ||
                B.GetLength(0) != rows || B.GetLength(1) != cols)
            {
                throw new ArgumentException("Розміри вхідних матриць A та B повинні збігатися з розмірами поточної матриці.");
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = (short)(A[i, j] + B[i, j]);
                }
            }
        }

        public int GetSumMaxCol()
        {
            int totalSum = 0;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                short maxInCol = matrix[0, j];

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > maxInCol)
                    {
                        maxInCol = matrix[i, j];
                    }
                }
                totalSum += maxInCol;
            }

            return totalSum;
        }
    }
}
