using System;

namespace Axie
{
	// Token: 0x02000B03 RID: 2819
	public class AxieFilterByStatus : DataFilterRule<AxieData>
	{
		// Token: 0x060068F6 RID: 26870 RVA: 0x000D99AC File Offset: 0x000D7BAC
		public override bool IsMatch(AxieData item)
		{
			bool flag = !item.HasDelegation();
			bool flag2 = item.IsDelegated();
			bool flag3 = item.IsDelegating();
			bool flag4 = item.IsMorphed();
			bool flag5 = false;
			if (this.isOwned)
			{
				flag5 = (flag5 || flag);
			}
			if (this.isDelegated)
			{
				flag5 = (flag5 || flag2);
			}
			if (this.isDelegating)
			{
				flag5 = (flag5 || flag3);
			}
			if (this.isMorphed)
			{
				flag5 = (flag5 || flag4);
			}
			return flag5;
		}

		// Token: 0x040029CE RID: 10702
		public bool isOwned = true;

		// Token: 0x040029CF RID: 10703
		public bool isDelegated = true;

		// Token: 0x040029D0 RID: 10704
		public bool isMorphed = true;

		// Token: 0x040029D1 RID: 10705
		public bool isDelegating = true;
	}
}
