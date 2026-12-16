public class Solution {
    public int MajorityElement(int[] nums) {
        Array.Sort(nums);
        int max = 1;
        int maxElement = nums[0];
        for (int i = 0; i < nums.Length - 1; i++) {
            if (nums[i] == nums[i + 1]) {
                max++;
            } else {
                if (max > nums.Length / 2) {
                    break;
                }
                else{
                    max = 1;
                }
            }
            maxElement = nums[i+1];
        }
        return maxElement;
    }
}