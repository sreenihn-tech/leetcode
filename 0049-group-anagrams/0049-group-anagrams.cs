public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> occurance = new();
        IList<IList<string>> result = new List<IList<string>>();
        for(int i=0 ; i < strs.Length; i++){
            int[] track = new int[26];
            for(int j=0; j < strs[i].Length ; j++){
                track[strs[i][j]-'a']++;
            }
            string key = "";
            foreach(int n in track){
                key+=n+"#";
            }
            if(occurance.ContainsKey(key)){
                occurance[key].Add(strs[i]);
            }
            else
                occurance[key] = new List<string>(){strs[i]};
        }
        foreach(var key in occurance){
            var ss = new List<string>();
            foreach(var v in key.Value){
                ss.Add(v);
            }
            result.Add(ss);
        }
        return result;
    }
}