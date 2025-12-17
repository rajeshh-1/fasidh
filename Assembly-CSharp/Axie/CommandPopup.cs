using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020008B5 RID: 2229
	public class CommandPopup : BaseUIView
	{
		// Token: 0x06005F9D RID: 24477 RVA: 0x000B81A7 File Offset: 0x000B63A7
		public void OnUnlockAllItemsClicked()
		{
			GameServerAPI.Dispatch(FluxActions.UnlockAllItemsForTest(), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.notice_restart_to_apply, false, new UnityAction(Main.Quit), true);
			});
		}

		// Token: 0x06005F9E RID: 24478 RVA: 0x000B81D2 File Offset: 0x000B63D2
		public void OnUnlockAllNodesClicked()
		{
			GameServerAPI.Dispatch(FluxActions.UnlockAllNodesForTest(), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, I2L.notice_restart_to_apply, false, new UnityAction(Main.Quit), true);
			});
		}
	}
}
