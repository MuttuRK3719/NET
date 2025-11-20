using System;

public class Anagram
{
bool checkIsAnagram(string s1,string s2)
    {
        int[] char1 = new int[128];
        int [] char2 = new int[128];
        if(s1.Length !=s2.Length) return false;
        for(int i = 0; i < s1.Length; i++)
        {
            char1[s1[i]]++;
            char2[s2[i]]++;
        }
        for(int i = 0; i < 128; i++)
        {
            if(char1[i] != char2[i]) return false;
        }
        return true;
    }
}
