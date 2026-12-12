public class Solution {
    public string RemoveStars(string s) {
        StringBuilder track= new StringBuilder();
        string result="";
        int count=0;
        for(int i=s.Length-1;i>=0;i--){
            if(s[i]=='*'){
                count+=1;
                continue;
            }
            if(count==0){
                track.Append(s[i]);
            }else{
                count-=1;
            }
        }
        for(int i=track.Length-1;i>=0;i--){
            result+=track[i].ToString();
        }
        return result;
    }
}
