public class Solution {
    public bool IsSubsequence(string s, string t) {
        int i=0;
        int j=0;
        int totalLength=s.Length;
        while(j<t.Length){
            if(i>=totalLength){
                return true;
            }
            if(s[i]==t[j]){
                i++;
                j++;
            }else{
                j++;
            }
            if(i==totalLength){
                return true;
            }
        }
        return false;
    }
}