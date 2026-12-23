public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) {
        Dictionary<int,int> dict=new Dictionary<int,int>();
        int f=m;
        int s=nums2.Length;
        int i=0;
        int j=0;
        int k=0;
        while(i<f || j<s){
            if(i<f && j<s){
                if(nums1[i]<nums2[j]){
                    dict[k]=nums1[i];
                    i++;
                    k++;
                    continue;
                }else{
                    dict[k]=nums2[j];
                    j++;
                    k++;
                    continue;
                }
            }
            if(i>=f){
                dict[k]=nums2[j];
                j++;
                k++;
                continue;
            }else{
                dict[k]=nums1[i];
                i++;
                k++;
                continue;
            }
        }
        int track=0;
        foreach(var item in dict){
            nums1[track]=item.Value;
            track++;
        }
    }
}