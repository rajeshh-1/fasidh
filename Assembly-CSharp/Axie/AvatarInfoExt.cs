using System;

namespace Axie
{
	// Token: 0x02000E85 RID: 3717
	public static class AvatarInfoExt
	{
		// Token: 0x060079B8 RID: 31160 RVA: 0x0010E544 File Offset: 0x0010C744
		[Obsolete]
		public static string GetIndex(this AvatarInfo avatarInfo)
		{
			string itemId = avatarInfo.itemId;
			return itemId.Substring(1 + itemId.IndexOf("_", StringComparison.Ordinal));
		}
	}
}
