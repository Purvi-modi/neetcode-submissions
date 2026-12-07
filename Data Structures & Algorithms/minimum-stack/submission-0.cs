public class MinStack {
    Stack<int> stack;
    int min = int.MaxValue;

    public MinStack() {
        stack =  new Stack<int>();
    }
    
    public void Push(int val) {
        stack.Push(val);
        if(val<min){
            min=val;
        }
    }
    
    public void Pop() {
        int val = stack.Pop();
        if(val==min){
            min=int.MaxValue;
            foreach(var s in stack){
                if(s<min){
                    min=s;
                }
            }
        }
    }
    
    public int Top() {
        return stack.Peek();
    }
    
    public int GetMin() {
        return min;
    }
}
