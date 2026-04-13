public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        Dictionary<int, int>  dict = new Dictionary<int, int>();
        
        for (int i = 0; i < nums.Length; i++)
        {
            int k = target - nums[i];

            if (dict.ContainsKey(k))
            {
                return new int[] { dict[k], i };
            }
            
            if (!dict.ContainsKey(nums[i])) 
            {
                dict.Add(nums[i], i);
            }
        }
        return new int[] {-1, -1};
    }
}
