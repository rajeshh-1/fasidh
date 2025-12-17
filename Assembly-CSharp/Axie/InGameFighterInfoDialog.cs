using System;
using System.Collections.Generic;
using Origin.State;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000838 RID: 2104
	public class InGameFighterInfoDialog : BaseUIView
	{
		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06005CF2 RID: 23794 RVA: 0x000AEB46 File Offset: 0x000ACD46
		// (set) Token: 0x06005CF3 RID: 23795 RVA: 0x000AEB4E File Offset: 0x000ACD4E
		public bool EnableTimmer { get; set; } = true;

		// Token: 0x06005CF4 RID: 23796 RVA: 0x000AEB58 File Offset: 0x000ACD58
		protected virtual void Update()
		{
			this.tmpTimer.SafeText((int)this.controller.battleState.turnRemainTime);
			this.tmpTimer.SafeActive(this.EnableTimmer && this.controller.battleState.turnRemainTime > 0f);
		}

		// Token: 0x06005CF5 RID: 23797 RVA: 0x000AEBB4 File Offset: 0x000ACDB4
		private void Awake()
		{
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterHP, delegate(object param)
			{
				this.OnSetFighterHp((SetAxieHPParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterShield, delegate(object param)
			{
				this.OnSetFighterShield((SetCharacterShieldParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterStatuses, delegate(object param)
			{
				this.OnSetFighterStatuses((SetAllBuffsParam)param);
			});
			this.controller = UnityEngine.Object.FindObjectOfType<BattleController>();
		}

		// Token: 0x06005CF6 RID: 23798 RVA: 0x000AEC07 File Offset: 0x000ACE07
		private void OnSetFighterHp(SetAxieHPParam param)
		{
			if (string.CompareOrdinal(this.fighter.FighterId, param.fighterId) == 0)
			{
				this.OnBeforeShow(this.fighter);
			}
		}

		// Token: 0x06005CF7 RID: 23799 RVA: 0x000AEC2D File Offset: 0x000ACE2D
		private void OnSetFighterShield(SetCharacterShieldParam param)
		{
			if (string.CompareOrdinal(this.fighter.FighterId, param.fighterId) == 0)
			{
				this.OnBeforeShow(this.fighter);
			}
		}

		// Token: 0x06005CF8 RID: 23800 RVA: 0x000AEC53 File Offset: 0x000ACE53
		private void OnSetFighterStatuses(SetAllBuffsParam param)
		{
			if (string.CompareOrdinal(this.fighter.FighterId, param.fighterId) == 0)
			{
				this.OnBeforeShow(this.fighter);
			}
		}

		// Token: 0x04001E11 RID: 7697
		public FighterState fighter;

		// Token: 0x04001E12 RID: 7698
		public DynamicAxieFigure dynamicAxieFigure;

		// Token: 0x04001E13 RID: 7699
		public SpineRenderer spineRenderer;

		// Token: 0x04001E14 RID: 7700
		public List<StatusView> poolStatuses = new List<StatusView>();

		// Token: 0x04001E15 RID: 7701
		public List<CommonCard> poolCards = new List<CommonCard>();

		// Token: 0x04001E16 RID: 7702
		public List<PartTypeView> partTypeViews = new List<PartTypeView>();

		// Token: 0x04001E17 RID: 7703
		public TextMeshProUGUI tmpTimer;

		// Token: 0x04001E18 RID: 7704
		private BattleController controller;
	}
}
