public class Solution {
    public bool ValidPalindrome(string s) {
        int left = 0, right = s.Length - 1;
        int maxChance = 2;
        bool isMismatchFound = false;
        while(left <= right){
            if(s[left] != s[right]){
                return IsPallindrome(left, right-1,s) || IsPallindrome(left+1, right,s);
            }
            left++;
            right--;
        }
        return true;
    }
    private static bool IsPallindrome(int start, int end, string s){
        while(start <= end){
            if(s[start++] != s[end--])
                return false;
        }
        return true;
    }

}