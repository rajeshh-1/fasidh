using System;
using System.Collections;
using Core;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FBE RID: 4030
	public class PreloadDailyEventDataJob : CoroutineJob
	{
		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06007ED8 RID: 32472 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007ED9 RID: 32473 RVA: 0x0011CBC2 File Offset: 0x0011ADC2
		protected override IEnumerator ExecuteCoroutine()
		{
			bool isComplete = false;
			GameServerAPI.Dispatch(FluxActions.GetListDailyReward(), delegate(FluxAction action)
			{
				try
				{
					if (action.IsSucceed)
					{
						DailyLoginInfo data = JsonConvert.DeserializeObject<DailyLoginInfo>(action.response);
						Locator<DataSystem>.Instance.Set(data, null);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				isComplete = true;
			});
			yield return new WaitUntil(() => isComplete);
			yield break;
		}
	}
}
