public class Solution {
    public int MajorityElement(int[] nums) {
        var dict = new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++){
            if(dict.ContainsKey(nums[i])){
                dict[nums[i]]+=1;
                if(dict[nums[i]] > nums.Length/2){
                    return nums[i];
                }
            }else{
                dict.Add(nums[i],1);
            }
        }
        return nums[0];
    }
}