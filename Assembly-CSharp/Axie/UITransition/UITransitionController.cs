using System;
using System.Collections.Generic;
using System.Text;
using Core;
using EasyButtons;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x0200125B RID: 4699
	public class UITransitionController : MonoBehaviour
	{
		// Token: 0x06008ADB RID: 35547 RVA: 0x001460D1 File Offset: 0x001442D1
		private void OnEnable()
		{
			this.transitionJobs.ForEach(delegate(UITransitionJobs job)
			{
				if (job.TriggerType == UITransitionTriggerType.OnEnable)
				{
					job.GetSequenceJob().Start();
				}
			});
		}

		// Token: 0x06008ADC RID: 35548 RVA: 0x00146100 File Offset: 0x00144300
		public SequenceJobs GetTransitionJob(string transitionName)
		{
			UITransitionJobs uitransitionJobs = this.transitionJobs.Find((UITransitionJobs job) => job.TransitionName == transitionName);
			if (uitransitionJobs == null)
			{
				return null;
			}
			return uitransitionJobs.GetSequenceJob();
		}

		// Token: 0x06008ADD RID: 35549 RVA: 0x0014613C File Offset: 0x0014433C
		[Button]
		public void TriggerTransition(string transitionName)
		{
			SequenceJobs transitionJob = this.GetTransitionJob(transitionName);
			if (transitionJob == null)
			{
				return;
			}
			transitionJob.Start();
		}

		// Token: 0x06008ADE RID: 35550 RVA: 0x0014614F File Offset: 0x0014434F
		[Button]
		private void TestTransitionIn()
		{
			this.TriggerTestTransition("transition_in");
		}

		// Token: 0x06008ADF RID: 35551 RVA: 0x0014615C File Offset: 0x0014435C
		[Button]
		private void TestTransitionOut()
		{
			this.TriggerTestTransition("transition_out");
		}

		// Token: 0x06008AE0 RID: 35552 RVA: 0x0014616C File Offset: 0x0014436C
		private void TriggerTestTransition(string transitionName)
		{
			UITransitionJobs uitransitionJobs = this.transitionJobs.Find((UITransitionJobs job) => job.TransitionName == transitionName);
			Array.FindAll<Job>(uitransitionJobs.Jobs, (Job job) => job.GetType() == typeof(PlayTransitionJob));
			uitransitionJobs.GetSequenceJob().Start();
		}

		// Token: 0x06008AE1 RID: 35553 RVA: 0x001461D4 File Offset: 0x001443D4
		[Button]
		private void PrintAllUIElements()
		{
			UITransitionElement[] componentsInChildren = base.GetComponentsInChildren<UITransitionElement>(true);
			new List<UITransitionSheetRow>();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Relative Paths: ");
			foreach (UITransitionElement uitransitionElement in componentsInChildren)
			{
				stringBuilder.AppendLine(this.GetRelativePath(uitransitionElement.transform));
			}
			Debug.LogWarning(stringBuilder.ToString());
		}

		// Token: 0x06008AE2 RID: 35554 RVA: 0x00146234 File Offset: 0x00144434
		private string GetRelativePath(Transform child)
		{
			string text = child.name;
			Transform parent = child.parent;
			while (parent != null && parent != base.transform)
			{
				text = parent.name + "/" + text;
				parent = parent.parent;
			}
			return text;
		}

		// Token: 0x040041E3 RID: 16867
		[SerializeField]
		private List<UITransitionJobs> transitionJobs;
	}
}
