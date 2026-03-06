void Simple(int n)
{
    string chis = "";
    int cif = 0;
    while (n%10 != 0)
    { 
        cif = n % 10;
        n /= 10;
        chis += cif;
    }
    Console.WriteLine(chis);
}

Console.Write("Введите число:");
int n = int.Parse(Console.ReadLine()!);
SimpleDelegate del = Simple;
del(n);
delegate void SimpleDelegate(int n);
