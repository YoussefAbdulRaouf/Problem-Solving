public class Solution {
    public int MostFrequentPrime(int[][] mat) {

        Dictionary<int, int> freq = new();

        int answer = -1;
        int maxFreq = 0;

        for (int i = 0; i < mat.Length; i++) {
            for (int j = 0; j < mat[0].Length; j++) {

                for (int rowStep = -1; rowStep <= 1; rowStep++) {
                    for (int colStep = -1; colStep <= 1; colStep++) {

                        if (rowStep == 0 && colStep == 0) continue;

                        int row = i;
                        int col = j;
                        int number = 0;

                        while (row >= 0 && row < mat.Length &&
                               col >= 0 && col < mat[0].Length) {

                            number = number * 10 + mat[row][col];

                            if (number > 10 && IsPrime(number)) {

                                freq[number] = freq.GetValueOrDefault(number) + 1;

                                if (freq[number] > maxFreq ||
                                   (freq[number] == maxFreq && number > answer)) {

                                    maxFreq = freq[number];
                                    answer = number;
                                }
                            }

                            row += rowStep;
                            col += colStep;
                        }
                    }
                }
            }
        }

        return answer;
    }

    public static bool IsPrime(int number) {
        if (number <= 1) return false;
        if (number <= 3) return true;
        if (number % 2 == 0 || number % 3 == 0) return false;

        for (int i = 5; i * i <= number; i += 6) {
            if (number % i == 0 || number % (i + 2) == 0)
                return false;
        }

        return true;
    }
}