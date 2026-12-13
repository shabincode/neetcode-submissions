public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var dict = new Dictionary<string,List<string>>();
        for(int i=0;i<strs.Length;i++){
            char[] chars = strs[i].ToCharArray();
            Array.Sort(chars);
            string sorted = new string(chars);

            if(!dict.ContainsKey(sorted)){
                dict.Add(sorted,new List<string>{strs[i]});
            }
            else{
                dict[sorted].Add(strs[i]);
            }
        }
        var result = new List<List<string>>();
        foreach(var kvp in dict){
            result.Add(kvp.Value);
        }
        return result;
    }
}
