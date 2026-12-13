// Bài 3: Tính giai thừa
int n = int.Parse(Console.ReadLine());

long f = 1;

for (int i = 1; i <= n; i++)
{
    f *= i;
}

Console.WriteLine(f);