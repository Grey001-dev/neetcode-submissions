public class BrowserHistory {
    Stack<string> current;
    Stack<string> front;
    public BrowserHistory(string homepage) {
        current=new Stack<string>();
        current.Push(homepage);
        front=new Stack<string>();
    }
    
    public void Visit(string url) {
        front=new Stack<string>();
        current.Push(url);
    }
    
    public string Back(int steps) {
        if(current.Count>steps){
            for(int i=0;i<steps;i++){
                front.Push(current.Pop());
            }
        }else{
            int track=current.Count-1;
            for(int i=0;i<track;i++){
                front.Push(current.Pop());
            }
        }
        return current.Peek();
    }
    
    public string Forward(int steps) {
        if(front.Count>steps){
            for(int i=0;i<steps;i++){
                current.Push(front.Pop());
            }
        }else{
            int track=front.Count;
            for(int i=0;i<track;i++){
                current.Push(front.Pop());
            }
        }
        return current.Peek();
    }
}

/**
 * Your BrowserHistory object will be instantiated and called as such:
 * BrowserHistory obj = new BrowserHistory(homepage);
 * obj.Visit(url);
 * string param_2 = obj.Back(steps);
 * string param_3 = obj.Forward(steps);
 */