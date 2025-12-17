using System;
using AxieCore.Singleton;
using Core;

namespace Axie
{
	// Token: 0x02000F89 RID: 3977
	public class InitAudioJob : Job
	{
		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x06007E4C RID: 32332 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007E4D RID: 32333 RVA: 0x0011B477 File Offset: 0x00119677
		protected override void Execute()
		{
			UnitySingleton<AudioManager>.instance.Initialize(new Action(base.Complete));
		}
	}
}
