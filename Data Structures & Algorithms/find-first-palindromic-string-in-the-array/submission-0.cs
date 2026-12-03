public class Solution {
    public string FirstPalindrome(string[] words) {
        if(words.Length==0){
            return "";
        }
        bool truth=false;
        for(int i=0;i<words.Length;i++){
            int j=0;
            int k=words[i].Length-1;
            truth=true;
            if(k==0){
                return words[i];
            }
            while(j<=k){
                if(words[i][j]!=words[i][k]){
                    truth=false;
                    break;
                }
                j++;
                k--;
            }
            if(truth){
                return words[i];
            }
        }
        return "";
    }
}
