using System;

namespace Axie
{
	// Token: 0x02000B9A RID: 2970
	public class CharmFilterByUndisenchantable : CharmFilterToggle
	{
		// Token: 0x06006C73 RID: 27763 RVA: 0x000D356F File Offset: 0x000D176F
		protected override bool MatchProperty(CharmInfo info)
		{
			return !info.disenchantable;
		}
	}
}
