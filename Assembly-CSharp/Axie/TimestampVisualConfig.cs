using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200097E RID: 2430
	public class TimestampVisualConfig
	{
		// Token: 0x0400249A RID: 9370
		public List<TimestampVisualConfig.TimeFormat> timestampFormats = new List<TimestampVisualConfig.TimeFormat>
		{
			new TimestampVisualConfig.TimeFormat
			{
				regexPattern = "<t:([0-9]+)>",
				dateTimeFormat = "MMMM dd, yyyy hh:mm tt"
			},
			new TimestampVisualConfig.TimeFormat
			{
				regexPattern = "<t:([0-9]+):D>",
				dateTimeFormat = "MMMM dd, yyyy"
			},
			new TimestampVisualConfig.TimeFormat
			{
				regexPattern = "<t:([0-9]+):F>",
				dateTimeFormat = "dddd, MMMM dd, yyyy hh:mm tt"
			}
		};

		// Token: 0x0400249B RID: 9371
		public Dictionary<string, string> tmpFormatContents = new Dictionary<string, string>
		{
			{
				"news",
				" <mark=#724f3d26 padding=\"20, 20, 0, 0\"><font=\"NotoSans-Regular SDF\">{content}</font></mark> "
			},
			{
				"mail",
				" <mark=#FAE6C71A padding=\"20, 20, 0, 0\"><font=\"NotoSans-Regular SDF\">{content}</font></mark> "
			},
			{
				"contest",
				" <mark=#FAE6C71A padding=\"20, 20, 0, 0\"><font=\"NotoSans-Regular SDF\">{content}</font></mark> "
			}
		};

		// Token: 0x0200097F RID: 2431
		public class TimeFormat
		{
			// Token: 0x0400249C RID: 9372
			public string regexPattern;

			// Token: 0x0400249D RID: 9373
			public string dateTimeFormat;
		}
	}
}
