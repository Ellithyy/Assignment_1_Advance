using System;
using System.Collections.Generic;

public static class BubbleSorter
{
    public static void Sort<T>(IList<T> list)
    {
        var cmp = Comparer<T>.Default;
        int n = list.Count;
        while (n > 1)
        {
            int last = 0;
            for (int i = 1; i < n; i++)
            {
                if (cmp.Compare(list[i - 1], list[i]) > 0)
                {
                    var t = list[i - 1];
                    list[i - 1] = list[i];
                    list[i] = t;
                    last = i;
                }
            }
            if (last == 0) break;
            n = last;
        }
    }
}
