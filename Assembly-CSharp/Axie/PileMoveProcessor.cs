using System;
using AxieCore.Singleton;
using Origin.State;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000765 RID: 1893
	public class PileMoveProcessor : StateProcessor<Origin.State.Action.PileMove>
	{
		// Token: 0x060059A2 RID: 22946 RVA: 0x000A11F4 File Offset: 0x0009F3F4
		public override void Process(Origin.State.Action.PileMove _state, Action<Origin.State.Action.PileMove> _onComplete)
		{
			base.Process(_state, _onComplete);
			this.delayFinishParent = HttpConstants.Current.battleSpeed.pileMove;
			int playerIndex = (int)this.state.SourcePile.PlayerIndex;
			int playerIndex2 = (int)this.state.TargetPile.PlayerIndex;
			if (playerIndex == playerIndex2 && playerIndex == this.controller.mainViewTeam)
			{
				Transform transform = null;
				switch (this.state.SourcePile.PileType.PileType)
				{
				case PileType.Draw:
				{
					TextMeshProUGUI drawText = this.controller.playerInfos[playerIndex].drawText;
					transform = ((drawText != null) ? drawText.transform : null);
					break;
				}
				case PileType.Discard:
				{
					TextMeshProUGUI discardText = this.controller.playerInfos[playerIndex].discardText;
					transform = ((discardText != null) ? discardText.transform : null);
					break;
				}
				case PileType.Banish:
				{
					DelayCounterText banishText = this.controller.playerInfos[playerIndex].banishText;
					transform = ((banishText != null) ? banishText.transform : null);
					break;
				}
				case PileType.Hand:
				{
					TextMeshProUGUI handText = this.controller.playerInfos[playerIndex].handText;
					transform = ((handText != null) ? handText.transform : null);
					break;
				}
				}
				Transform transform2 = null;
				switch (this.state.TargetPile.PileType.PileType)
				{
				case PileType.Draw:
				{
					TextMeshProUGUI drawText2 = this.controller.playerInfos[playerIndex2].drawText;
					transform2 = ((drawText2 != null) ? drawText2.transform : null);
					break;
				}
				case PileType.Discard:
				{
					TextMeshProUGUI discardText2 = this.controller.playerInfos[playerIndex2].discardText;
					transform2 = ((discardText2 != null) ? discardText2.transform : null);
					break;
				}
				case PileType.Banish:
				{
					DelayCounterText banishText2 = this.controller.playerInfos[playerIndex2].banishText;
					transform2 = ((banishText2 != null) ? banishText2.transform : null);
					break;
				}
				case PileType.Hand:
				{
					TextMeshProUGUI handText2 = this.controller.playerInfos[playerIndex2].handText;
					transform2 = ((handText2 != null) ? handText2.transform : null);
					break;
				}
				}
				if (transform2 != null && transform != null)
				{
					UnitySingleton<TrailManager>.instance.ShowTrail(transform, transform2, 4, null);
				}
			}
			this.AfterAnimation();
		}

		// Token: 0x060059A3 RID: 22947 RVA: 0x000A140C File Offset: 0x0009F60C
		private void AfterAnimation()
		{
			base.ProcessActionsSequence(this.state.Move, null, new System.Action(this.Finish));
		}
	}
}
