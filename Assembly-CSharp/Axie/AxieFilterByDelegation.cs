using System;

namespace Axie
{
	// Token: 0x02000AFA RID: 2810
	public class AxieFilterByDelegation : DataFilterRule<AxieData>
	{
		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x060068D7 RID: 26839 RVA: 0x000D95B8 File Offset: 0x000D77B8
		// (set) Token: 0x060068D8 RID: 26840 RVA: 0x000D95C0 File Offset: 0x000D77C0
		public bool HideDelegating { get; set; }

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x060068D9 RID: 26841 RVA: 0x000D95C9 File Offset: 0x000D77C9
		// (set) Token: 0x060068DA RID: 26842 RVA: 0x000D95D1 File Offset: 0x000D77D1
		public bool HideDelegated { get; set; }

		// Token: 0x060068DB RID: 26843 RVA: 0x000D95DC File Offset: 0x000D77DC
		public override bool IsMatch(AxieData item)
		{
			bool flag = item.IsDelegated();
			bool flag2 = item.IsDelegating();
			return (!this.HideDelegating || !flag2) && (!this.HideDelegated || !flag);
		}
	}
}
