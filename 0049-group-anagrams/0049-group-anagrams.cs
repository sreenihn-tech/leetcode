public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new();

        foreach (string str in strs) {
            int[] count = new int[26];

            foreach (char c in str) {
                count[c - 'a']++;
            }

            StringBuilder keyBuilder = new();

            foreach (int n in count) {
                keyBuilder.Append(n).Append('#');
            }

            string key = keyBuilder.ToString();

            if (!groups.ContainsKey(key)) {
                groups[key] = new List<string>();
            }

            groups[key].Add(str);
        }

        return groups.Values
                     .Cast<IList<string>>()
                     .ToList();
    }
}