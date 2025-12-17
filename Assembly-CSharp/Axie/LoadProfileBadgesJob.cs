using System;
using System.Runtime.CompilerServices;
using Core;

namespace Axie
{
	// Token: 0x02000FA7 RID: 4007
	public class LoadProfileBadgesJob : Job
	{
		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x06007E9A RID: 32410 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007E9B RID: 32411 RVA: 0x0011C1A0 File Offset: 0x0011A3A0
		protected override void Execute()
		{
			LoadProfileBadgesJob.<Execute>d__2 <Execute>d__;
			<Execute>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Execute>d__.<>4__this = this;
			<Execute>d__.<>1__state = -1;
			<Execute>d__.<>t__builder.Start<LoadProfileBadgesJob.<Execute>d__2>(ref <Execute>d__);
		}
	}
}
