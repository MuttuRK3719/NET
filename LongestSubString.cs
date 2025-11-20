using System;

public class LongestSubString
{
    static int LengthOfLongestSubstring(string s)
    {
        int[]lastIndex=new int[128];
        for(int i = 0i < 128; i++)
        {
            lastIndex[i] = -1;
        }
        int start = 0;
        int maxLen = 0;
        for (int i = 0; i < s.Length; i++) {
        char  current=s[i];
            if (lastIndex[current] >= start) start = lastIndex[current] + 1;
            lastIndex[current] = i;
            int windowSize = i - start + 1;
            if(windowSize > maxLen) maxLen = windowSize;
        }
        return maxLen;
    }
}