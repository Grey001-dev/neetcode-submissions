public class Solution {
    public void Rotate(int[] nums, int k) {
        Dictionary <int,int> dict=new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++){
            int hash=(i+k) % nums.Length;
            dict[hash]=nums[i];
        }
        int j=0;
        foreach((int key,int value) in dict.OrderBy(x=>x.Key)){
            nums[j]=value;
            j++;
        }
    }
}