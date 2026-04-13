public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
         
        Dictionary<string, List<string>> dict = new Dictionary<string, List<string>>();

        foreach (var s in strs)
        {
            int[] count =  new int[26];
            for (int i = 0; i < s.Length; i++)
            {
                count[s[i] - 'a']++;
            }

            string k = string.Join("#", count);

            if (dict.ContainsKey(k))
            {
                dict[k].Add(s);
            }
            else
            {
                dict.Add(k, new List<string>(){s});
            }
        }
        
        return dict.Values.ToList();
    }
}
