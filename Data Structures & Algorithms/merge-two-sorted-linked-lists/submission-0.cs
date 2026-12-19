/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution {
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        var first=list1;
        var second=list2;
        ListNode anchor = new ListNode(0);
        ListNode result = anchor;
        while(first !=null || second !=null){
            if(first==null){
                result.next=new ListNode(second.val);
                result=result.next;
                second=second.next;
                continue;
            }
            if(second==null){
                result.next=new ListNode(first.val);
                result=result.next;
                first=first.next;
                continue;
            }

            if(first.val<second.val){
                result.next=new ListNode(first.val);
                result=result.next;
                first=first.next;
            }else{
                result.next=new ListNode(second.val);
                result=result.next;
                second=second.next;
            }
        }
        return anchor.next;
    }
}