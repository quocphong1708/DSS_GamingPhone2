using System;

class AHP
{
    public static double[] CalculateWeight(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        double[] sumCol = new double[n];
        double[,] norm = new double[n, n];
        double[] weight = new double[n];

        // Sum column
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                sumCol[j] += matrix[i, j];

        // Normalize
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                norm[i, j] = matrix[i, j] / sumCol[j];

        // Average row
        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
                sum += norm[i, j];

            weight[i] = sum / n;
        }

        return weight;
    }
}