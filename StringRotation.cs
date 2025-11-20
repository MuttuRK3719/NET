using System;

public class StringRotation
{
    bool checkStringRotation(string st,string st2)
    {
        st2 = st2 + st2;
        if (st2.Contains(st)) return true;
        return false;
    }
}
