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
    public bool IsPalindrome(ListNode head) {
        StringBuilder front=new StringBuilder();
        StringBuilder back=new StringBuilder();
        var cur=head;
        while(cur!=null){
            front.Append(cur.val);
            cur=cur.next;
        }
        for(int i=front.Length-1;i>=0;i--){
            back.Append(front[i]);
        }
        if(back.Equals(front)){
            return true;
        }
        return false;
    }
}