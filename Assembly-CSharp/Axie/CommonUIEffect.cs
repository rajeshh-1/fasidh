using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000900 RID: 2304
	public class CommonUIEffect : MonoBehaviour, UIEffect
	{
		// Token: 0x06006108 RID: 24840 RVA: 0x000BCCA6 File Offset: 0x000BAEA6
		private void Awake()
		{
			this.CheckRequireAlpha();
		}

		// Token: 0x06006109 RID: 24841 RVA: 0x000BCCB0 File Offset: 0x000BAEB0
		private void Update()
		{
			if (this.playingTransitions.Count > 0)
			{
				bool flag = false;
				foreach (TransitionData transitionData in this.playingTransitions)
				{
					transitionData.UpdateTarget(Mathf.Min(0.1f, Time.unscaledDeltaTime));
					if (transitionData.isDone)
					{
						flag = true;
					}
				}
				if (flag)
				{
					for (int i = this.playingTransitions.Count - 1; i >= 0; i--)
					{
						if (this.playingTransitions[i].isDone)
						{
							this.playingTransitions.RemoveAt(i);
						}
					}
					if (this.playingTransitions.Count == 0)
					{
						UnityAction unityAction = this.onceComplete;
						if (unityAction != null)
						{
							unityAction();
						}
						this.onceComplete = null;
					}
				}
			}
		}

		// Token: 0x0600610A RID: 24842 RVA: 0x000BCD8C File Offset: 0x000BAF8C
		public virtual void TransitionIn(UnityAction cb = null)
		{
			this.onceComplete = cb;
			this.CheckAndPlayTransition(this.fadeInTransitions);
		}

		// Token: 0x0600610B RID: 24843 RVA: 0x000BCDA1 File Offset: 0x000BAFA1
		public virtual void TransitionOut(UnityAction cb = null)
		{
			this.onceComplete = cb;
			this.CheckAndPlayTransition(this.fadeOutTransitions);
		}

		// Token: 0x0600610C RID: 24844 RVA: 0x000BCDB6 File Offset: 0x000BAFB6
		public void SetTransitionIn(List<TransitionData> t)
		{
			this.fadeInTransitions = t;
			this.CheckRequireAlpha();
		}

		// Token: 0x0600610D RID: 24845 RVA: 0x000BCDC5 File Offset: 0x000BAFC5
		public void SetTransitionOut(List<TransitionData> t)
		{
			this.fadeOutTransitions = t;
			this.CheckRequireAlpha();
		}

		// Token: 0x0600610E RID: 24846 RVA: 0x000BCDD4 File Offset: 0x000BAFD4
		private void CheckRequireAlpha()
		{
			bool flag = false;
			if (this.fadeInTransitions != null)
			{
				using (List<TransitionData>.Enumerator enumerator = this.fadeInTransitions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.transitionType == TransitionType.Alpha)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (this.fadeOutTransitions != null)
			{
				using (List<TransitionData>.Enumerator enumerator = this.fadeOutTransitions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.transitionType == TransitionType.Alpha)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (flag && base.gameObject.GetComponent<CanvasGroup>() == null)
			{
				base.gameObject.AddComponent<CanvasGroup>();
			}
		}

		// Token: 0x0600610F RID: 24847 RVA: 0x000BCEA8 File Offset: 0x000BB0A8
		public void ForceIn()
		{
			this.playingTransitions.Clear();
			if (this.fadeInTransitions != null)
			{
				foreach (TransitionData transitionData in this.fadeInTransitions)
				{
					transitionData.Play(base.gameObject);
					transitionData.ForceDone();
				}
			}
		}

		// Token: 0x06006110 RID: 24848 RVA: 0x000BCF18 File Offset: 0x000BB118
		public void ClearAllEffect()
		{
			foreach (TransitionData transitionData in this.playingTransitions)
			{
				transitionData.ForceDone();
			}
			this.playingTransitions.Clear();
		}

		// Token: 0x06006111 RID: 24849 RVA: 0x000BCF74 File Offset: 0x000BB174
		private void CheckAndPlayTransition(List<TransitionData> fx)
		{
			if (fx == null || fx.Count == 0)
			{
				UnityAction unityAction = this.onceComplete;
				if (unityAction != null)
				{
					unityAction();
				}
				this.onceComplete = null;
				return;
			}
			this.ClearAllEffect();
			foreach (TransitionData transitionData in fx)
			{
				transitionData.Play(base.gameObject);
				this.playingTransitions.Add(transitionData);
				transitionData.UpdateTarget(0f);
			}
		}

		// Token: 0x040021ED RID: 8685
		[SerializeField]
		protected List<TransitionData> fadeInTransitions;

		// Token: 0x040021EE RID: 8686
		[SerializeField]
		protected List<TransitionData> fadeOutTransitions;

		// Token: 0x040021EF RID: 8687
		protected UnityAction onceComplete;

		// Token: 0x040021F0 RID: 8688
		protected List<TransitionData> playingTransitions = new List<TransitionData>();
	}
}
