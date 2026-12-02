public class Solution {
    public int MaxArea(int[] heights) {
        int i=0;
        int j=heights.Length-1;
        int largest=0;
        while(j>=i){
            if(heights[j]>heights[i]){
                largest=Math.Max(largest,Math.Min(heights[i],heights[j])*(j-i));
                i++;
                continue;
            }else if(heights[i]>heights[j]){
                largest=Math.Max(largest,Math.Min(heights[i],heights[j])*(j-i));
                j--;
                continue;
            }
            largest=Math.Max(largest,Math.Min(heights[i],heights[j])*(j-i));
            i++;
            j--;
        }
        return largest;
    }
}
