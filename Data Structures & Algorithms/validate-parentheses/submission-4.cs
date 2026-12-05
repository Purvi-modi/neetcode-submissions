public class Solution {
    public bool IsValid(string s) {
        
        Stack<char> stack = new Stack<char>();
        Dictionary<char, char> map = new Dictionary<char,char>();

        map.Add(')','(');
        map.Add('}','{');
        map.Add(']','[');

        foreach(var ch in s){
            if(!map.ContainsKey(ch)){
                stack.Push(ch);
            }
            else{
                var brace = map[ch];
                //bool found = false;
                //while(!found){
                if(stack.Count==0 || stack.Pop()!=brace){
                    //found = true;
                    return false;
                }
                //}
            }
        }

        if(stack.Count()==0){
            return true;
        }

        return false;
    }
}
