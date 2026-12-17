public class Solution {
    public int LongestPalindrome(string s) {
        Dictionary<string,int> dict=new Dictionary<string,int>();
        int count=0;
        foreach(char str in s){
            if(!dict.ContainsKey(str+"")){
                dict[str+""]=1;
            }else{
                count+=2;
                dict.Remove(str+"");
            }
        }
        if(dict.Count>=1){
            count++;
        }
        return count;
        
    }
}