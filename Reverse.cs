using System;

public class Reverse
{
	static string reverseString(string s)
	{
		string temp = "";
		for (int i = 0; i < s.Length; i++)
		{
			temp += s[i];
		}
		return temp;
	}
}
