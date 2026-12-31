public class Solution {
    public bool Check(int[] nums) {
        bool flag = false;
        for(int i = 1 ; i< nums.Length ; i++){
            if(nums[i] >= nums[i-1]) continue;
            if(flag && nums[i] < nums[i-1] ) return false;
            if(nums[i] < nums[i-1] && !flag){
                flag = true;
            }
        }
        if(flag) return nums[0] >=  nums[nums.Length - 1];
        return true;
    }
}