using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000836 RID: 2102
	[RequireComponent(typeof(FighterFigure))]
	public class FighterHighlightReceiver : MonoBehaviour
	{
		// Token: 0x06005CE9 RID: 23785 RVA: 0x000AEA2A File Offset: 0x000ACC2A
		private void Awake()
		{
			if (this.fighter == null)
			{
				this.fighter = base.GetComponent<FighterFigure>();
			}
		}

		// Token: 0x06005CEA RID: 23786 RVA: 0x000AEA46 File Offset: 0x000ACC46
		private void Reset()
		{
			if (this.fighter.targetHighlight)
			{
				this.fighter.targetHighlight.SetHover(false);
			}
			this.state = FighterHighlightReceiver.State.Normal;
		}

		// Token: 0x06005CEB RID: 23787 RVA: 0x000AEA72 File Offset: 0x000ACC72
		private void Start()
		{
			this.RegisterCardBattleListener(CardBattleEventID.OnGainFocusCard, delegate(object param)
			{
				this.OnHighlightAxieEvent((string)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnLoseFocusCard, delegate(object param)
			{
				this.OffHighlightAxieEvent((string)param);
			});
		}

		// Token: 0x06005CEC RID: 23788 RVA: 0x000AEA9A File Offset: 0x000ACC9A
		private void OnHighlightAxieEvent(string id)
		{
			if (this.state != FighterHighlightReceiver.State.Normal)
			{
				return;
			}
			RustFighterInfo fighterInfo = this.fighter.fighterInfo;
			if (id == ((fighterInfo != null) ? fighterInfo.packedId : null))
			{
				this.state = FighterHighlightReceiver.State.Highlight;
				this.Hightlight();
			}
		}

		// Token: 0x06005CED RID: 23789 RVA: 0x000AEAD1 File Offset: 0x000ACCD1
		private void OffHighlightAxieEvent(string id)
		{
			if (!(id == "all"))
			{
				RustFighterInfo fighterInfo = this.fighter.fighterInfo;
				if (!(id == ((fighterInfo != null) ? fighterInfo.packedId : null)))
				{
					return;
				}
			}
			this.Reset();
		}

		// Token: 0x06005CEE RID: 23790 RVA: 0x000AEB05 File Offset: 0x000ACD05
		private void Hightlight()
		{
			if (this.fighter.targetHighlight)
			{
				this.fighter.targetHighlight.SetHover(true);
			}
		}

		// Token: 0x04001E0C RID: 7692
		public FighterFigure fighter;

		// Token: 0x04001E0D RID: 7693
		private FighterHighlightReceiver.State state;

		// Token: 0x02000837 RID: 2103
		public enum State
		{
			// Token: 0x04001E0F RID: 7695
			Normal,
			// Token: 0x04001E10 RID: 7696
			Highlight
		}
	}
}
