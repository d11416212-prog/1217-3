using System.Globalization;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 12, 5, 4, 2 };

            Console.WriteLine(LinearSearch(arr, 12));

            int target = 5;

            int left = 0;
            int right = nums.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (nums[mid] == target)
                {
                    return mid;
                }
                else if (nums[mid] > target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            