public class Solution {
    public int FindDuplicate(int[] nums) {
        var occurance = new int[nums.Length];
        for(int i = 0; i < nums.Length ; i++){
            occurance[nums[i]-1]++;
            if(occurance[nums[i]-1] > 1) return nums[i];
        }
        return 0;
    }
}