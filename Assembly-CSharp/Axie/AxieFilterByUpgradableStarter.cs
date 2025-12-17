using System;

namespace Axie
{
	// Token: 0x02000B05 RID: 2821
	public class AxieFilterByUpgradableStarter : DataFilterRule<AxieData>
	{
		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x060068FA RID: 26874 RVA: 0x0001F933 File Offset: 0x0001DB33
		public override int Priority
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060068FB RID: 26875 RVA: 0x000D9A7E File Offset: 0x000D7C7E
		public override bool IsMatch(AxieData item)
		{
			return item.IsStarterUpgradable();
		}
	}
}
