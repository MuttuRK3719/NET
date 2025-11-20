using System;

public class Polidrome
{
static bool isPolidrome(string st)
    {
        for (int i = 0; i < st.Length/2; i++)
        {
            if (st[i] != st[st.Length - 1 - i]) return false;
        }
        return true;
}
