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
    public List<int> InorderTraversal(TreeNode root) {
        List<int> num=new List<int>();
        void AddInorder(TreeNode root){
            if(root==null){
                return;
            }
            AddInorder(root.left);
            num.Add(root.val);
            AddInorder(root.right);
        }
        AddInorder(root);
        return num;
        
    }
}