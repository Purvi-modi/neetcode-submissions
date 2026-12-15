public class TrieNode {
    public TrieNode[] children = new TrieNode[26];
    public bool endOfWord = false;
}

public class PrefixTree {

    private TrieNode root;

    public PrefixTree() {
        root = new TrieNode();
    }
    
    public void Insert(string word) {
        TrieNode curr = root;
        foreach(char ch in word){
            int i = ch - 'a';
            if(curr.children[i]== null){
                curr.children[i]=new TrieNode();
            }
            curr = curr.children[i];
        }
        curr.endOfWord = true;
    }
    
    public bool Search(string word) {
        TrieNode curr = root;
        foreach(char ch in word){
            int i = ch - 'a';
            if(curr.children[i]== null){
                return false;
            }
            curr = curr.children[i];
        }
        if(curr.endOfWord){
            return true;
        }
        return false;
    }
    
    public bool StartsWith(string prefix) {
        TrieNode curr = root;
        foreach(char ch in prefix){
            int i = ch - 'a';
            //Console.WriteLine("i");
            if(curr.children[i]== null){
                return false;
            }
            curr = curr.children[i];
        }

        return true;
    }
}
