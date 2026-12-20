public class Solution {
    public int FindKthLargest(int[] nums, int k) {
        var items = new PriorityQueue<int, int>();
        foreach(int num in nums){
            items.Enqueue(num, num);
            if(items.Count > k)
                items.Dequeue();
        }   
        return items.Peek();
    }
}