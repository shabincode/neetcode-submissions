public class Solution {
    public int[] GetConcatenation(int[] nums) => nums.Concat(nums).ToArray();
}