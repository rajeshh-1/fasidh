using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Axie
{
	// Token: 0x020010A0 RID: 4256
	public static class ITooltipExtension
	{
		// Token: 0x060082C7 RID: 33479 RVA: 0x0012B95E File Offset: 0x00129B5E
		private static bool isValidTag(string s)
		{
			return !s.Contains("=") && !ITooltipExtension.ignoreTags.Contains(s);
		}

		// Token: 0x060082C8 RID: 33480 RVA: 0x0012B980 File Offset: 0x00129B80
		public static void PreprocessTooltip(this ITooltip self)
		{
			self.refCards = new List<string>();
			self.refTooltips = new List<string>();
			self.refStatuses = new List<string>();
			if (self.description.IsOk())
			{
				self.refCards = ITooltipExtension.GetRefCards(self.description).Distinct<string>().ToList<string>();
				self.refTooltips = ITooltipExtension.GetRefTooltips(self.description).Distinct<string>().ToList<string>();
				self.refStatuses = ITooltipExtension.GetRefStatuses(self.description).Distinct<string>().ToList<string>();
			}
			self.description2L = ITooltipExtension.GetFormatted2L(self.description, self.description2LRaw);
		}

		// Token: 0x060082C9 RID: 33481 RVA: 0x0012BA24 File Offset: 0x00129C24
		public static string GetFormatted2L(string english, string raw2L)
		{
			List<string> list = null;
			if (english.IsOk())
			{
				list = ITooltipExtension.GetRefStatuses(english);
			}
			if (list == null)
			{
				list = new List<string>();
			}
			if (!raw2L.IsOk())
			{
				return raw2L;
			}
			string input = raw2L.FormatSpecialTag('<', '>', "<color=#ffdd00><b>", "</b></color>", null);
			return input.FormatSpecialTag('[', ']', "<color=#ffdd00><b>", "</b></color>", null);
		}

		// Token: 0x060082CA RID: 33482 RVA: 0x0012BA84 File Offset: 0x00129C84
		public static List<string> GetRefCards(string str)
		{
			List<string> list = new List<string>();
			foreach (object obj in Regex.Matches(str, "\\[([^\\[\\]]*?)\\]", RegexOptions.IgnoreCase))
			{
				Match match = (Match)obj;
				list.Add(match.Value.Replace("[", "").Replace("]", ""));
			}
			return list;
		}

		// Token: 0x060082CB RID: 33483 RVA: 0x0012BB10 File Offset: 0x00129D10
		public static List<string> GetRefTooltips(string str)
		{
			List<string> list = new List<string>();
			foreach (object obj in Regex.Matches(str, "\\<([^\\<\\>]*?)\\>", RegexOptions.IgnoreCase))
			{
				Match match = (Match)obj;
				if (ITooltipExtension.isValidTag(match.Value.Replace("<", "").Replace(">", "")))
				{
					list.Add(match.Value.Replace("<", "").Replace(">", ""));
				}
			}
			return list;
		}

		// Token: 0x060082CC RID: 33484 RVA: 0x0012BBC4 File Offset: 0x00129DC4
		public static List<string> GetRefStatuses(string str)
		{
			List<string> list = new List<string>();
			foreach (object obj in Regex.Matches(str, "\\{([^\\{\\}]*?)\\}", RegexOptions.IgnoreCase))
			{
				Match match = (Match)obj;
				list.Add(match.Value.Replace("{", "").Replace("}", ""));
			}
			return list;
		}

		// Token: 0x060082CD RID: 33485 RVA: 0x0012BC50 File Offset: 0x00129E50
		private static string FormatSpecialTag(this string input, char leftBrace, char rightBrace, string leftText, string rightText, IReadOnlyList<string> prefixs = null)
		{
			string pattern = string.Format("\\{0}([^\\{1}\\{2}]*?)\\{3}", new object[]
			{
				leftBrace,
				leftBrace,
				rightBrace,
				rightBrace
			});
			MatchCollection matchCollection = Regex.Matches(input, pattern);
			int num = 0;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				if (ITooltipExtension.isValidTag(match.Groups[1].Value))
				{
					string str = (prefixs != null && prefixs.Count > num) ? prefixs[num] : null;
					input = input.Replace(match.Groups[0].Value, str + leftText + match.Groups[1].Value + rightText);
					num++;
				}
			}
			return input;
		}

		// Token: 0x04003C0D RID: 15373
		private static readonly List<string> ignoreTags = new List<string>
		{
			"b",
			"/b",
			"s",
			"/s",
			"u",
			"/u",
			"sub",
			"/sub",
			"sup",
			"/sup",
			"size=",
			"/size",
			"sprite name=",
			"color=",
			"/color",
			"align=",
			"/align",
			"indent=",
			"/indent",
			"lowercase",
			"/lowercase",
			"uppercase",
			"/uppercase"
		};
	}
}
