public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int highest=0;
        int save=0;
        for(int i=arr.Length-1;i>=0;i--){
            if(i==arr.Length-1){
                highest=arr[i];
                arr[i]=-1;
                continue;
            }
            if(arr[i]>highest){
                save=arr[i];
                arr[i]=highest;
                highest=save;
            }else{
                arr[i]=highest;
            }
        }
        return arr;
    }
}