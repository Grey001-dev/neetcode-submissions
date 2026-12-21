public class Solution {
    public int LengthOfLongestSubstring(string s) {
        Dictionary<char,int> dict=new Dictionary<char,int>();
        int left=0;
        int maxLength=0;
        for(int right=0;right<s.Length;right++){
            if(!dict.ContainsKey(s[right])){
                dict[s[right]]=1;
            }else{
                dict[s[right]]++;
            }
            while(dict[s[right]]>1){
                dict[s[left]]--;
                left++;
            }
            maxLength=Math.Max(maxLength,right-left+1);
        }
        return maxLength;
    }
}
