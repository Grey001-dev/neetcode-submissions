/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public List<int> PostorderTraversal(TreeNode root) {
        List<int> nums=new List<int>();
        postOrder(root);
        void postOrder(TreeNode node){
            if(node ==null){
                return;
            }
            postOrder(node.left);
            postOrder(node.right);
            nums.Add(node.val);
        }
        return nums;
    }
}