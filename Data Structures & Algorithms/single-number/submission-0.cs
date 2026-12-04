public class Solution {
    public int SingleNumber(int[] nums) {
        int i=0;
        foreach(int num in nums){
            if(nums.Count(x=>x==num)==1){
                i=num;
                break;
            }
        }
        return i;
    }
}
