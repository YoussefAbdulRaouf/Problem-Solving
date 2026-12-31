public class Solution {
    public bool Check(int[] nums) {
        bool flag = false;

        for (int i = 1; i < nums.Length; i++) {
            if (nums[i] >= nums[i - 1]) continue;

            if (flag) return false;

            flag = true;
        }

        return !flag || nums[0] >= nums[nums.Length - 1];
    }
}