public class Solution {
    public int SubsetXORSum(int[] nums) {
       List<int> subset=new List<int>();
       int answer=0;
       List<List<int>> results=new List<List<int>>();
       void dfs(int i){
            if(i>=nums.Length){
                results.Add(new List<int>(subset));
                return;
            }
            subset.Add(nums[i]);
            dfs(i+1);

            subset.RemoveAt(subset.Count-1);
            dfs(i+1);
       }
       dfs(0);
       foreach(var arr in results){
            int init=0;
            foreach(int n in arr){
                init=init ^ n;
            }
            answer+=init;
       }
       return answer;
    }
}