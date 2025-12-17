using System;
using System.Collections.Generic;
using Axie.Vfx;
using Core;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200077F RID: 1919
	public class SwapFighterProcessor : StateProcessor<Origin.State.Action.SwapFighter>
	{
		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06005A1F RID: 23071 RVA: 0x0009FA8F File Offset: 0x0009DC8F
		private static LogChannel Logger
		{
			get
			{
				return Log.Get("Battle");
			}
		}

		// Token: 0x06005A20 RID: 23072 RVA: 0x000A2E58 File Offset: 0x000A1058
		public override void Process(Origin.State.Action.SwapFighter _state, Action<Origin.State.Action.SwapFighter> _onComplete)
		{
			base.Process(_state, _onComplete);
			if (this.state.IsBlocked)
			{
				this.Finish();
				return;
			}
			int fighterInfex = (int)this.state.FighterIndex;
			int position = (int)this.state.DestinationIndex;
			FighterState fighterState = base.battleState.Fighters[fighterInfex];
			int oldPos = (int)fighterState.Position;
			System.Action <>9__3;
			System.Action <>9__2;
			System.Action <>9__1;
			base.ProcessActionsSequence(this.state.BeforeSwapFighter, null, delegate
			{
				this.ShowVfxAtSpawnPoint(fighterInfex, oldPos, "buff_apply");
				MonoBehaviour <>4__this = this;
				float seconds = 0.2f;
				System.Action action;
				if ((action = <>9__1) == null)
				{
					action = (<>9__1 = delegate()
					{
						StateProcessor<Origin.State.Action.SwapFighter> <>4__this2 = this;
						IList<Origin.State.Action> theSwapFighter = this.state.TheSwapFighter;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__2) == null)
						{
							onFinish = (<>9__2 = delegate()
							{
								this.controller.SwapFighter(fighterInfex, position);
								StateProcessor<Origin.State.Action.SwapFighter> <>4__this3 = this;
								IList<Origin.State.Action> afterSwapFighter = this.state.AfterSwapFighter;
								Origin.State.Action current2 = null;
								System.Action onFinish2;
								if ((onFinish2 = <>9__3) == null)
								{
									onFinish2 = (<>9__3 = delegate()
									{
										this.ShowVfxAtSpawnPoint(fighterInfex, position, "summon_on_cast");
										this.Finish();
									});
								}
								<>4__this3.ProcessActionsSequence(afterSwapFighter, current2, onFinish2);
							});
						}
						<>4__this2.ProcessActionsSequence(theSwapFighter, current, onFinish);
					});
				}
				<>4__this.RunAfterSeconds(seconds, action);
			});
		}

		// Token: 0x06005A21 RID: 23073 RVA: 0x000A2EF4 File Offset: 0x000A10F4
		public void ShowVfxAtSpawnPoint(int fighterIndex, int position, string buffId)
		{
			SpawnPoint spawnPoint = this.controller.GetSpawnPoint(fighterIndex, position);
			if (spawnPoint != null)
			{
				BuffEffect.PlayBuff(spawnPoint.gameObject, buffId, null);
			}
		}
	}
}
