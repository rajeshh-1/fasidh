using System;
using System.Collections;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200075C RID: 1884
	public class EnergyGainProcessor : StateProcessor<Origin.State.Action.EnergyGain>
	{
		// Token: 0x06005978 RID: 22904 RVA: 0x000A0B04 File Offset: 0x0009ED04
		public override void Process(Origin.State.Action.EnergyGain _state, Action<Origin.State.Action.EnergyGain> _onComplete)
		{
			base.Process(_state, _onComplete);
			if (this.state.AncientCount > 0)
			{
				base.StartCoroutine(this.WaitProcess(0f));
				return;
			}
			float num = float.MinValue;
			for (int i = ActionProcessor.archivedActions.Count - 1; i >= 0; i--)
			{
				ActionProcessor actionProcessor = ActionProcessor.archivedActions[i];
				if (actionProcessor.state.CardPlayVariant != null)
				{
					num = actionProcessor.finishedTime;
					break;
				}
			}
			float num2 = Time.realtimeSinceStartup - num;
			float delay = HttpConstants.Current.battleSpeed.enegyGain - num2;
			base.StartCoroutine(this.WaitProcess(delay));
		}

		// Token: 0x06005979 RID: 22905 RVA: 0x000A0BA4 File Offset: 0x0009EDA4
		private IEnumerator WaitProcess(float delay)
		{
			if (delay > 1E-45f)
			{
				yield return new WaitForSeconds(delay);
			}
			base.ProcessActionsSequence(this.state.BeforeGain, null, delegate
			{
				base.ProcessActionsSequence(this.state.Gain, null, delegate
				{
					base.ProcessActionsSequence(this.state.AfterGain, null, new System.Action(this.Finish));
				});
			});
			yield break;
		}
	}
}
