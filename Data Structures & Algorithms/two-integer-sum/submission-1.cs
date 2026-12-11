public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var dict = new Dictionary<int,int>();
        int[] sol = new int[2];
        for(int i=0;i<nums.Length;i++){
            if(dict.ContainsKey(target-nums[i])){
                sol[0]=dict[target-nums[i]];
                sol[1]=i;
            }
            dict[nums[i]]=i;
        }
        return sol;
    }
}
