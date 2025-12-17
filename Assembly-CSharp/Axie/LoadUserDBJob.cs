using System;
using System.Collections;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FAE RID: 4014
	public class LoadUserDBJob : CoroutineJob
	{
		// Token: 0x06007EAC RID: 32428 RVA: 0x0011C4E0 File Offset: 0x0011A6E0
		protected override IEnumerator ExecuteCoroutine()
		{
			for (;;)
			{
				List<FluxAction> actions = new List<FluxAction>
				{
					FluxActions.GetPlayerStats(),
					FluxActions.GetCraftingStats(),
					FluxActions.GetClientData()
				};
				RequestFluxActions op = new RequestFluxActions(actions);
				yield return op;
				if (op.IsSuccess)
				{
					break;
				}
				bool userAction = false;
				UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.error, I2L.load_data_failed, false, I2L.retry, delegate(bool retry)
				{
					if (!retry)
					{
						Main.Quit();
					}
				}, true);
				yield return new WaitUntil(() => userAction);
				yield return null;
				op = null;
			}
			ClientData.CheckSave();
			yield break;
		}
	}
}
