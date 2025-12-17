using System;

namespace Axie
{
	// Token: 0x02000C68 RID: 3176
	public class RunefilterByCollectionDisplay : DataFilterRule<RuneInfo>
	{
		// Token: 0x0600704A RID: 28746 RVA: 0x000F25AE File Offset: 0x000F07AE
		public override bool IsMatch(RuneInfo info)
		{
			return GameServerAPI.UserItems.HasItem(info.Id) || info.Item().collectionDisplay;
		}
	}
}
