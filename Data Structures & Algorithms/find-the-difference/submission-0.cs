public class Solution {
    public char FindTheDifference(string s, string t) {
        Dictionary<char,int> dict=new Dictionary<char,int>();
        char result=' ';
        for(int i=0;i<s.Length;i++){
            if(!dict.ContainsKey(s[i])){
                dict[s[i]]=1;
            }else{
                dict[s[i]]+=1;
            }
        }
        for(int j=0;j<t.Length;j++){
            if(!dict.ContainsKey(t[j])){
                result=t[j];
                break;
            }else{
                if(dict[t[j]]>1){
                    dict[t[j]]-=1;
                }else{
                    dict.Remove(t[j]);
                }
            }
        }
        return result;
    }
}