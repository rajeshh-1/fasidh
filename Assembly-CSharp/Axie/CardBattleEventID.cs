using System;

namespace Axie
{
	// Token: 0x02000820 RID: 2080
	public enum CardBattleEventID
	{
		// Token: 0x04001D93 RID: 7571
		None,
		// Token: 0x04001D94 RID: 7572
		FocusingCard,
		// Token: 0x04001D95 RID: 7573
		OnPickCard,
		// Token: 0x04001D96 RID: 7574
		OnPickCardResponse,
		// Token: 0x04001D97 RID: 7575
		OnGainFocusCard,
		// Token: 0x04001D98 RID: 7576
		OnLoseFocusCard,
		// Token: 0x04001D99 RID: 7577
		OnCardEffect,
		// Token: 0x04001D9A RID: 7578
		OnCardChangeHint,
		// Token: 0x04001D9B RID: 7579
		OnSetFighterHP,
		// Token: 0x04001D9C RID: 7580
		OnSetFighterShield,
		// Token: 0x04001D9D RID: 7581
		OnSetFighterStatuses,
		// Token: 0x04001D9E RID: 7582
		OnSetFighterIntents,
		// Token: 0x04001D9F RID: 7583
		OnNonFighterStatuses,
		// Token: 0x04001DA0 RID: 7584
		OnShowingGameOver,
		// Token: 0x04001DA1 RID: 7585
		OnUpdateEnergy,
		// Token: 0x04001DA2 RID: 7586
		OnPlayerInputError,
		// Token: 0x04001DA3 RID: 7587
		OnSurrenderBattle,
		// Token: 0x04001DA4 RID: 7588
		ActiveSelectFighter,
		// Token: 0x04001DA5 RID: 7589
		OnSelectFighter,
		// Token: 0x04001DA6 RID: 7590
		BlockTouch,
		// Token: 0x04001DA7 RID: 7591
		UnblockTouch,
		// Token: 0x04001DA8 RID: 7592
		OnHoverEndturn,
		// Token: 0x04001DA9 RID: 7593
		RevealStatus,
		// Token: 0x04001DAA RID: 7594
		BattleNotification,
		// Token: 0x04001DAB RID: 7595
		CursorChange,
		// Token: 0x04001DAC RID: 7596
		OnSettingChanged,
		// Token: 0x04001DAD RID: 7597
		ShowHistory,
		// Token: 0x04001DAE RID: 7598
		PointerTargeting,
		// Token: 0x04001DAF RID: 7599
		ChangeCardVisualState,
		// Token: 0x04001DB0 RID: 7600
		SendDirectMessage,
		// Token: 0x04001DB1 RID: 7601
		ReceiveDirectMessage
	}
}
