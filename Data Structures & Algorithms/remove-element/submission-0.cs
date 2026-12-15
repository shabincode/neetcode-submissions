public class Solution {
    public int RemoveElement(int[] nums, int val) {
        var reqList = new List<int>();
        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] != val) {
                reqList.Add(nums[i]);
            }
        }
        int k = reqList.Count;
        for (int i = 0; i < nums.Length; i++) {
            if (i < reqList.Count) {
                nums[i] = reqList[i];
            } else {
                nums[i] = -1;
            }
        }
        return k;
    }
}