public class Solution {
    public int MajorityElement(int[] nums) {
        var dict = new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++){
            if(dict.ContainsKey(nums[i])){
                dict[nums[i]]+=1;
            }else{
                dict.Add(nums[i],1);
            }
        }
        foreach(var kvp in dict){
            if(kvp.Value > nums.Length/2){
                return kvp.Key;
            }
        }
        return nums[0];
    }
}