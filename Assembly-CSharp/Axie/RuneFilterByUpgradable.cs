using System;

namespace Axie
{
	// Token: 0x02000C67 RID: 3175
	public class RuneFilterByUpgradable : DataFilterRule<RuneInfo>
	{
		// Token: 0x06007047 RID: 28743 RVA: 0x000F2541 File Offset: 0x000F0741
		public override bool IsMatch(RuneInfo info)
		{
			return (this.notUpgradable && info.IsNotUpgradable()) || (this.readyToUpgrade && info.IsReadyToUpgrade()) || (this.upgradable && info.IsUpgradable());
		}

		// Token: 0x06007048 RID: 28744 RVA: 0x000F257A File Offset: 0x000F077A
		public void Reset()
		{
			this.readyToUpgrade = true;
			this.notUpgradable = true;
			this.upgradable = true;
		}

		// Token: 0x04002E5E RID: 11870
		public bool readyToUpgrade = true;

		// Token: 0x04002E5F RID: 11871
		public bool notUpgradable = true;

		// Token: 0x04002E60 RID: 11872
		public bool upgradable = true;
	}
}
