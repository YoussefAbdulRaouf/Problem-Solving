public class Solution {
    public int SumDivisibleByK(int[] nums, int k) {
        Array.Sort(nums);

        int sum = 0;
        int count = 1;

        for (int i = 1; i < nums.Length; i++) {
            if (nums[i] == nums[i - 1]) {
                count++;
            }
            else {
                if (count % k == 0)
                    sum += count * nums[i - 1];

                count = 1;
            }
        }

        if (count % k == 0)
            sum += count * nums[nums.Length - 1];

        return sum;
    }
}