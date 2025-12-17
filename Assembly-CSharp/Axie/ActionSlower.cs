using System;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000692 RID: 1682
	public class ActionSlower
	{
		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x060054DD RID: 21725 RVA: 0x0008C6F5 File Offset: 0x0008A8F5
		private static float delay
		{
			get
			{
				if (BattleData.instance.liveMode == LiveMode.Replay)
				{
					return HttpConstants.Current.battleSpeed.replayActionDelay;
				}
				return HttpConstants.Current.battleSpeed.liveActionDelay;
			}
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x060054DE RID: 21726 RVA: 0x0008C723 File Offset: 0x0008A923
		private float CurrentTime
		{
			get
			{
				if (!HttpConstants.Current.battleSpeed.useScaledTime)
				{
					return Time.realtimeSinceStartup;
				}
				return Time.time;
			}
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x0008C741 File Offset: 0x0008A941
		public void BeginPlayAction(Origin.State.Action action)
		{
			this.lastMessageIndex = action.MessageIndex;
		}

		// Token: 0x060054E0 RID: 21728 RVA: 0x0008C74F File Offset: 0x0008A94F
		public void EndPlayAction(Origin.State.Action action)
		{
			this.lastActionDone = this.CurrentTime;
		}

		// Token: 0x060054E1 RID: 21729 RVA: 0x0008C760 File Offset: 0x0008A960
		public bool ShouldPlayAction(BattleController controller, Origin.State.Action action)
		{
			bool flag = controller.gameInfo.battleType == "pvb" && (ulong)controller.battleState.TurnPlayerIndex != (ulong)((long)controller.mainViewTeam) && action.CardPlayVariant != null;
			bool flag2 = this.lastMessageIndex != action.MessageIndex;
			if (flag || flag2)
			{
				if (this.CurrentTime - this.lastActionDone < ActionSlower.delay)
				{
					return false;
				}
				this.lastActionDone = this.CurrentTime;
			}
			return true;
		}

		// Token: 0x040017D0 RID: 6096
		private float lastActionDone = float.MinValue;

		// Token: 0x040017D1 RID: 6097
		private uint lastMessageIndex;
	}
}
