using System;

namespace Axie
{
	// Token: 0x02000BA5 RID: 2981
	public class CharmfilterByCollectionDisplay : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C8A RID: 27786 RVA: 0x000E4E1B File Offset: 0x000E301B
		public override bool IsMatch(CharmInfo info)
		{
			return GameServerAPI.UserItems.HasItem(info.Id) || info.Item().collectionDisplay;
		}
	}
}
