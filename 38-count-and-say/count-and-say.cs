public class Solution {
    public string CountAndSay(int n) {
        string result = "1";
        for (int i = 1; i < n; i++) {
            StringBuilder temp = new StringBuilder();
            int count = 1;

            for (int j = 1; j < result.Length; j++) {
                if (result[j] == result[j - 1]) {
                    count++;
                }
                else {
                    temp.Append(count).Append(result[j - 1]);
                    count = 1;
                }
            }

            temp.Append(count).Append(result[result.Length - 1]);
            result = temp.ToString();
        }

        return result;
    }
}