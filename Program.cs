Console.WriteLine("Input a NUMBER");
int test = 0;
string? s = Console.ReadLine();
if (s == null)
{
    Console.WriteLine("No Input recieved");
    return;
}
try
{
    test = int.Parse(s);
}
catch (System.Exception)
{
    Console.WriteLine("Enter an actual number pls");
    return;
}
for (int i = 0; i < s.Length; i++)
{
    if (s[s.Length - i - 1] == '1')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" \""", "\n");
    }
    else if (s[s.Length - i - 1] == '2')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" /""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" \/""", "\n");
    }
    else if (s[s.Length - i - 1] == '3')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" /\""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""  /""", "\n");
    }
    else if (s[s.Length - i - 1] == '4')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" \""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\/\""", "\n");
    }
    else if (s[s.Length - i - 1] == '5')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\/\""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""  /""", "\n");
    }
    else if (s[s.Length - i - 1] == '6')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\/\""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" \/""", "\n");
    }
    else if (s[s.Length - i - 1] == '7')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""  \""", "\n");
    }
    else if (s[s.Length - i - 1] == '8')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\/\""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" \/""", "\n");
    }
    else if (s[s.Length - i - 1] == '9')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\/\""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""  /""", "\n");
    }
    else if (s[s.Length - i - 1] == '0')
    {
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""/\""");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine("""\ \""", "\n");
        for (int j = s.Length - i; j > 0; j--)
        {
            Console.Write("    ");
        }
        Console.WriteLine(""" \/""", "\n");
    }
}
Console.ReadLine();