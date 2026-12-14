public class Solution {
    public bool IsSubsequence(string s, string t) {
        if(string.IsNullOrEmpty(s))
            return true;
        int trackIndex = 0;
        for(int i =0; i < t.Length && trackIndex < s.Length; i++){
            if(s[trackIndex] == t[i]){
                trackIndex++;
            }
        }
        return trackIndex == s.Length;
    }
}