public class Solution {
    public int Search(int[] nums, int target) {
        int i=0;
        int j=nums.Length-1;
        int res=0;
        while(i<=j){
            int avg=(i+j)/2;
            if(target==nums[avg]){
                return avg;
            }else if(target<nums[avg]){
                j=avg-1;
                res=avg;
            }else{
                i=avg+1;
                res=avg;
            }
        }
        return -1;
    }
}
