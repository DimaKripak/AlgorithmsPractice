var nums = new int[] { 2, 11, 15, 7 };
int target = 9;

var result = TwoIndicesToAddUp(nums, target);

for (int i = 0; i < result?.Length; i++)
{
    Console.Write(result[i]);
}

Console.ReadLine();

static int[] TwoIndicesToAddUp(int[] nums, int target)
{
    var numberWithIndex = new Dictionary<int, int>();

    for (int i = 0; i < nums.Length; i++)
    {
        var complement = target - nums[i];

        if (numberWithIndex.ContainsKey(complement))
        {
            return new int[] { numberWithIndex[complement], i };
        }
        if (!numberWithIndex.ContainsKey(nums[i]))
        {
            numberWithIndex[nums[i]] = i;
        }
    }

    return null;
}