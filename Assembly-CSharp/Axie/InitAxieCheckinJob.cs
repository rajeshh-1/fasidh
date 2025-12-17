using System;
using System.Runtime.CompilerServices;
using Core;
using Home.Rewards;

namespace Axie
{
	// Token: 0x02000AD7 RID: 2775
	public class InitAxieCheckinJob : Job
	{
		// Token: 0x06006832 RID: 26674 RVA: 0x000D6F82 File Offset: 0x000D5182
		protected override void Execute()
		{
			Locator<AxieCheckinSystem>.Set(new AxieCheckinSystem());
			this.GetAxieCheckinEvents();
		}

		// Token: 0x06006833 RID: 26675 RVA: 0x000D6F94 File Offset: 0x000D5194
		private void GetAxieCheckinEvents()
		{
			InitAxieCheckinJob.<GetAxieCheckinEvents>d__1 <GetAxieCheckinEvents>d__;
			<GetAxieCheckinEvents>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<GetAxieCheckinEvents>d__.<>1__state = -1;
			<GetAxieCheckinEvents>d__.<>t__builder.Start<InitAxieCheckinJob.<GetAxieCheckinEvents>d__1>(ref <GetAxieCheckinEvents>d__);
		}
	}
}
