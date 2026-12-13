// Bài 4: Kiểm tra số nguyên tố
int n = int.Parse(Console.ReadLine());

bool p = n >= 2;

for (int i = 2; i <= Math.Sqrt(n); i++)
{
    if (n % i == 0)
    {
        p = false;
        break;
    }
}

Console.WriteLine(p);