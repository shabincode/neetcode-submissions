public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var dict = new Dictionary<int,int>();
        int[] sol = new int[2];
        for(int i=0;i<nums.Length;i++){
            int difference = target - nums[i];
            if(dict.ContainsValue(difference)){
                sol[0] = dict.FirstOrDefault(p => p.Value == difference).Key;
                sol[1] = i;
            }
           
            dict.Add(i,nums[i]);
        }
        return sol;
    }
}
