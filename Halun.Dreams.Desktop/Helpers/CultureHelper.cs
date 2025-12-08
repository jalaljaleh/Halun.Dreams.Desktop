using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Linq;

namespace Halun.Dreams.Desktop
{
    public class CultureHelper
    {

        public static bool IsRtlText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;

            foreach (var ch in text)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);

                if ((ch >= '\u0600' && ch <= '\u06FF') || // Arabic
                    (ch >= '\u0750' && ch <= '\u077F') || // Arabic Supplement
                    (ch >= '\u08A0' && ch <= '\u08FF') || // Arabic Extended-A
                    (ch >= '\u0590' && ch <= '\u05FF'))   // Hebrew
                {
                    return true;
                }


                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || char.IsDigit(ch))
                {
                    return false;
                }
            }

            return false;
        }
    }



}
