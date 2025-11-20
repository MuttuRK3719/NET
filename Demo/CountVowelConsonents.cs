using System;

public class CountVowelConsonents
{
    int[] CountVowelConsonents1(string st)
    {
        int vc = 0, cc = 0;
        st=st.ToLower();
        for(int i = 0; i < st.Length; i++)
        {
            char curr=st[i];
            if(curr=='a'|| curr == 'e' || curr == 'i' || curr == 'o' || curr == 'u')
            {
                vc++;
            }
            if (curr != 'a' && curr == 'e' && curr != 'i' && curr != 'o' && curr != 'u') cc++;
        }
        return new int[] { vc, cc };
    }
}
