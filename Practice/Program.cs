
Console.WriteLine($"(2 + 3) / 2 is: {(2 + 3) / 2}");
Console.WriteLine($"(2 + 3) / 2 is: {(3 + 3) / 2}");


Console.ReadLine();

// Algorythm complexity O(log(n + m))
//where n and m length of arrays
static double FindMedianSortedArrays(int[] nums1, int[] nums2)
{
    // Find the least array
    if(nums1.Length > nums2.Length)
    {
        var temp = nums1;
        nums1 = nums2;
        nums2 = temp;
    }

    int m = nums1.Length, n = nums2.Length;

    // The binary search borders
    int leftBinarySearchBorder = 0, rightBinarySearchBorder = m;

    // The length of the half of a merge of two arrays
    int halfLength = (m + n + 1) / 2;

    // Binary search loop
    while (leftBinarySearchBorder <= rightBinarySearchBorder)
    {
        //////////////////////////////////////////////////////////////////
        /// Мы выбираем, сколько элементов i взять из nums1.
        /// Остаток(j) берём из nums2, чтобы левая часть имела ровно halfLen элементов.
        /// 
        // Count of nums1 elements in the left part
        int i = (leftBinarySearchBorder + rightBinarySearchBorder) / 2;
        ///
        // Count of nums2 elements in the left part
        int j = halfLength - i;
        //////////////////////////////////////////////////////////////////

        // Check if it needs to move the binary search borders
        // Если последний элемент левой части из nums2 больше первого элемента
        // правой части из nums1, значит мы взяли слишком мало из nums1 → i увеличиваем.
        if (i < m && nums2[j - 1] > nums1[i])
        {
            // i слишком маленькое, увеличиваем
            leftBinarySearchBorder = i + 1;
        }
        // Если последний элемент левой части из nums1 больше первого элемента правой
        // части из nums2, значит мы взяли слишком много из nums1 → i уменьшаем.
        else if (i > 0 && nums1[i - 1] > nums2[j])
        {
            // i слишком большое, уменьшаем
            rightBinarySearchBorder = i - 1;
        }

        // Нашли правильное разделение
        else
        {
            // Находим максимальный элемент слева
            // maxOfLeft — последний элемент левой половины объединённого массива.
            int maxOfLeft;

            // Если i==0 — значит вся левая часть берётся из nums2.
            if (i == 0)
                maxOfLeft = nums2[j - 1];
            // Если j==0 — значит вся левая часть берётся из nums1.
            else if (j == 0)
                maxOfLeft = nums1[i - 1];
            // Иначе — берём максимум из концов обеих левых частей.
            else
                maxOfLeft = Math.Max(nums1[i - 1], nums2[j - 1]);


            // Если общая длина нечётная
            // При нечётном количестве элементов медиана
            // — просто серединный элемент, который мы уже нашли.
            if ((m + n) % 2 == 1)
                return maxOfLeft;

            // В противном случае общая длина чётная

            // minOfRight — первый элемент правой половины объединённого массива.
            int minOfRight;
            // Если i == m — значит все элементы правой части идут из nums2.
            if (i == m)
                minOfRight = nums2[j];
            // Если j == n — значит все элементы правой части идут из nums1
            else if (j == n)
                minOfRight = nums1[i];
            // Иначе берём минимум из двух первых элементов правых частей.
            else
                minOfRight = Math.Min(nums1[i], nums2[j]);

            // Медиана при чётной длине — среднее maxOfLeft и minOfRight.
            return (maxOfLeft + minOfRight) / 2.0;


        }
    }


    throw new Exception();
}