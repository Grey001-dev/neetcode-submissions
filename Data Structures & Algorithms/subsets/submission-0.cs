public class Solution {
    public List<List<int>> Subsets(int[] nums) {
       List<List<int>> result = new List<List<int>>();
       List<int> n=new List<int>();
       void dfs(int i){
            if(i>=nums.Length){
                result.Add(new List<int>(n));
                return;
            }
            n.Add(nums[i]);
            dfs(i+1);

            n.RemoveAt(n.Count-1);
            dfs(i+1);
       } 
       dfs(0);
       return result;
    }
}
