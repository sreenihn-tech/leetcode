public class Solution {
    public int ThirdMax(int[] nums) {
        var items = new PriorityQueue<int , int>();
        var seen = new HashSet<int>();
        foreach(int num in nums){
            if(seen.Add(num)){
                items.Enqueue(num,num);
                if(items.Count > 3)
                    items.Dequeue();
            }
        }
        while (items.Count > 1 && items.Count < 3)
        {
            items.Dequeue();
        }
        return items.Peek();
    }
}