public class Solution {
    public void Rotate(int[] nums, int k) {
        k = k % nums.Length;
        int n = nums.Length;
        Reverse(nums, 0, n-1);
        Reverse(nums, 0, k-1);
        Reverse(nums, k, n-1);
    }

    private void Reverse(int[]  nums, int left, int right){
        while(left < right){
            int temp = nums[left];
            nums[left] = nums[right];
            nums[right] = temp;
            left++;
            right--;
        }
    }
}