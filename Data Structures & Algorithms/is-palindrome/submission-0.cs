public class Solution {
    public bool IsPalindrome(string s)
    {
        string lower = s.ToLower();
        int left = 0;
        int right = lower.Length - 1;

        while (left < right)
        {
            if (!char.IsLetterOrDigit(lower[left]))
            {
                left++;
                continue;
            }

            if (!char.IsLetterOrDigit(lower[right]))
            {
                right--;
                continue;
            }

            if (lower[left] != lower[right])
            {
                return false;
            }
            
            left++;
            right--;
        }

        return true;
    }
}
