public class Solution {
    public string AddSpaces(string s, int[] spaces) {
        int track=0;
        int len=spaces.Length;
        int i=0;
        StringBuilder result=new StringBuilder();
        while(i<s.Length){
            if(track>=spaces.Length){
                result.Append(s[i]);
                i++;
                continue;
            }
            if(i==spaces[track]){
                result.Append(" ");
                i--;
                track++;
            }else{
                result.Append(s[i]);
            }
            i++;
        }
        string r=result.ToString();
        return r;
    }
}
