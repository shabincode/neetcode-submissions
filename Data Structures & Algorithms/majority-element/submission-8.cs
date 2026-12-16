public class Solution {
    public int MajorityElement(int[] nums) {
        int candidate = 0;
        int count = 0;
        for (int i = 0; i < nums.Length; i++) {
            if (i == 0) {
                candidate = nums[i];
                count++;
            } else if (nums[i] == candidate) {
                count++;
            } else {
                if (count > 0) {
                    count--;
                } else {
                    candidate = nums[i];
                    count = 1;
                }
            }
        }
        return candidate;
    }
}