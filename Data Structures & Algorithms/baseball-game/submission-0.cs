public class Solution {
    public int CalPoints(string[] operations) {
        Stack<int> num=new Stack<int>();
        int finalResult=0;
        foreach(string n in operations){
            if(n=="C"){
                num.Pop();
            }else if(n=="D"){
                int a=num.Pop();
                int result =a*2;
                num.Push(a);
                num.Push(result);
            }else if(n=="+"){
                int a=num.Pop();
                int b=num.Pop();
                int result=a+b;
                num.Push(b);
                num.Push(a);
                num.Push(result);
            }else{
                num.Push(int.Parse(n));
            }
        }
        foreach(int r in num){
            finalResult=r+finalResult;
        }
        return finalResult;
    }
}