public class Solution {
    public bool CarPooling(int[][] trips, int capacity) {

        int[] diff = new int[1001];

        foreach (var trip in trips)
        {
            int passengers = trip[0];
            int from = trip[1];
            int to = trip[2];

            diff[from] += passengers;
            diff[to] -= passengers;
        }

        int current = 0;

        for (int i = 0; i < diff.Length; i++)
        {
            current += diff[i];

            if (current > capacity)
                return false;
        }

        return true;
    }
}