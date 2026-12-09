public class Solution {
    public int EvalRPN(string[] tokens) {
        Stack<int> nums=new Stack<int>();
        for(int i=0;i<tokens.Length;i++){
            if(tokens[i]=="+" || tokens[i]=="-" || tokens[i]=="*" || tokens[i]=="/"){
                int a=nums.Pop();
                int b=nums.Pop();
                int solve=0;
                switch(tokens[i]){
                    case "+":
                    solve=a+b;
                    break;

                    case "-":
                    solve=b-a;
                    break;

                    case "*":
                    solve=a*b;
                    break;

                    case "/":
                    solve=b/a;
                    break;
                }
                nums.Push(solve);
            }else{
                nums.Push(int.Parse(tokens[i]));
            }
        }
        return nums.Pop();
    }
}
