using System;
using System.Globalization;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000081 RID: 129
public static class JObjectExtension
{
	// Token: 0x06000298 RID: 664 RVA: 0x0000A41C File Offset: 0x0000861C
	public static string SafeGetString(this JToken node, string key, string defaultVal = "")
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

	// Token: 0x06000299 RID: 665 RVA: 0x0000A454 File Offset: 0x00008654
	public static float SafeGetFloat(this JToken node, string key, float defaultVal = 0f)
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

	// Token: 0x0600029A RID: 666 RVA: 0x0000A504 File Offset: 0x00008704
	public static int SafeGetInt(this JToken node, string key, int defaultVal = 0)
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

	// Token: 0x0600029B RID: 667 RVA: 0x0000A5BC File Offset: 0x000087BC
	public static long SafeGetLong(this JToken node, string key, long defaultVal = 0L)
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

	// Token: 0x0600029C RID: 668 RVA: 0x0000A64D File Offset: 0x0000884D
	public static bool SafeGetBool(this JToken node, string key, bool defaultVal = false)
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

	// Token: 0x0600029D RID: 669 RVA: 0x0000A688 File Offset: 0x00008888
	public static Color SafeGetColor(this JToken node, string key, Color defaultVal)
	{
		string text = node.SafeGetString(key, "");
		if (text.Length != 6)
		{
			return defaultVal;
		}
		try
		{
			byte b = byte.Parse(text.Substring(0, 2), NumberStyles.HexNumber);
			byte b2 = byte.Parse(text.Substring(2, 2), NumberStyles.HexNumber);
			byte b3 = byte.Parse(text.Substring(4, 2), NumberStyles.HexNumber);
			return new Color((float)b / 255f, (float)b2 / 255f, (float)b3 / 255f, 1f);
		}
		catch (Exception)
		{
		}
		return defaultVal;
	}
}
