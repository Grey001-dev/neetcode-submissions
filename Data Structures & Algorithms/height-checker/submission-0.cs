public class Solution {
    public int HeightChecker(int[] heights) {
        int[] arr = (int[])heights.Clone();
        int count=0;
        quickSort(0,arr.Length-1,arr);
        for(int i=0;i<arr.Length;i++){
            if(arr[i]!=heights[i]){
                count+=1;
            }
        }
        return count;


        void quickSort(int low,int high,int[] arr){
            if(high<=low){
                return;
            }
            int p=partition(low,high,arr);
            quickSort(p+1,high,arr);
            quickSort(low,p-1,arr);
        }
        int partition(int low,int high,int[] arr){
            int pivot=arr[high];
            int i=low-1;
            for(int j=low;j<high;j++){
                if(arr[j]<=pivot){
                    i++;
                    int save=arr[i];
                    arr[i]=arr[j];
                    arr[j]=save;
                }
            }
            int save1=arr[i+1];
            arr[i+1]=pivot;
            arr[high]=save1;
            return i + 1;
        }
    }
}