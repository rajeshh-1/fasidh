using System;

namespace Axie
{
	// Token: 0x02000E89 RID: 3721
	public static class BorderInfoExt
	{
		// Token: 0x060079C5 RID: 31173 RVA: 0x0010E6FC File Offset: 0x0010C8FC
		[Obsolete]
		public static string GetIndex(this BorderInfo borderInfo)
		{
			string itemId = borderInfo.itemId;
			return itemId.Substring(1 + itemId.IndexOf("_", StringComparison.Ordinal));
		}
	}
}
