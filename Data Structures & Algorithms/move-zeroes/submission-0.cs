public class Solution {
    public void MoveZeroes(int[] nums) {
        int i=-1;
        int j=0;
        while(j<nums.Length){
            if(nums[j]!=0){
                i++;
                int save=nums[j];
                nums[j]=nums[i];
                nums[i]=save;
            }
            j++;
        }
    }
}