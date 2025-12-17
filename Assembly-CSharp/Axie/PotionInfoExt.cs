using System;

namespace Axie
{
	// Token: 0x02000E99 RID: 3737
	public static class PotionInfoExt
	{
		// Token: 0x060079FD RID: 31229 RVA: 0x0010F0C8 File Offset: 0x0010D2C8
		public static string Value2L(this PotionInfo info)
		{
			string text = I2L.SafeGet("Potion/potion_id_" + info.id + "_values", null, null);
			if (string.IsNullOrEmpty(text))
			{
				text = I2L.SafeGet("Potion/potion_gain_" + info.gain + "_values", null, null);
			}
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return text.Replace("{min}", info.minValue.ToString()).Replace("{max}", info.maxValue.ToString());
		}
	}
}
