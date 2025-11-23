using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  AssignmentLINQ

{
    public class EqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            return sort(x) == sort(y);
        }

        public int GetHashCode([DisallowNull] string obj)
        {
            return sort(obj).GetHashCode();
        }

        string sort(string word)
        {
            var result = word.ToCharArray();
            Array.Sort(result);

            return new string(result);
        }
    }
}
