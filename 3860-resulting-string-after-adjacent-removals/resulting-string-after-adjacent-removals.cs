public class Solution {
    public string ResultingString(string s) {
        StringBuilder stack = new StringBuilder();

        foreach (char c in s) {
            if (stack.Length > 0) {
                char last = stack[stack.Length - 1];
                int diff = Math.Abs(c - last);
                if (diff == 1 || diff == 25) {
                    stack.Remove(stack.Length - 1, 1);
                    continue;
                }
            }

            stack.Append(c);
        }

        return stack.ToString();
    }
}