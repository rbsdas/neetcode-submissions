public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var dic = new Dictionary<int, int>();
        foreach(var i in nums){
            if(!dic.ContainsKey(i)){
                dic[i] = 1;
            }else{
                dic[i]++;
            }
        }

        var q = new PriorityQueue<int, int>();
        foreach(var pair in dic){
            q.Enqueue(pair.Key, pair.Value * -1);
        }

        var result = new int[k];
        for(int i = 0; i < k; i++){
            result[i] = q.Dequeue();
        }

        return result;
    }
}
