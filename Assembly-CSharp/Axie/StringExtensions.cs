using System;
using System.Globalization;

namespace Axie
{
	// Token: 0x02001215 RID: 4629
	public static class StringExtensions
	{
		// Token: 0x06008981 RID: 35201 RVA: 0x001411CC File Offset: 0x0013F3CC
		public static string ToRoman(this int input)
		{
			switch (input)
			{
			case 0:
				return "0";
			case 1:
				return "I";
			case 2:
				return "II";
			case 3:
				return "III";
			case 4:
				return "IV";
			case 5:
				return "V";
			case 6:
				return "VI";
			case 7:
				return "VII";
			case 8:
				return "VIII";
			case 9:
				return "IX";
			case 10:
				return "X";
			default:
				return string.Empty;
			}
		}

		// Token: 0x06008982 RID: 35202 RVA: 0x00141254 File Offset: 0x0013F454
		public static string ToTitleCase(this string input)
		{
			return StringExtensions.textInfo.ToTitleCase(input.ToLower());
		}

		// Token: 0x06008983 RID: 35203 RVA: 0x00141268 File Offset: 0x0013F468
		public static bool CustomEndsWith(this string a, string b)
		{
			int num = a.Length - 1;
			int num2 = b.Length - 1;
			while (num >= 0 && num2 >= 0 && a[num] == b[num2])
			{
				num--;
				num2--;
			}
			return num2 < 0;
		}

		// Token: 0x06008984 RID: 35204 RVA: 0x001412B0 File Offset: 0x0013F4B0
		public static bool CustomStartsWith(this string a, string b)
		{
			int length = a.Length;
			int length2 = b.Length;
			int num = 0;
			int num2 = 0;
			while (num < length && num2 < length2 && a[num] == b[num2])
			{
				num++;
				num2++;
			}
			return num2 == length2;
		}

		// Token: 0x06008985 RID: 35205 RVA: 0x001412F8 File Offset: 0x0013F4F8
		public static string ToSeprateNumber(this int number, string separator = " ")
		{
			NumberFormatInfo provider = new NumberFormatInfo
			{
				NumberGroupSeparator = separator
			};
			return number.ToString("N0", provider);
		}

		// Token: 0x04004133 RID: 16691
		private static readonly TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
	}
}
