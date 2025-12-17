using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Axie
{
	// Token: 0x020011C0 RID: 4544
	public static class TimestampUtils
	{
		// Token: 0x06008753 RID: 34643 RVA: 0x0013A918 File Offset: 0x00138B18
		public static string ConvertTimestampToLocal(string content, string formatName = null)
		{
			TimestampVisualConfig timestampConfig = HttpConstants.Current.timestampConfig;
			string text;
			if (!timestampConfig.tmpFormatContents.TryGetValue(formatName, out text))
			{
				text = timestampConfig.tmpFormatContents.Values.FirstOrDefault<string>();
			}
			foreach (TimestampVisualConfig.TimeFormat timeFormat in timestampConfig.timestampFormats)
			{
				foreach (object obj in Regex.Matches(content, timeFormat.regexPattern))
				{
					Match match = (Match)obj;
					long seconds;
					if (long.TryParse(match.Groups[1].ToString(), out seconds))
					{
						string newValue = DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime.ToString(timeFormat.dateTimeFormat) + " " + I2L.timestamp_local_time;
						string newValue2 = text.Replace("{content}", newValue);
						content = content.Replace(match.Groups[0].ToString(), newValue2);
					}
				}
			}
			return content;
		}

		// Token: 0x06008754 RID: 34644 RVA: 0x0013AA64 File Offset: 0x00138C64
		public static DateTime FromSeconds(long timestamp)
		{
			return timestamp.FromUnixTimeS();
		}

		// Token: 0x06008755 RID: 34645 RVA: 0x0013AA6C File Offset: 0x00138C6C
		public static int Offset(long timestamp)
		{
			return (int)(timestamp.FromUnixTimeS() - DateTime.UtcNow).TotalDays;
		}

		// Token: 0x06008756 RID: 34646 RVA: 0x0013AA92 File Offset: 0x00138C92
		public static TimeSpan Offset(DateTime from, DateTime to)
		{
			return from - to;
		}

		// Token: 0x06008757 RID: 34647 RVA: 0x0013AA9C File Offset: 0x00138C9C
		public static double Offset_Days(DateTime from, DateTime to)
		{
			return (from - to).TotalDays;
		}

		// Token: 0x06008758 RID: 34648 RVA: 0x0013AAB8 File Offset: 0x00138CB8
		public static double Offset_Hours(DateTime from, DateTime to)
		{
			return (from - to).TotalHours;
		}

		// Token: 0x06008759 RID: 34649 RVA: 0x0013AAD4 File Offset: 0x00138CD4
		public static double Offset_Minutes(DateTime from, DateTime to)
		{
			return (from - to).TotalMinutes;
		}

		// Token: 0x0600875A RID: 34650 RVA: 0x0013AAF0 File Offset: 0x00138CF0
		public static double Offset_Milisecs(DateTime from, DateTime to)
		{
			return (from - to).TotalMilliseconds;
		}

		// Token: 0x0600875B RID: 34651 RVA: 0x0013AB0C File Offset: 0x00138D0C
		public static bool InPeriod(long startTime, long endTime)
		{
			long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			return TimestampUtils.InPeriod(startTime, endTime, currentTime);
		}

		// Token: 0x0600875C RID: 34652 RVA: 0x0013AB2F File Offset: 0x00138D2F
		public static bool InPeriod(long startTime, long endTime, long currentTime)
		{
			return startTime <= currentTime && currentTime < endTime;
		}

		// Token: 0x0600875D RID: 34653 RVA: 0x0013AB3C File Offset: 0x00138D3C
		public static string Format_Remaining(DateTime from, DateTime to, string delimiter = " ", int componentCount = 2)
		{
			TimeSpan timeSpan = TimestampUtils.Offset(from, to);
			List<Tuple<int, string>> list = new List<Tuple<int, string>>();
			List<Tuple<int, string>> list2 = new List<Tuple<int, string>>();
			list.Add(new Tuple<int, string>(timeSpan.Days, "d"));
			list.Add(new Tuple<int, string>(timeSpan.Hours, "h"));
			list.Add(new Tuple<int, string>(timeSpan.Minutes, "m"));
			list.Add(new Tuple<int, string>(timeSpan.Seconds, "s"));
			int num = 0;
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				Tuple<int, string> tuple = list[i];
				if (num > 0 || tuple.Item1 != 0)
				{
					list2.Add(tuple);
					num++;
					if (num >= componentCount)
					{
						break;
					}
				}
				if (i == count - 1 && list2.Count == 0)
				{
					list2.Add(tuple);
				}
				i++;
			}
			IEnumerable<string> values = from e in list2
			select string.Format("{0}{1}", e.Item1, e.Item2);
			return string.Join(delimiter, values);
		}

		// Token: 0x0600875E RID: 34654 RVA: 0x000072EE File Offset: 0x000054EE
		public static void Relative(DateTime from, DateTime to)
		{
		}

		// Token: 0x0600875F RID: 34655 RVA: 0x0013AC44 File Offset: 0x00138E44
		public static string Format_Countdown(DateTime from, DateTime to)
		{
			TimeSpan timeSpan = TimestampUtils.Offset(from, to);
			int num = (int)timeSpan.TotalDays;
			int num2 = (int)timeSpan.TotalHours;
			int num3 = (int)timeSpan.TotalMinutes;
			int num4 = (int)timeSpan.TotalSeconds;
			if (num > 0)
			{
				return string.Format("{0:0} days", num);
			}
			if (num2 > 0)
			{
				return string.Format("{0:0} hours", num2);
			}
			if (num3 > 0)
			{
				return string.Format("{0:0} minutes", num3);
			}
			return string.Format("{0:0} seconds", num4);
		}

		// Token: 0x06008760 RID: 34656 RVA: 0x0013ACCE File Offset: 0x00138ECE
		public static string Format_Event(DateTime datetime, string customFormat = "")
		{
			if (string.IsNullOrWhiteSpace(customFormat))
			{
				return string.Format("{0:yyyy-M-d}", datetime);
			}
			return string.Format("{0:" + customFormat + "}", datetime);
		}

		// Token: 0x06008761 RID: 34657 RVA: 0x0013AD04 File Offset: 0x00138F04
		public static string TimeColoring(string text, double totalHours)
		{
			List<ValueTuple<int, string>> list = new List<ValueTuple<int, string>>();
			list.Add(new ValueTuple<int, string>(1, "C60307"));
			list.Add(new ValueTuple<int, string>(24, "DE7904"));
			string text2 = "";
			foreach (ValueTuple<int, string> valueTuple in list)
			{
				if (totalHours < (double)valueTuple.Item1)
				{
					text2 = valueTuple.Item2;
					break;
				}
			}
			if (text2.IsOk())
			{
				return string.Concat(new string[]
				{
					"<color=#",
					text2,
					">",
					text,
					"</color>"
				});
			}
			return text;
		}
	}
}
