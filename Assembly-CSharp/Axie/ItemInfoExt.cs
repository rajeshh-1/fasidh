using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000E96 RID: 3734
	public static class ItemInfoExt
	{
		// Token: 0x060079EA RID: 31210 RVA: 0x0010ED43 File Offset: 0x0010CF43
		public static bool CanExpire(this ItemInfo info)
		{
			return info.expiresAt != DateTime.MinValue;
		}

		// Token: 0x060079EB RID: 31211 RVA: 0x0010ED58 File Offset: 0x0010CF58
		public static bool WillExpireSoon(this ItemInfo info)
		{
			double totalSeconds = (info.expiresAt - DateTime.UtcNow).TotalSeconds;
			return totalSeconds < 86400.0 && totalSeconds > 0.0;
		}

		// Token: 0x060079EC RID: 31212 RVA: 0x0010ED98 File Offset: 0x0010CF98
		public static bool IsExpired(this ItemInfo info)
		{
			return info.CanExpire() && (info.expiresAt - DateTime.UtcNow).TotalSeconds < 0.0;
		}

		// Token: 0x060079ED RID: 31213 RVA: 0x0010EDD2 File Offset: 0x0010CFD2
		public static bool IsUsable(this ItemInfo info)
		{
			return DateTime.UtcNow >= info.usableAt;
		}

		// Token: 0x060079EE RID: 31214 RVA: 0x0010EDE4 File Offset: 0x0010CFE4
		public static string UsableString(this ItemInfo info)
		{
			string newValue = info.usableAt.ToString("MMM dd, yyyy HH:mm");
			return I2L.available_after.Replace("{time}", newValue);
		}

		// Token: 0x060079EF RID: 31215 RVA: 0x0010EE14 File Offset: 0x0010D014
		public static string ExpiredString(this ItemInfo info)
		{
			if (info.WillExpireSoon())
			{
				string newValue = (info.expiresAt - DateTime.UtcNow).FormatTime();
				return I2L.tooltip_expires_after.Replace("{time}", newValue);
			}
			string newValue2 = info.expiresAt.ToString("MMM dd, yyyy HH:mm");
			return I2L.tooltip_expires_at.Replace("{time}", newValue2);
		}

		// Token: 0x060079F0 RID: 31216 RVA: 0x0010EE71 File Offset: 0x0010D071
		public static Sprite GetSprite(this ItemInfo info)
		{
			return Locator<AssetDB>.Instance.Get<Sprite>(info.image);
		}

		// Token: 0x060079F1 RID: 31217 RVA: 0x0010EE84 File Offset: 0x0010D084
		public static Sprite GetRaritySprite(this ItemInfo info)
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			Sprite result;
			if (!instance.TryGet<Sprite>(string.Format("rarity/{0}", info.rarity), out result))
			{
				result = instance.Get<Sprite>("rarity/Common.png");
			}
			return result;
		}
	}
}
