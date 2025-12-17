using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Origin.State;
using UIManagement;

namespace Axie
{
	// Token: 0x02000758 RID: 1880
	public class CardRevelationProcessor : StateProcessor<Origin.State.Action.CardRevelation>
	{
		// Token: 0x06005964 RID: 22884 RVA: 0x000A0647 File Offset: 0x0009E847
		public override void Process(Origin.State.Action.CardRevelation _state, Action<Origin.State.Action.CardRevelation> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeCardRevelation, null, new System.Action(this.ShowCards));
		}

		// Token: 0x06005965 RID: 22885 RVA: 0x000A0670 File Offset: 0x0009E870
		private void ShowCards()
		{
			if ((ulong)base.battleState.TurnPlayerIndex == (ulong)((long)base.battleState.myIndex) && this.state.Pile.IsSome && this.state.Cards.Count > 0)
			{
				CardPile valueOrDefault = this.state.Pile.ValueOrDefault;
				List<BattleCardInfo> cardInfos = (from x in base.battleState.GetCards(this.state.Cards)
				select this.controller.GetOrCreateCardInfo(x) into x
				where x != null
				select x).ToList<BattleCardInfo>();
				string newValue = ((ulong)valueOrDefault.PlayerIndex == (ulong)((long)base.battleState.myIndex)) ? I2L.your : I2L.opponent_possessive_case;
				string newValue2 = valueOrDefault.PileType.PileType.ToString().ToLower();
				string title = I2L.reveal_card_in_pile.Replace("{number}", this.state.Cards.Count.ToString()).Replace("{player}", newValue).Replace("{pileName}", newValue2);
				UnitySingleton<UIManager>.instance.Show("Battle/InGameShowCards", LayerType.Popup, ViewTransitionType.Active, null, new InGameShowCardsPopup.ViewData
				{
					title = title,
					cardInfos = cardInfos,
					onHide = new System.Action(this.AfterReveal),
					timeout = ((BattleData.instance.liveMode == LiveMode.Replay) ? 10 : 0)
				}, LayerQueueType.Normal, "", 0.8f, false, null);
				return;
			}
			this.AfterReveal();
		}

		// Token: 0x06005966 RID: 22886 RVA: 0x000A0809 File Offset: 0x0009EA09
		private void AfterReveal()
		{
			base.ProcessActionsSequence(this.state.AfterCardRevelation, null, new System.Action(this.Finish));
		}
	}
}
