using System;
using System.Collections.Generic;
using System.Text;

namespace algorithms
{
    internal static class SubStringSearch
    {
        // Boyer–Moore–Horspool
        public static List<int> BoyerMooreHorspool(string str, string substr)
        {
            ArgumentException.ThrowIfNullOrEmpty(str);
            ArgumentException.ThrowIfNullOrEmpty(substr);
            List<int> output = new();
            if (str.Length < substr.Length) return output;

            var symbolMove = GetSymbolMoveDict(substr);

            int strAlignIndex = substr.Length - 1;
            int strCompareIndex;
            int substrCompareIndex;
            while (strAlignIndex < str.Length)
            {
                strCompareIndex = strAlignIndex;
                substrCompareIndex = substr.Length - 1;
                while (substrCompareIndex >= 0 && substr[substrCompareIndex] == str[strCompareIndex])
                {
                    strCompareIndex--;
                    substrCompareIndex--;
                }

                if (substrCompareIndex < 0)
                {
                    output.Add(strCompareIndex + 1);
                }
                strAlignIndex += symbolMove.TryGetValue(str[strAlignIndex], out var lastID) ? lastID : substr.Length;

            }
            return output;
        }

        private static Dictionary<char, int> GetSymbolMoveDict(string substr)
        {
            Dictionary<char, int> output = new();
            for (int i = 0; i < substr.Length - 1; i++)
            {
                output[substr[i]] = substr.Length - i - 1;
            }
            return output;
        }


        // Boyer–Moore
        public static List<int> BoyerMoore(string str, string substr, bool usePosfixRule = true)
        {
            ArgumentException.ThrowIfNullOrEmpty(str);
            ArgumentException.ThrowIfNullOrEmpty(substr);

            List<int> output = new();
            if (str.Length < substr.Length) return output;

            var symbolMove = GetSymbolDict(substr);
            var suffixMove = usePosfixRule ? MyGetsuffixDict(substr) : null;
            var fullMatchMove = GetFullMatchShift(substr);



            int strAlignIndex = substr.Length - 1;
            int strCompareIndex;
            int substrCompareIndex;
            while (strAlignIndex < str.Length)
            {
                strCompareIndex = strAlignIndex;
                substrCompareIndex = substr.Length - 1;

                while (substrCompareIndex >= 0 && str[strCompareIndex] == substr[substrCompareIndex])
                {
                    strCompareIndex--;
                    substrCompareIndex--;
                }
                if (substrCompareIndex < 0)
                {
                    output.Add(strCompareIndex + 1);
                    strAlignIndex += fullMatchMove;
                }
                else
                {
                    strAlignIndex += Math.Max(symbolMove.TryGetValue(str[strCompareIndex], out var lastId) ? Math.Max(1, substrCompareIndex - lastId) : substrCompareIndex + 1,
                                             (suffixMove is null) ? 0 :
                                                            (suffixMove[substrCompareIndex]));
                }

            }

            return output;
        }
        private static Dictionary<char, int> GetSymbolDict(string substr)
        {
            Dictionary<char, int> output = new();
            for (int i = 0; i < substr.Length; i++)
                output[substr[i]] = i;
            return output;
        }
        private static int[] MyGetsuffixDict(string substr)
        {
            ReadOnlySpan<char> span = substr.AsSpan();
            int[] output = new int[span.Length];

            for (int missmatchId = span.Length - 2; missmatchId >= 0; missmatchId--)
            {
                var suffix = span.Slice(missmatchId + 1, span.Length - 1 - missmatchId);
                bool flagFound = false;

                for (int j = span.Length - suffix.Length - 1; j >= 0; j--)
                {
                    if (span.Slice(j, suffix.Length).SequenceEqual(suffix) && (j == 0 || substr[missmatchId] != substr[j - 1]))
                    {
                        output[missmatchId] = span.Length - suffix.Length - j;
                        flagFound = true;
                        break;
                    }
                }

                if (!flagFound)
                {
                    output[missmatchId] = span.Length;
                    for (int prefixLen = suffix.Length - 1; prefixLen > 0; prefixLen--)
                    {
                        if (span.Slice(0, prefixLen).SequenceEqual(suffix.Slice(suffix.Length - prefixLen)))
                        {
                            output[missmatchId] = span.Length - prefixLen;
                            break;
                        }
                    }
                }
            }
            return output;
        }
        private static int GetFullMatchShift(string substr)
        {
            ReadOnlySpan<char> span = substr.AsSpan();
            for (int prefixLen = span.Length - 1; prefixLen >= 1; prefixLen--)
            {
                if (span.Slice(0, prefixLen).SequenceEqual(span.Slice(span.Length - prefixLen)))
                    return span.Length - prefixLen;
            }
            return substr.Length;
        }
    }
}
