using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Origin.State;
using Steit.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200074D RID: 1869
	public class BloodMoonCurseProcessor : StateProcessor<Origin.State.Action.BloodMoonCurse>
	{
		// Token: 0x06005925 RID: 22821 RVA: 0x0009F084 File Offset: 0x0009D284
		public override void Process(Origin.State.Action.BloodMoonCurse _attack, Action<Origin.State.Action.BloodMoonCurse> _onComplete)
		{
			base.Process(_attack, _onComplete);
			if (!this.controller.bgBloodMoon.gameObject.activeSelf)
			{
				this.CheckPlayBloodMoonMusic();
			}
			this.controller.bgBloodMoon.SafeActive(true);
			this.delayFinish = HttpConstants.Current.battleSpeed.bloodmoonDuration;
			base.ProcessActionsSequence(this.state.Curse, null, new System.Action(this.Finish));
		}

		// Token: 0x06005926 RID: 22822 RVA: 0x0009F0FC File Offset: 0x0009D2FC
		private void CheckPlayBloodMoonMusic()
		{
			BattleBGMusicConfig battleBGMusicConfig = Locators.DataSystem.Get<BattleBGMusicConfig>(null);
			if (battleBGMusicConfig.bloodmoonMusic.IsOk())
			{
				UnitySingleton<AudioManager>.instance.PlayMusic(battleBGMusicConfig.bloodmoonMusic, false);
			}
		}

		// Token: 0x06005927 RID: 22823 RVA: 0x0009F134 File Offset: 0x0009D334
		private void ShowVfxV1()
		{
			List<IState> source = (from x in this.state.Curse.SelectMany((Origin.State.Action x) => x.GetChildrenActions())
			where x != null
			select x).ToList<IState>();
			List<Origin.State.Action.Damage> list = (from x in source
			select x as Origin.State.Action.Damage into x
			where x != null
			select x).ToList<Origin.State.Action.Damage>();
			List<Origin.State.Action.HpRemoval> list2 = (from x in source
			select x as Origin.State.Action.HpRemoval into x
			where x != null
			select x).ToList<Origin.State.Action.HpRemoval>();
			foreach (Origin.State.Action.Damage damage in list)
			{
				if (damage.OutputDamage != 0U)
				{
					FighterState fighterState = base.battleState.Fighters[(int)damage.TargetFighterIndex];
					if (fighterState != null)
					{
						FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
						if (!(fighterView == null))
						{
							Vector3 v = fighterView.transform.position + new Vector3(0f, 0.5f, 0f);
							UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/LightningStrikeSharpRed", v, 0, 1f, 1f, 0f);
						}
					}
				}
			}
			foreach (Origin.State.Action.HpRemoval hpRemoval in list2)
			{
				if (hpRemoval.RemovedAmount != 0U)
				{
					FighterState fighterState2 = base.battleState.Fighters[(int)hpRemoval.TargetFighterIndex];
					if (fighterState2 != null)
					{
						FighterFigure fighterView2 = this.controller.GetFighterView(fighterState2.FighterId);
						if (!(fighterView2 == null))
						{
							Vector3 v2 = fighterView2.transform.position + new Vector3(0f, 0.5f, 0f);
							UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/LightningStrikeSharpRed", v2, 0, 1f, 1f, 0f);
						}
					}
				}
			}
			if (list2.Count == 0 && list.Count == 0)
			{
				foreach (FighterState fighterState3 in (from x in base.battleState.Fighters
				where x.IsAlive && (x.Info.IsAxie() || x.Info.IsChimera())
				select x).ToList<FighterState>())
				{
					FighterFigure fighterView3 = this.controller.GetFighterView(fighterState3.FighterId);
					if (!(fighterView3 == null))
					{
						Vector3 v3 = fighterView3.transform.position + new Vector3(0f, 0.5f, 0f);
						UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/LightningStrikeSharpRed", v3, 0, 1f, 1f, 0f);
					}
				}
			}
		}
	}
}
