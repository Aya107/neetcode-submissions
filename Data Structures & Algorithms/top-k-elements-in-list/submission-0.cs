public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            if (dict.ContainsKey(num))
            {
                dict[num]++;
            }
            else
            {
                dict[num] = 1;
            }
        }
        
        PriorityQueue<int,int> priorityQueue = new PriorityQueue<int,int>(k);

        foreach (var pair in dict)
        {
            
            if (priorityQueue.Count < k)
            {
                priorityQueue.Enqueue(pair.Key, pair.Value); 
            }
            else
            {
                priorityQueue.TryPeek(out int element, out int minFreq);

                if (pair.Value > minFreq)
                {
                    priorityQueue.Dequeue();
                    priorityQueue.Enqueue(pair.Key, pair.Value); 
                }
            }
        }
        
        int[] result =  new int[k];
        for (int i = 0; i < k; i++)
        {
            result[i] = priorityQueue.Dequeue();
        }
        
        return result;
    }
}
