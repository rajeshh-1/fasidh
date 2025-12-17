using System;
using System.Globalization;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001173 RID: 4467
	public class JsonHelper
	{
		// Token: 0x0600861C RID: 34332 RVA: 0x0000A41C File Offset: 0x0000861C
		public static string GetString(JToken node, string key, string defaultVal = "")
		{
			if (node == null || node[key] == null)
			{
				return defaultVal;
			}
			if (node[key].Type == JTokenType.String)
			{
				return (string)node[key];
			}
			return node[key].ToString();
		}

		// Token: 0x0600861D RID: 34333 RVA: 0x001368E4 File Offset: 0x00134AE4
		public static float GetFloat(JToken node, string key, float defaultVal = 0f)
		{
			if (node == null || node[key] == null)
			{
				return defaultVal;
			}
			string text;
			if (node[key].Type == JTokenType.String)
			{
				text = (string)node[key];
			}
			else
			{
				text = node[key].ToString();
			}
			int num = 0;
			while (num < text.Length && !char.IsDigit(text[num]) && text[num] != '-' && text[num] != '.')
			{
				num++;
			}
			if (num >= text.Length)
			{
				return defaultVal;
			}
			if (num > 0)
			{
				text = text.Substring(num);
			}
			float result;
			if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return defaultVal;
		}

		// Token: 0x0600861E RID: 34334 RVA: 0x00136994 File Offset: 0x00134B94
		public static int GetInt(JToken node, string key, int defaultVal = 0)
		{
			if (node == null || node[key] == null)
			{
				return defaultVal;
			}
			if (node[key].Type == JTokenType.Integer)
			{
				return (int)node[key];
			}
			string text;
			if (node[key].Type == JTokenType.String)
			{
				text = (string)node[key];
			}
			else
			{
				text = node[key].ToString();
			}
			int num = 0;
			while (num < text.Length && !char.IsDigit(text[num]) && text[num] != '-')
			{
				num++;
			}
			if (num >= text.Length)
			{
				return defaultVal;
			}
			if (num > 0)
			{
				text = text.Substring(num);
			}
			int result = defaultVal;
			int.TryParse(text, out result);
			return result;
		}

		// Token: 0x0600861F RID: 34335 RVA: 0x00136A4C File Offset: 0x00134C4C
		public static long GetLong(JToken node, string key, long defaultVal = 0L)
		{
			if (node == null || node[key] == null)
			{
				return defaultVal;
			}
			if (node[key].Type == JTokenType.Integer)
			{
				return (long)node[key];
			}
			string text = node[key].ToString();
			int num = 0;
			while (num < text.Length && !char.IsDigit(text[num]) && text[num] != '-')
			{
				num++;
			}
			if (num >= text.Length)
			{
				return defaultVal;
			}
			if (num > 0)
			{
				text = text.Substring(num);
			}
			long result = defaultVal;
			long.TryParse(text, out result);
			return result;
		}

		// Token: 0x06008620 RID: 34336 RVA: 0x0000A64D File Offset: 0x0000884D
		public static bool GetBool(JToken node, string key, bool defaultVal = false)
		{
			if (node == null || node[key] == null)
			{
				return defaultVal;
			}
			if (node[key].Type == JTokenType.Integer)
			{
				return (int)node[key] != 0;
			}
			return (bool)node[key];
		}

		// Token: 0x06008621 RID: 34337 RVA: 0x00136AE0 File Offset: 0x00134CE0
		public static Color GetColor(JToken node, string key, Color defaultVal)
		{
			string @string = JsonHelper.GetString(node, key, "");
			if (@string.Length != 6)
			{
				return defaultVal;
			}
			try
			{
				byte b = byte.Parse(@string.Substring(0, 2), NumberStyles.HexNumber);
				byte b2 = byte.Parse(@string.Substring(2, 2), NumberStyles.HexNumber);
				byte b3 = byte.Parse(@string.Substring(4, 2), NumberStyles.HexNumber);
				return new Color((float)b / 255f, (float)b2 / 255f, (float)b3 / 255f, 1f);
			}
			catch (Exception)
			{
			}
			return defaultVal;
		}

		// Token: 0x06008622 RID: 34338 RVA: 0x00136B7C File Offset: 0x00134D7C
		public static bool IsJObjectString(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				return false;
			}
			bool result;
			try
			{
				if (JObject.Parse(data) == null)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06008623 RID: 34339 RVA: 0x00136BBC File Offset: 0x00134DBC
		public static bool IsJArrayString(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				return false;
			}
			bool result;
			try
			{
				if (JArray.Parse(data) == null)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
	}
}
