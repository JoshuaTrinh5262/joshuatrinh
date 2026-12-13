// Bài 5: Đảo ngược số
int n = int.Parse(Console.ReadLine());

int r = 0;

while (n > 0)
{
    r = r * 10 + n % 10;
    n /= 10;
}

Console.WriteLine(r);