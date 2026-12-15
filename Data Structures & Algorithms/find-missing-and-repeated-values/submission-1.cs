public class Solution {
    public int[] FindMissingAndRepeatedValues(int[][] grid) {
        var result=new int[2];
        bool breaks=false;
        int totalLength=0;
        int maxLength=0;
        HashSet<int> num=new HashSet<int>();
        for(int i=0;i<grid.Length;i++){
            for(int j=0;j<grid[i].Length;j++){
                if(j==0){
                    totalLength+=grid[i].Length;
                }
                if(num.Contains(grid[i][j])){
                    result[0]=grid[i][j];
                }else{
                    num.Add(grid[i][j]);
                }
            }
        }
        for(int k=1;k<totalLength;k++){
            if(!num.Contains(k)){
                result[1]=k;
                break;
            }
            maxLength=k;
        }
        if(result[1]==0){
            result[1]=maxLength+1;
        }
        return result; 
    }
}