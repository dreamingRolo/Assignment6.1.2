/* Given an integer array nums, move all 0's to the end of it while maintaining
 * the relative order of the non-zero elements.
Note that you must do this in-place without making a copy of the array.
Example 1:
Input: nums = [0,1,0,3,12]
Output: [1,3,12,0,0]
Example 2:
Input: nums = [0]
Output: [0] */

class Program
{
    static void MoveZeros(int[] nums)
    {
        if (nums == null || nums.Length <= 0)
            return;

        int nonZeroPosition = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                nums[nonZeroPosition] = nums[i];
                nonZeroPosition++;
            }
        }

        while (nonZeroPosition < nums.Length)
        {
            nums[nonZeroPosition] = 0;
            nonZeroPosition++;
        }
    }
/*
    static void PushZerosToEnd(int[] nums)
    {
        int count = 0;

        for (int i = 0; nums.Length > 0; i++)
        {
            if (nums[i] != 0)
            {
                int temp = nums[i];
                nums[i] = nums[count];
                nums[count] = temp;
                count++;
            }
        }
    }
*/
    static void Main(string[] args)
    {
            int[] nums1 = { 0, 1, 0, 3, 12 };

            Console.WriteLine("Example 1:");
            MoveZeros(nums1);
            Console.WriteLine("Output: " + string.Join(",", nums1));

            Console.WriteLine("Example 1:");
            PushZerosToEnd(nums1);
            Console.WriteLine("Output: " + string.Join(",", nums1));

            int[] nums2 = { 0 };

            Console.WriteLine("Example 2:");
            MoveZeros(nums2);
            Console.WriteLine("Output: " + string.Join(",", nums2));
    }
    
}
