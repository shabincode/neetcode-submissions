public class Solution {
    public bool IsAnagram(string s, string t) {
       var dict =new Dictionary<char,int>();
       bool allZero = true;
       for(int i=0;i<s.Length;i++){
        if(dict.ContainsKey(s[i])){
            dict[s[i]] +=1;
        }
        else{
            dict.Add(s[i],1);
        }
       }
       for(int i=0; i<t.Length;i++){
        if(dict.ContainsKey(t[i])){
            dict[t[i]]-=1;
        }
        else{
            return false;
        }
       }
        foreach(int v in dict.Values){
            if(v!=0){
                allZero = false;
                break;
            }
        }
       if(!allZero){
        return false;
       }
       return true;
    }
}
