public class Solution {
    public int MaximumProduct(int[] nums, int k) {

        PriorityQueue<int, int> minHeap = new PriorityQueue<int, int>();
        
        foreach(var num in nums){
            minHeap.Enqueue(num,num);
        }

        for(int i = 0 ; i < k ; i++){
            int smallest = minHeap.Dequeue();
            minHeap.Enqueue(smallest + 1,smallest + 1);
        }
        long product = 1;

        while(minHeap.Count > 0){
            product = (product * minHeap.Dequeue()) % 1_000_000_007 ;
        }
        
        return (int)product;
    }
}