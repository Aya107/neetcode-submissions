public class Solution {
    public bool IsValid(string s)
    {
        Stack<char> stack = new Stack<char>();

        stack.Push(s[0]);
        for (int i = 1; i < s.Length; i++)
        {
            if(s[i] == '(' || s[i] == '[' || s[i] == '{')
            {
                stack.Push(s[i]);
            }else if (stack.Count != 0)
            {
                if ((stack.Peek() == '(' && s[i] == ')') ||
                          (stack.Peek() == '[' && s[i] == ']') ||
                          
                          (stack.Peek() == '{' && s[i] == '}'))
                {
                    stack.Pop();
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
            
        }
        
        
        return stack.Count == 0;
    }
}
