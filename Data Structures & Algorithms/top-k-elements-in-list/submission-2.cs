public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> count = new Dictionary<int, int>();
        
        foreach (var num in nums)
        {
            if (count.ContainsKey(num))
            {
                count[num]++;
            }
            else
            {
                count[num] = 1;
            }
        }
        
        List<int>[] buckets = new List<int>[nums.Length + 1];

        foreach (var pair in count)
        {
            if (buckets[pair.Value] == null)
            {
                buckets[pair.Value] = new List<int>();
            }
            buckets[pair.Value].Add(pair.Key);
        }

        int[] result =  new int[k];
        int index = 0;
        
        for (int i = buckets.Length - 1; i >= 0 && index < k; i--)
        {
            if (buckets[i] == null) continue;
            
            foreach (var num in buckets[i])
            {
                result[index++] = num;
                
                if (index == k)
                {
                    return result;
                }
            }
        }
        
        return result;
    }
}
