using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using MobileConsole;
using MobileConsole.UI;
using UIManagement;

namespace Axie
{
	// Token: 0x020008AF RID: 2223
	public class UnlockOneForTestViewBuilder : ViewBuilder
	{
		// Token: 0x06005F7A RID: 24442 RVA: 0x000B7B90 File Offset: 0x000B5D90
		public UnlockOneForTestViewBuilder()
		{
			base.AddSlider("Quantity", 100f, 1f, 50000f, true, null, "quantity", null);
			base.AddResizableText("---------------------------------------------------------------");
			foreach (string text in from x in Locator<DataSystem>.Instance.Get<ItemInfos>(null)
			select x.id)
			{
				base.AddButton(text, "action", new GenericNodeView.Callback(this.OnButtonPressed), text, null);
			}
		}

		// Token: 0x06005F7B RID: 24443 RVA: 0x000B78D8 File Offset: 0x000B5AD8
		public override void OnPrepareToShow()
		{
			base.OnPrepareToShow();
			base.Rebuild();
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x000B7C50 File Offset: 0x000B5E50
		private void OnButtonPressed(GenericNodeView node)
		{
			string id = node.id;
			int quantity = (int)(base.FindNodeById("quantity") as SliderNodeView).value;
			LogConsole.CloseAllSubView();
			LogConsole.ToggleShow();
			GameServerAPI.Dispatch(FluxActions.UnlockOneItemForTest(id, quantity), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, I2L.success, true, null, true);
			});
		}
	}
}
