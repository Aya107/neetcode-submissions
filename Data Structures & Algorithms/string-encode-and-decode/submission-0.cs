public class Solution {

    public string Encode(IList<string> strs)
    {
        var sb = new System.Text.StringBuilder();

        foreach (var str in strs)
        {
            sb.Append(str.Length);
            sb.Append('#');
            sb.Append(str);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s)
    {
        List<string> strs = new List<string>();
        int i = 0;
        
        while (i < s.Length)
        {
            int length = 0;
            while (s[i] != '#')
            {
                length = length * 10 + (s[i] - '0');
                i++;
            }
            i++;
            
            strs.Add(s.Substring(i, length));
            i += length;
        }
        
        return strs;
    }
}
