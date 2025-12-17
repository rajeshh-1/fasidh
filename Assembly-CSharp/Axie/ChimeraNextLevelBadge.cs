using System;
using Core;
using Home.RoguelikePVE;

namespace Axie
{
	// Token: 0x02000D36 RID: 3382
	public class ChimeraNextLevelBadge : NotificationBadge
	{
		// Token: 0x06007565 RID: 30053 RVA: 0x00104F18 File Offset: 0x00103118
		protected override void OnEnable()
		{
			base.OnEnable();
			SignalHub.Bind<ChimeraMapLevelChanged>(new Action<ChimeraMapLevelChanged>(this.OnSignal));
			base.CheckNotify();
		}

		// Token: 0x06007566 RID: 30054 RVA: 0x00104F37 File Offset: 0x00103137
		protected override void OnDisable()
		{
			base.OnDisable();
			SignalHub.UnBind<ChimeraMapLevelChanged>(new Action<ChimeraMapLevelChanged>(this.OnSignal));
		}

		// Token: 0x06007567 RID: 30055 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnSignal(ChimeraMapLevelChanged signal)
		{
			base.CheckNotify();
		}

		// Token: 0x06007568 RID: 30056 RVA: 0x00104F50 File Offset: 0x00103150
		public override void DoCheckNotify()
		{
			base.Count = (Locators.DataSystem.Get<UserNewItemData>(RoguelikeData.NOTIFICATION_TYPE).itemIds.Contains(RoguelikeData.NOTIFICATION_UNLOCKED_LEVEL) ? 1 : 0);
		}
	}
}
