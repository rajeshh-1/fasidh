using System;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A4B RID: 2635
	public class BaseLoadingView : BaseUIView
	{
		// Token: 0x06006541 RID: 25921 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void SetLeftTeam(TeamData teamData)
		{
		}

		// Token: 0x06006542 RID: 25922 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void SetRightTeam(TeamData teamData)
		{
		}

		// Token: 0x06006543 RID: 25923 RVA: 0x000CBF8D File Offset: 0x000CA18D
		public virtual void SetCancelable(bool cancelable)
		{
			this.buttonCancel.SafeInteractable(cancelable);
		}

		// Token: 0x06006544 RID: 25924 RVA: 0x000CBF9B File Offset: 0x000CA19B
		public virtual void Cancel()
		{
			BaseLoadingView.ViewData viewData = this.viewData;
			if (viewData == null)
			{
				return;
			}
			Action onCancel = viewData.onCancel;
			if (onCancel == null)
			{
				return;
			}
			onCancel();
		}

		// Token: 0x06006545 RID: 25925 RVA: 0x000CBFB8 File Offset: 0x000CA1B8
		private void Update()
		{
			if (Math.Abs(this.currentProcess - this.targetProcess) > 1E-45f)
			{
				this.currentProcess = Mathf.MoveTowards(this.currentProcess, this.targetProcess + 0.005f, Time.deltaTime * 0.4f);
				this.SetProcess(this.currentProcess);
			}
		}

		// Token: 0x06006546 RID: 25926 RVA: 0x000CC013 File Offset: 0x000CA213
		public virtual BaseLoadingView SetTargetProcess(float process)
		{
			this.targetProcess = process;
			return this;
		}

		// Token: 0x06006547 RID: 25927 RVA: 0x000CC01D File Offset: 0x000CA21D
		public virtual BaseLoadingView SetProcess(float p)
		{
			this.currentProcess = p;
			return this;
		}

		// Token: 0x040026AD RID: 9901
		public Button buttonCancel;

		// Token: 0x040026AE RID: 9902
		public float targetProcess;

		// Token: 0x040026AF RID: 9903
		public float currentProcess;

		// Token: 0x040026B0 RID: 9904
		protected BaseLoadingView.ViewData viewData;

		// Token: 0x02000A4C RID: 2636
		public class ViewData
		{
			// Token: 0x040026B1 RID: 9905
			public TeamData leftTeam;

			// Token: 0x040026B2 RID: 9906
			public TeamData rightTeam;

			// Token: 0x040026B3 RID: 9907
			public Action onCancel;
		}
	}
}
