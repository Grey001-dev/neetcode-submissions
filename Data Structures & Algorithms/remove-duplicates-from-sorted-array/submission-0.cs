public class Solution {
    public int RemoveDuplicates(int[] nums) {
        HashSet<int> myset=new HashSet<int>(nums);
        int i=0;
        foreach(int num in myset){
            nums[i]=num;
            i++;
        }
        return myset.Count;
    }
}