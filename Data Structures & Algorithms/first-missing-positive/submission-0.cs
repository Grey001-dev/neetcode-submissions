public class Solution {
    public int FirstMissingPositive(int[] nums) {
        Array.Sort(nums);
        int result = 1;

        foreach (int num in nums) {
            if (num > 0 && num == result) {
                result++;
            }
        }

        return result;
    }
}