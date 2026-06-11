using System;

namespace readonly_const;

class Program
{
    const double pi = 3.14;
    //const deyerler mutleq yaradildigi andaca deyer verilmelidir deyeri verilmeden deyiseni yaratmaq olmaz

    readonly string name;
    readonly int yas = 19;
    //readonly deyisenler ise constdan biraz ferqlidir readonly deyisenler de const kimi deyisile bilmir lakin bu deysienleri
    //hem yaradildigi anda deyer vermekle hemde deyer vermeden(yeni sonradan deyer vermekle yaratmaq olur)
    public Program(string Name)
    {
        name = Name;
    }
    public void DeyerCixart()
    {
        Console.WriteLine("Pi deyeri: " + pi);
        Console.WriteLine("Name deyeri: " + name);
    }

    static void Main(string[] args)
    {
        Program obj1 = new Program("Khayyam");
        obj1.DeyerCixart();
    }
}