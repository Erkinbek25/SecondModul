namespace modul_2_dars_9;

public static class Extentions
{
    public static string GetCountOfCat( this string s)
    {
        int count = 0;
        for ( int i =0; i < s.Length - 2; i++)
        {
            if (s.Substring(i, 3) == "cat")
            {
                count++;
            }
        }

        return count.ToString();
    }

    public static int GetSumOfFromOne(this int num)
    {
        int sum = 0;
        for ( int i = 0; i <= num; i++)
        {
            sum += i;

        }
        return sum;
    }

    public static (char, char , int, string, string) GetInfo(this string s)
    {
        return (s[0], s[s.Length -1 ], s.Length, s.Substring(0, 3), s.Substring(s.Length - 3, 3));
    }
}
