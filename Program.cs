int[] numbers = [1, 2, 3, 4, 5];
int[] numbers2 = new int[5] { 1, 2, 3, 4, 5 };
numbers[0] = 32;
Console.WriteLine(numbers.Length);
Console.WriteLine(numbers[1]);
Console.WriteLine(numbers[numbers.Length - 1]);
Console.WriteLine(numbers[numbers.Length - 2]);
Console.WriteLine(numbers[numbers.Length - 3]);
Console.WriteLine(numbers[^1]);
Console.WriteLine(numbers[^2]);
Console.WriteLine(numbers[^3]);
foreach (var i in numbers)
{
    Console.WriteLine(i);
}

for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = numbers[i] * 2;
    Console.WriteLine(numbers[i]);
}

int i3 = 0;
while (i3 < numbers.Length)
{
    Console.WriteLine(numbers[i3]);
    i3++;
}

int[,] nums2 = { { 0, 1, 2 }, { 3, 4, 5 } };

dynamic[] text = [1, 2, 3, 4, 5, "Anton", 'v'];
object[] text2 = [1, 2, 3, 4, 5, "Anton", 'v'];

List<string> people = ["Denis", "Anton", "Vlad"];
List<string> people2 = new List<string> { "Denis", "Anton" };

foreach (var i in people)
{
    Console.WriteLine(i);
}
people.Add("Bogdan");
people.Add("Bogdan");
people.Add("Bogdan");
people.Remove("Bogdan");
people.RemoveAt(1);
people.Insert(0, "Zhenya");
foreach (var i in people)
{
    Console.WriteLine(i);
}



//Шаг 6. Задачи с массивами
//Задача поиска количества положительных чисел в массиве
// 1. Через foreach
int[] numbers3 = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
int result = 0;
foreach (int number in numbers3)
{
    if (number > 0)
        result++;
}
Console.WriteLine($"Число элементов больше нуля: {result}");
// 2. Через for
int[] numbers4 = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
int result1 = 0;
for (int i = 0; i < numbers4.Length; i++)
{
    if (numbers4[i] > 0)
        result1++;
}
Console.WriteLine($"Число элементов больше нуля: {result1}");
// 3. Через while
int[] numbers5 = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
int result2 = 0;
int p = 0;
while (p < numbers5.Length)
{
    if (numbers5[p] > 0)
        result2++;
    p++;
}
Console.WriteLine($"Число элементов больше нуля: {result2}");

//Задача с инверсией массивов
int[] numbers6 = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
int n = numbers6.Length;
int k = n / 2;
int temp;
for (int i = 0; i < k; i++)
{
    temp = numbers6[i];
    numbers6[i] = numbers6[n - i - 1];
    numbers6[n - i - 1] = temp;
}
foreach (int i in numbers6)
{
    Console.Write($"{i} \t");
}
Console.WriteLine();

//Программа сортировки массивов
int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
int temp1;
for (int i = 0; i < nums.Length - 1; i++)
{
    for (int j = i + 1; j < nums.Length; j++)
    {
        if (nums[i] > nums[j])
        {
            temp1 = nums[i];
            nums[i] = nums[j];
            nums[j] = temp1;
        }
    }
}
Console.WriteLine("Вывод отсортированнного массива");
for (int i = 0; i < nums.Length; i++)
{
    Console.WriteLine(nums[i]);
}