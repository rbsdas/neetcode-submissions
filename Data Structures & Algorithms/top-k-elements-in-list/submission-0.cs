public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> elements = new();

        foreach(int i in nums){
            if (!elements.ContainsKey(i))
                elements[i]=1;
            else
                elements[i]++;
        }

        return        elements.OrderByDescending(x=>x.Value).Select(x=>x.Key).Take(k).ToArray();

        //elements.Sort();

    }
}
