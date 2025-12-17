using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200121C RID: 4636
	public static class ExtensionUtils
	{
		// Token: 0x060089BE RID: 35262 RVA: 0x001425E8 File Offset: 0x001407E8
		public static string FormatTime(this TimeSpan timeSpan)
		{
			int num = (int)timeSpan.TotalSeconds;
			int num2 = num / 60 / 60;
			int num3 = num - num2 * 60 * 60;
			int num4 = num3 / 60;
			int num5 = num3 - num4 * 60;
			return string.Format("{0:00}:{1:00}:{2:00}", num2, num4, num5);
		}

		// Token: 0x060089BF RID: 35263 RVA: 0x00142634 File Offset: 0x00140834
		public static string FormatTimeFromSeconds(this long seconds)
		{
			long num = seconds / 60L / 60L;
			long num2 = seconds - num * 60L * 60L;
			long num3 = num2 / 60L;
			long num4 = num2 - num3 * 60L;
			return string.Format("{0:00}:{1:00}:{2:00}", num, num3, num4);
		}

		// Token: 0x060089C0 RID: 35264 RVA: 0x00142680 File Offset: 0x00140880
		public static string GetShortTimeFormat(this int seconds)
		{
			string text = "";
			int num = seconds / 86400;
			if (num > 0)
			{
				text += string.Format("{0}d ", num);
				int num2 = seconds - num * 86400;
			}
			else
			{
				int num3 = seconds / 3600;
				if (num3 > 0)
				{
					text += string.Format("{0}h ", num3);
					int num2 = seconds - num3 * 3600;
				}
				else
				{
					int num4 = seconds / 60;
					if (num4 > 0)
					{
						text += string.Format("{0}m ", num4);
						int num2 = seconds - num4 * 60;
					}
					else
					{
						text += string.Format("{0}s", seconds);
					}
				}
			}
			return text;
		}

		// Token: 0x060089C1 RID: 35265 RVA: 0x00142738 File Offset: 0x00140938
		public static string GetLocalizedTimeAgo(this int seconds)
		{
			int num = seconds;
			int num2 = num / 86400;
			if (num2 > 1)
			{
				return I2L.number_days_ago.Replace("{number}", num2.ToString());
			}
			if (num2 == 1)
			{
				return I2L.one_day_ago;
			}
			int num3 = num / 3600;
			if (num3 > 1)
			{
				return I2L.number_hours_ago.Replace("{number}", num3.ToString());
			}
			if (num3 == 1)
			{
				return I2L.one_hour_ago;
			}
			int num4 = num / 60;
			if (num4 > 1)
			{
				return I2L.number_minutes_ago.Replace("{number}", num4.ToString());
			}
			if (num4 == 1)
			{
				return I2L.one_minute_ago;
			}
			if (num > 1)
			{
				return I2L.number_seconds_ago.Replace("{number}", num.ToString());
			}
			return I2L.one_second_ago;
		}

		// Token: 0x060089C2 RID: 35266 RVA: 0x001427EC File Offset: 0x001409EC
		public static string GetDetailTimeFormat(this int seconds, bool haveSpace = true)
		{
			string str = "";
			string text = "";
			if (haveSpace)
			{
				text += " ";
			}
			int num = seconds;
			int num2 = num / 86400;
			if (num2 > 0)
			{
				str = str + string.Format("{0}d ", num2) + text;
				num -= num2 * 86400;
			}
			int num3 = num / 3600;
			if (num3 > 0)
			{
				str = str + string.Format("{0:D2}h ", num3) + text;
				num -= num3 * 3600;
			}
			int num4 = num / 60;
			if (num4 > 0)
			{
				str = str + string.Format("{0:D2}m ", num4) + text;
				num -= num4 * 60;
			}
			return str + string.Format("{0:D2}s", num);
		}

		// Token: 0x060089C3 RID: 35267 RVA: 0x001428BA File Offset: 0x00140ABA
		public static string GetSimpleTimeFormat(this long seconds, bool haveSpace = false)
		{
			return ((int)seconds).GetSimpleTimeFormat(haveSpace);
		}

		// Token: 0x060089C4 RID: 35268 RVA: 0x001428C4 File Offset: 0x00140AC4
		public static string GetSimpleTimeFormat(this int seconds, bool haveSpace = false)
		{
			string str = "";
			string text = "";
			if (haveSpace)
			{
				text += " ";
			}
			int num = seconds / 86400;
			int num2 = seconds - num * 86400;
			if (num > 0)
			{
				str = str + string.Format("{0}d ", num) + text;
			}
			int num3 = num2 / 3600;
			num2 -= num3 * 3600;
			str = str + string.Format("{0:D2}:", num3) + text;
			int num4 = num2 / 60;
			num2 -= num4 * 60;
			str = str + string.Format("{0:D2}:", num4) + text;
			return str + string.Format("{0:D2}", num2);
		}

		// Token: 0x060089C5 RID: 35269 RVA: 0x00142988 File Offset: 0x00140B88
		public static string GetDayHourFormat(this long seconds, bool haveSpace = false)
		{
			string text = "";
			string text2 = "";
			if (haveSpace)
			{
				text2 += " ";
			}
			long num = seconds / 86400L;
			if (num > 0L)
			{
				text = text + string.Format("{0:D2}d ", num) + text2;
				long num2 = seconds - num * 86400L;
				long num3 = num2 / 3600L;
				if (num3 > 0L)
				{
					text = text + string.Format("{0:D2}h", num3) + text2;
					num2 -= num3 * 3600L;
				}
				return text;
			}
			return seconds.FormatTimeFromSeconds();
		}

		// Token: 0x060089C6 RID: 35270 RVA: 0x00142A20 File Offset: 0x00140C20
		public static string sha256WithSalt(this string text, string salt)
		{
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(salt))
			{
				return null;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			byte[] bytes2 = Encoding.UTF8.GetBytes(salt);
			return ExtensionUtils.<sha256WithSalt>g__ByteArrayToString|8_1(ExtensionUtils.<sha256WithSalt>g__GenerateSaltedHash|8_0(bytes, bytes2));
		}

		// Token: 0x060089C7 RID: 35271 RVA: 0x00142A64 File Offset: 0x00140C64
		public static string SHA256(this string str)
		{
			HashAlgorithm hashAlgorithm = new SHA256Managed();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(str), 0, Encoding.UTF8.GetByteCount(str)))
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString().ToLower();
		}

		// Token: 0x060089C8 RID: 35272 RVA: 0x00142ACC File Offset: 0x00140CCC
		public static Color HexToColor(string hexCode)
		{
			Color result;
			ColorUtility.TryParseHtmlString(hexCode, out result);
			return result;
		}

		// Token: 0x060089C9 RID: 35273 RVA: 0x00142AE4 File Offset: 0x00140CE4
		public static bool CheckMD5(this byte[] bytes, string checkHash)
		{
			bool result;
			using (MD5 md = MD5.Create())
			{
				result = (BitConverter.ToString(md.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant() == checkHash.ToLowerInvariant());
			}
			return result;
		}

		// Token: 0x060089CA RID: 35274 RVA: 0x00142B40 File Offset: 0x00140D40
		public static void AddRangeSafe<T>(this List<T> list, List<T> values)
		{
			if (list != null && values != null)
			{
				list.AddRange(values);
			}
		}

		// Token: 0x060089CB RID: 35275 RVA: 0x00142B40 File Offset: 0x00140D40
		public static void AddRangeSafe<T>(this List<T> list, T[] values)
		{
			if (list != null && values != null)
			{
				list.AddRange(values);
			}
		}

		// Token: 0x060089CC RID: 35276 RVA: 0x00142B50 File Offset: 0x00140D50
		public static List<string> GetAllTags(this AxieData axieData)
		{
			List<string> list;
			if (!ExtensionUtils.dictAxieTags.TryGetValue(axieData.id, out list))
			{
				List<string> list2 = new List<string>
				{
					axieData.BodyContribution,
					axieData.BodySkin
				};
				foreach (Part part in axieData.parts)
				{
					list2.Add(part.SkinName);
				}
				list2.RemoveAll((string tag) => string.IsNullOrEmpty(tag));
				list2.RemoveAll((string tag) => !Locator<AssetDB>.Instance.IsLoaded(Utils.GetTagSpriteName(tag, false)));
				list = list2.Distinct<string>().ToList<string>();
				ExtensionUtils.dictAxieTags[axieData.id] = list;
			}
			return list;
		}

		// Token: 0x060089CE RID: 35278 RVA: 0x00142C54 File Offset: 0x00140E54
		[CompilerGenerated]
		internal static byte[] <sha256WithSalt>g__GenerateSaltedHash|8_0(byte[] textBytes, byte[] saltBytes)
		{
			HashAlgorithm hashAlgorithm = new SHA256Managed();
			byte[] array = new byte[textBytes.Length + saltBytes.Length];
			for (int i = 0; i < textBytes.Length; i++)
			{
				array[i] = textBytes[i];
			}
			for (int j = 0; j < saltBytes.Length; j++)
			{
				array[textBytes.Length + j] = saltBytes[j];
			}
			return hashAlgorithm.ComputeHash(array);
		}

		// Token: 0x060089CF RID: 35279 RVA: 0x00142CA8 File Offset: 0x00140EA8
		[CompilerGenerated]
		internal static string <sha256WithSalt>g__ByteArrayToString|8_1(byte[] ba)
		{
			StringBuilder stringBuilder = new StringBuilder(ba.Length * 2);
			foreach (byte b in ba)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400413A RID: 16698
		private static Dictionary<long, List<string>> dictAxieTags = new Dictionary<long, List<string>>();
	}
}
