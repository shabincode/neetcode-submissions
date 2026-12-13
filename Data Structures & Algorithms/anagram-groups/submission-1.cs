public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var dictCount = new Dictionary<string, List<string>>();
        for(int i=0;i<strs.Length;i++){
            var alphabetCount = new int[26];
            for(int j=0;j<strs[i].Length;j++){
                int charIndex = strs[i][j] - 'a';
                alphabetCount[charIndex]+=1;
            }
            StringBuilder dictKey = new StringBuilder();
            for(int k=0;k<alphabetCount.Length;k++){
                dictKey.Append(alphabetCount[k].ToString()+'#');
            }
            string dictKeyFinal = dictKey.ToString();
            if(dictCount.ContainsKey(dictKeyFinal)){
                dictCount[dictKeyFinal].Add(strs[i]);
            }
            else{
                dictCount.Add(dictKeyFinal,new List<string>{strs[i]});
            }
        }
        var result = new List<List<string>>();
        foreach(var kvp in dictCount){
            result.Add(kvp.Value);
        }
        return result;
    }
}
