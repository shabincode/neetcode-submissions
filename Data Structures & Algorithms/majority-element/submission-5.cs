public class Solution {
    public int MajorityElement(int[] nums) {
        var dict = new Dictionary<int,int>();
        foreach (int num in nums) {
            dict[num] = dict.GetValueOrDefault(num) + 1;
            if (dict[num] > nums.Length / 2) {
                return num;
            }
        }
        return -1; // unreachable, the problem guarantees a majority
    }
}