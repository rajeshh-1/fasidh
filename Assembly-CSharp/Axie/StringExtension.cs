using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Axie
{
	// Token: 0x0200122C RID: 4652
	public static class StringExtension
	{
		// Token: 0x06008A08 RID: 35336 RVA: 0x00143878 File Offset: 0x00141A78
		public static string FormatGraphQL(this string self, params object[] paras)
		{
			string text = self;
			for (int i = 0; i < paras.Length; i++)
			{
				string text2 = "{" + i.ToString() + "}";
				if (text.Contains(text2))
				{
					text = text.Replace(text2, paras[i].ToString());
				}
			}
			return text;
		}

		// Token: 0x06008A09 RID: 35337 RVA: 0x001438C8 File Offset: 0x00141AC8
		public static string FormatV2(this string self, List<int> paras)
		{
			string text = self;
			for (int i = 0; i < paras.Count; i++)
			{
				string text2 = "{" + i.ToString() + "}";
				if (text.Contains(text2))
				{
					text = text.Replace(text2, paras[i].ToString());
				}
			}
			return text;
		}

		// Token: 0x06008A0A RID: 35338 RVA: 0x00143920 File Offset: 0x00141B20
		public static string ToBase64(this string regularString)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(regularString));
		}

		// Token: 0x06008A0B RID: 35339 RVA: 0x00143934 File Offset: 0x00141B34
		public static string FromBase64(this string base64string)
		{
			byte[] array = Convert.FromBase64String(base64string);
			return Encoding.UTF8.GetString(array, 0, array.Length);
		}

		// Token: 0x06008A0C RID: 35340 RVA: 0x00143958 File Offset: 0x00141B58
		public static string Capitalize(this string self)
		{
			if (string.IsNullOrEmpty(self))
			{
				return null;
			}
			return char.ToUpperInvariant(self[0]).ToString() + self.Substring(1);
		}

		// Token: 0x06008A0D RID: 35341 RVA: 0x00143990 File Offset: 0x00141B90
		public static string CamelCase(this string self)
		{
			if (string.IsNullOrEmpty(self))
			{
				return null;
			}
			return char.ToLowerInvariant(self[0]).ToString() + self.Substring(1);
		}

		// Token: 0x06008A0E RID: 35342 RVA: 0x001439C8 File Offset: 0x00141BC8
		public static string SnakeCase(this string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringExtension.SnakeCaseState snakeCaseState = StringExtension.SnakeCaseState.Start;
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == ' ')
				{
					if (snakeCaseState != StringExtension.SnakeCaseState.Start)
					{
						snakeCaseState = StringExtension.SnakeCaseState.NewWord;
					}
				}
				else if (char.IsUpper(s[i]) || char.IsNumber(s[i]))
				{
					switch (snakeCaseState)
					{
					case StringExtension.SnakeCaseState.Lower:
					case StringExtension.SnakeCaseState.NewWord:
						stringBuilder.Append('_');
						break;
					case StringExtension.SnakeCaseState.Upper:
					{
						bool flag = i + 1 < s.Length;
						if (i > 0 && flag)
						{
							char c = s[i + 1];
							if (!char.IsUpper(c) && c != '_')
							{
								stringBuilder.Append('_');
							}
						}
						break;
					}
					}
					char value = char.ToLower(s[i], CultureInfo.InvariantCulture);
					stringBuilder.Append(value);
					snakeCaseState = StringExtension.SnakeCaseState.Upper;
				}
				else if (s[i] == '_')
				{
					stringBuilder.Append('_');
					snakeCaseState = StringExtension.SnakeCaseState.Start;
				}
				else
				{
					if (snakeCaseState == StringExtension.SnakeCaseState.NewWord)
					{
						stringBuilder.Append('_');
					}
					stringBuilder.Append(s[i]);
					snakeCaseState = StringExtension.SnakeCaseState.Lower;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06008A0F RID: 35343 RVA: 0x00143AE8 File Offset: 0x00141CE8
		public static float VersionToFloat(this string self, float defaultValue)
		{
			string text = string.Empty;
			string[] array = self.Split('.', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				text += array[i].Trim();
				if (i == 0 && array.Length > 1)
				{
					text += ".";
				}
			}
			float result;
			if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x06008A10 RID: 35344 RVA: 0x00143B50 File Offset: 0x00141D50
		public static string NoCache(this string url)
		{
			if (url.Contains("?"))
			{
				return string.Format("{0}&v={1}", url, DateTime.UtcNow.ToFileTime());
			}
			return string.Format("{0}?v={1}", url, DateTime.UtcNow.ToFileTime());
		}

		// Token: 0x06008A11 RID: 35345 RVA: 0x00143BA5 File Offset: 0x00141DA5
		public static bool IsOk(this string str)
		{
			return !string.IsNullOrEmpty(str);
		}

		// Token: 0x06008A12 RID: 35346 RVA: 0x00143BB0 File Offset: 0x00141DB0
		public static bool IsNotOk(this string str)
		{
			return string.IsNullOrEmpty(str);
		}

		// Token: 0x06008A13 RID: 35347 RVA: 0x00143BB0 File Offset: 0x00141DB0
		public static bool IsNullOrEmpty(this string str)
		{
			return string.IsNullOrEmpty(str);
		}

		// Token: 0x06008A14 RID: 35348 RVA: 0x00143BB8 File Offset: 0x00141DB8
		public static bool isUuid(this string id)
		{
			Guid guid;
			return !string.IsNullOrEmpty(id) && Guid.TryParse(id, out guid);
		}

		// Token: 0x06008A15 RID: 35349 RVA: 0x00143BD8 File Offset: 0x00141DD8
		public static string RemoveRichTextDynamicTag(this string input, string tag)
		{
			for (;;)
			{
				int num = input.IndexOf("<" + tag + "=");
				if (num == -1)
				{
					break;
				}
				int num2 = input.Substring(num, input.Length - num).IndexOf('>');
				if (num2 > 0)
				{
					input = input.Remove(num, num2 + 1);
				}
			}
			input = StringExtension.RemoveRichTextTag(input, tag, false);
			return input;
		}

		// Token: 0x06008A16 RID: 35350 RVA: 0x00143C38 File Offset: 0x00141E38
		private static string RemoveRichTextTag(string input, string tag, bool isStart = true)
		{
			for (;;)
			{
				int num = input.IndexOf(isStart ? ("<" + tag + ">") : ("</" + tag + ">"));
				if (num == -1)
				{
					break;
				}
				input = input.Remove(num, 2 + tag.Length + (!isStart).GetHashCode());
			}
			if (isStart)
			{
				input = StringExtension.RemoveRichTextTag(input, tag, false);
			}
			return input;
		}

		// Token: 0x06008A17 RID: 35351 RVA: 0x00143CA3 File Offset: 0x00141EA3
		public static string TrimIfLongerThanMaxLength(this string text, int maxLength = 12)
		{
			if (text.Length > maxLength)
			{
				text = text.Substring(0, maxLength) + "...";
			}
			return text;
		}

		// Token: 0x06008A18 RID: 35352 RVA: 0x00143CC4 File Offset: 0x00141EC4
		public static string WithoutRichText(this string text)
		{
			if (text.IsNullOrEmpty())
			{
				return text;
			}
			string replacement = "";
			string pattern = "<.*?>";
			RegexOptions options = RegexOptions.Multiline;
			text = new Regex(pattern, options).Replace(text, replacement);
			return text;
		}

		// Token: 0x06008A19 RID: 35353 RVA: 0x00143CF8 File Offset: 0x00141EF8
		public static bool Contains(this string text, string value, StringComparison stringComparison)
		{
			return text.IndexOf(value, stringComparison) >= 0;
		}

		// Token: 0x06008A1A RID: 35354 RVA: 0x00143D08 File Offset: 0x00141F08
		[return: TupleElementNames(new string[]
		{
			"axieType",
			"id",
			"userID"
		})]
		public static ValueTuple<AxieType, long, string> UnpackId(this string packedId)
		{
			return BaseAxieData.UnpackId(packedId);
		}

		// Token: 0x06008A1B RID: 35355 RVA: 0x00143D10 File Offset: 0x00141F10
		public static bool IsAxieId(this string fighterId)
		{
			return fighterId.Split('_', StringSplitOptions.None).Length == 3;
		}

		// Token: 0x06008A1C RID: 35356 RVA: 0x00143D20 File Offset: 0x00141F20
		public static bool IsStarterAxieId(this string packedId)
		{
			return AxieTypeUtils.IsStarter(packedId.UnpackId().Item1);
		}

		// Token: 0x06008A1D RID: 35357 RVA: 0x00143D32 File Offset: 0x00141F32
		public static bool IsBlockchainAxieId(this string packedId)
		{
			return AxieTypeUtils.IsRonin(packedId.UnpackId().Item1);
		}

		// Token: 0x0200122D RID: 4653
		private enum SnakeCaseState
		{
			// Token: 0x0400414D RID: 16717
			Start,
			// Token: 0x0400414E RID: 16718
			Lower,
			// Token: 0x0400414F RID: 16719
			Upper,
			// Token: 0x04004150 RID: 16720
			NewWord
		}
	}
}
