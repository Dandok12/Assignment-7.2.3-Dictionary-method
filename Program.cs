//assignment 7.2.3 (Dictionary method)
using System;
using System.Collections.Generic;
using System.ComponentModel;

class assignment733dictionary
{
    static void Main()
    {
        Console.WriteLine("Enter string: ");
        string s = Console.ReadLine();
        Console.WriteLine("Enter second string: ");
        string t = Console.ReadLine();

        bool result = Anagramchecker(s, t);
        Console.WriteLine("result: " + result);
    }
    static bool Anagramchecker (string s, string t)
    {
        if (s.Length ! = t.Length) return false;

        Dictionary<char, int> count = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (count.ContainsKey(c))
                count[c]++;
            else 
                count[c] = 1;
        }

        foreach (char c in t)
        {
            if (!count.ContainsKey(c))
                return false;

            count[c]--;
            return false;
        }

        foreach (var vp in count)
        {
            if (vp.Value != 0)
            {
                return false;
            }
            return true;
        }

    }
}