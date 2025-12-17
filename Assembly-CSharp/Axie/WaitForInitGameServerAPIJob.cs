using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FC7 RID: 4039
	public class WaitForInitGameServerAPIJob : CoroutineJob
	{
		// Token: 0x06007EF6 RID: 32502 RVA: 0x0011CF60 File Offset: 0x0011B160
		protected override IEnumerator ExecuteCoroutine()
		{
			yield return new WaitUntil(() => UnitySingleton<GameServerAPI>.instance.isBeforeLoginLoaded);
			yield break;
		}
	}
}
