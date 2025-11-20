using System;

public class StringCompressionEx
{
    string compressString(string str)
    {
        string st = "";
        int count = 1;
        for (int i = 0; i < str.Length-1; i++)
        {
            if (str[i] != str[i + 1])
            {
                st = st + count;
                count = 1;
            }
            else count++;
        }
        return st;
}
