using System;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001250 RID: 4688
	[Serializable]
	public class SetCanvasGroupValueJob : Job
	{
		// Token: 0x06008ABB RID: 35515 RVA: 0x00145E54 File Offset: 0x00144054
		protected override void Execute()
		{
			foreach (SetCanvasGroupValueJob.Target target in this.targets)
			{
				if (target != null)
				{
					if (target.setType == SetCanvasGroupValueJob.SetType.Self)
					{
						CanvasGroup canvasGroup;
						if (target.transform.TryGetComponent<CanvasGroup>(out canvasGroup))
						{
							this.SetCanvasGroupValue(canvasGroup, target);
						}
					}
					else if (target.setType == SetCanvasGroupValueJob.SetType.Children)
					{
						foreach (CanvasGroup canvasGroup2 in target.transform.GetComponentsInChildren<CanvasGroup>())
						{
							this.SetCanvasGroupValue(canvasGroup2, target);
						}
					}
				}
			}
		}

		// Token: 0x06008ABC RID: 35516 RVA: 0x00145ED7 File Offset: 0x001440D7
		private void SetCanvasGroupValue(CanvasGroup canvasGroup, SetCanvasGroupValueJob.Target target)
		{
			canvasGroup.alpha = target.alpha;
			canvasGroup.interactable = target.interactable;
		}

		// Token: 0x040041CA RID: 16842
		[SerializeField]
		private SetCanvasGroupValueJob.Target[] targets;

		// Token: 0x02001251 RID: 4689
		[Serializable]
		public enum SetType
		{
			// Token: 0x040041CC RID: 16844
			Self,
			// Token: 0x040041CD RID: 16845
			Children
		}

		// Token: 0x02001252 RID: 4690
		[Serializable]
		public class Target
		{
			// Token: 0x040041CE RID: 16846
			public SetCanvasGroupValueJob.SetType setType;

			// Token: 0x040041CF RID: 16847
			public Transform transform;

			// Token: 0x040041D0 RID: 16848
			public float alpha;

			// Token: 0x040041D1 RID: 16849
			public bool interactable;
		}
	}
}
