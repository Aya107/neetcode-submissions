public class Solution {
    public bool IsAnagram(string s, string t) {
        
        if (s.Length != t.Length)
        {
            return false;
        }

        int[] sCharCount =  new int[26];
        int[] tCharCount = new int[26];

        foreach (var ch in s)
        {
            sCharCount[ch - 'a']++;
        }
        
        foreach (var ch in t)
        {
            tCharCount[ch - 'a']++;
        }

        for (int i = 0; i < 26; i++)
        {
            if (sCharCount[i] != tCharCount[i])
            {
                return false;
            }
        }
        
        return true;
    }
}
