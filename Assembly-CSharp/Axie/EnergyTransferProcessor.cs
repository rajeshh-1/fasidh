using System;
using AxieCore.Singleton;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000760 RID: 1888
	public class EnergyTransferProcessor : StateProcessor<Origin.State.Action.EnergyTransfer>
	{
		// Token: 0x0600598B RID: 22923 RVA: 0x000A0D78 File Offset: 0x0009EF78
		public override void Process(Origin.State.Action.EnergyTransfer _state, Action<Origin.State.Action.EnergyTransfer> _onComplete)
		{
			base.Process(_state, _onComplete);
			this.endPlayer = this.controller.playerInfos[(int)this.state.ToPlayerIndex];
			base.ProcessActionsSequence(this.state.BeforeTransfer, null, new System.Action(this.StartProjectile));
		}

		// Token: 0x0600598C RID: 22924 RVA: 0x000A0DCC File Offset: 0x0009EFCC
		private void StartProjectile()
		{
			this.ShowEnergy();
			base.ProcessActionsSequence(this.state.Transfer, null, delegate
			{
				base.ProcessActionsSequence(this.state.AfterTransfer, null, new System.Action(this.Finish));
			});
		}

		// Token: 0x0600598D RID: 22925 RVA: 0x000A0DF4 File Offset: 0x0009EFF4
		private void ShowEnergy()
		{
			if (!this.state.IsBlocked && this.state.EnergyAmount > 0)
			{
				UnitySingleton<BattleTextManager>.instance.SpawnText(string.Format("{0}", this.state.EnergyAmount), Color.green, this.endPlayer.energyText.transform.position, BattleText.Template.None, 0, 0f, false);
			}
		}

		// Token: 0x04001A87 RID: 6791
		private BattlePlayerInfo endPlayer;
	}
}
