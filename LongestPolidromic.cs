using System;

public class LongestPolidromics
{
string LongestPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length == 1)
            return s;
        int start = 0;
        int maxLength = 1;
        for(int i=start; i<s.Length; i++)
        {
            ExpandFromCenter(s, i, i, start, maxLength);
            ExpandFromCenter(s, i, i+1, start, maxLength);
        }

    }
  static void ExpandFromCenter(string s, int left, int right, ref int start, ref int maxLength)
    {
        while (left >= 0 && right < s.Length && s[left] == s[right])
        {
            int currLength=right-left+1;
            if (currLength > maxLength)
            {
                start = left;
                maxLength = currLength;
            }
            left--;
            right++;
    }
