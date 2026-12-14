public class Solution {
    public int NumIdenticalPairs(int[] nums) {
        int i=0;
        int j=1;
        int count=0;
        if(nums.Length==0){
            return 0;
        }
        while(i<nums.Length-1){
            if(j>=nums.Length){
                i++;
                j=i+1;
                continue;
            }
            if(nums[i]==nums[j] && i<j){
                count++;
            }
            j++;
        }
        return count;
    }
}