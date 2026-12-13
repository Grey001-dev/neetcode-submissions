public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int i=0;
        int j=numbers.Length-1;
        int[] result=new int[2];
        while(i<j){
            int sum=numbers[i]+numbers[j];
            if(sum>target){
                j--;
                continue;
            }else if(sum==target){
                result=[i+1,j+1];
                break;
            }else{
                i++;
                continue;
            }
        }
        return result;
    }
}
