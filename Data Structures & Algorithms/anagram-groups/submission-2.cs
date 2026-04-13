public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        
        Dictionary<string, List<string>> dict = new Dictionary<string, List<string>>();

        foreach (var s in strs)
        {
            int[] count =  new int[26];
            foreach (var c in s)
            {
                count[c - 'a']++;
            }

            string k = string.Join("#", count);

            if (!dict.ContainsKey(k))
            {
                dict[k] = new List<string>();
            }
            
            dict[k].Add(s);
        }
        
        return dict.Values.ToList<List<string>>();
    }
}
