using System;
using Core;

// Token: 0x02000079 RID: 121
public class TooltipRefInfo
{
	// Token: 0x0400015E RID: 350
	public int liName = -1;

	// Token: 0x0400015F RID: 351
	public int liDesc = -1;

	// Token: 0x04000160 RID: 352
	public HashSetList<string> refOtherCards = new HashSetList<string>();

	// Token: 0x04000161 RID: 353
	public HashSetList<string> refToolCards = new HashSetList<string>();

	// Token: 0x04000162 RID: 354
	public HashSetList<string> refTooltips = new HashSetList<string>();

	// Token: 0x04000163 RID: 355
	public HashSetList<string> refStatuses = new HashSetList<string>();
}
