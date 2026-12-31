public class Solution {
    public IList<string> RemoveAnagrams(string[] words) {
        List<string> res = new();
        res.Add(words[0]);
        for(int i=0; i < words.Length ; i++){
            if(GetKey(words[i]) != GetKey(res[res.Count -1]))
                res.Add(words[i]);
        }
        return res;
    }
    private static string GetKey(string s){
        int[] track = new int[26];
        StringBuilder KeyBuild = new();
        foreach(var c in s){
            track[c - 'a']++;
        }
        foreach(var c in track){
            KeyBuild.Append(c).Append('#');
        }
        return KeyBuild.ToString();
    }
}