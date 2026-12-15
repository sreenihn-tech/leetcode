public class Solution {
    public int MaxArea(int[] height) {
        int left = 0;
        int right = height.Length - 1;
        int max = 0;

        while (left < right) {
            int h = Math.Min(height[left], height[right]);
            int width = right - left;
            max = Math.Max(max, h * width);

            // Move pointer of shorter line
            if (height[left] < height[right])
                left++;
            else
                right--;
        }
        return max;
    }
}