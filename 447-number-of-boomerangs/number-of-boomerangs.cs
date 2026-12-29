public class Solution
{
    public int NumberOfBoomerangs(int[][] points)
    {
        int result = 0;

        for (int i = 0; i < points.Length; i++)
        {
            List<long> distances = new();

            for (int j = 0; j < points.Length; j++)
            {
                if (i == j) continue;

                long dx = (long)points[i][0] - points[j][0];
                long dy = (long)points[i][1] - points[j][1];

                distances.Add(dx * dx + dy * dy);
            }

            foreach (var distance in distances.Distinct())
            {
                int count = distances.Count(x => x == distance);
                result += count * (count - 1);
            }
        }

        return result;
    }
}