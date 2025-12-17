using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000873 RID: 2163
	public class BattleText : MonoBehaviour
	{
		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06005E28 RID: 24104 RVA: 0x000B30AF File Offset: 0x000B12AF
		// (set) Token: 0x06005E29 RID: 24105 RVA: 0x000B30BC File Offset: 0x000B12BC
		public Color color
		{
			get
			{
				return this.text.color;
			}
			set
			{
				this.text.color = value;
			}
		}

		// Token: 0x06005E2A RID: 24106 RVA: 0x000B30CC File Offset: 0x000B12CC
		public void SetContent(string content, BattleText.Template template)
		{
			this.crit.SafeActive(template == BattleText.Template.Crit);
			Material material;
			if (template == BattleText.Template.Crit)
			{
				material = this.critMaterial;
			}
			else
			{
				material = this.defaultMaterial;
			}
			Material material2 = material;
			this.text.text = string.Concat(new string[]
			{
				"<font=\"NotoSans-Bold SDF\" material=\"",
				material2.name,
				"\">",
				content,
				"</font>"
			});
		}

		// Token: 0x06005E2B RID: 24107 RVA: 0x000B3139 File Offset: 0x000B1339
		public void SetTransitionMode(int mode = 0, float delay = 0f)
		{
			this.transitionMode = mode;
			if (delay <= 0f)
			{
				this.SetAlpha(1f);
				this.DoTransition();
				return;
			}
			this.SetAlpha(0f);
			base.Invoke("DoTransition", delay);
		}

		// Token: 0x06005E2C RID: 24108 RVA: 0x000B3173 File Offset: 0x000B1373
		private void OnEnable()
		{
			this.canvasGroup.SafeActive(true);
		}

		// Token: 0x06005E2D RID: 24109 RVA: 0x000B3181 File Offset: 0x000B1381
		private void OnDisable()
		{
			this.canvasGroup.SafeActive(false);
		}

		// Token: 0x06005E2E RID: 24110 RVA: 0x000B318F File Offset: 0x000B138F
		private void SetAlpha(float alpha)
		{
			this.canvasGroup.alpha = alpha;
		}

		// Token: 0x06005E2F RID: 24111 RVA: 0x000B31A0 File Offset: 0x000B13A0
		private void DoTransition()
		{
			int num = this.transitionMode;
			if (num == 1)
			{
				this.MakeJumpText(1.5625f);
				return;
			}
			if (num != 2)
			{
				this.PunchUp(1.5625f);
				return;
			}
			this.PunchExplode(1.5625f);
		}

		// Token: 0x06005E30 RID: 24112 RVA: 0x000B31E4 File Offset: 0x000B13E4
		private void PunchUp(float height)
		{
			float t = 0f;
			this.SetAlpha(t);
			base.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			Vector3 pos = base.gameObject.transform.position;
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => t, delegate(float x)
			{
				t = x;
				float num;
				if (t < 0.3f)
				{
					num = t / 0.3f;
				}
				else if (t < 0.5f)
				{
					num = 1f;
				}
				else
				{
					num = 1f - (t - 0.5f) / 0.5f;
				}
				this.SetAlpha(num);
				float num2 = 0.5f + num / 2f;
				this.transform.localScale = new Vector3(num2, num2, 1f);
				this.gameObject.transform.position = pos + new Vector3(0f, t * height, 0f);
			}, 1f, 2f);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, new TweenCallback(delegate()
			{
				this.gameObject.SetActive(false);
			}));
			tweenerCore.Play<TweenerCore<float, float, FloatOptions>>();
		}

		// Token: 0x06005E31 RID: 24113 RVA: 0x000B32A0 File Offset: 0x000B14A0
		private void PunchExplode(float height)
		{
			base.gameObject.transform.localScale = Vector3.one;
			Tweener t = base.gameObject.transform.DOPunchScale(Vector3.one, 0.2f, 2, 0.5f);
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = base.gameObject.transform.DOMoveY(base.gameObject.transform.position.y + height, 1f, false).SetEase(Ease.OutSine);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, new TweenCallback(delegate()
			{
				base.gameObject.SetActive(false);
			}));
			t.Play<Tweener>();
			tweenerCore.Play<TweenerCore<Vector3, Vector3, VectorOptions>>();
		}

		// Token: 0x06005E32 RID: 24114 RVA: 0x000B3348 File Offset: 0x000B1548
		private void MakeJumpText(float height)
		{
			base.gameObject.transform.localScale = Vector3.one;
			Vector3 b = new Vector3((float)UnityEngine.Random.Range(-120, 120) / 64f, 0f, 0f);
			Sequence sequence = base.gameObject.transform.DOJump(base.gameObject.transform.position + b, height, 1, 1f, false);
			sequence.onComplete = (TweenCallback)Delegate.Combine(sequence.onComplete, new TweenCallback(delegate()
			{
				base.gameObject.SetActive(false);
			}));
			sequence.Play<Sequence>();
		}

		// Token: 0x04001F7F RID: 8063
		public CanvasGroup canvasGroup;

		// Token: 0x04001F80 RID: 8064
		public TextMeshProUGUI text;

		// Token: 0x04001F81 RID: 8065
		public GameObject crit;

		// Token: 0x04001F82 RID: 8066
		private int transitionMode = -1;

		// Token: 0x04001F83 RID: 8067
		public Material critMaterial;

		// Token: 0x04001F84 RID: 8068
		public Material defaultMaterial;

		// Token: 0x02000874 RID: 2164
		public enum Template
		{
			// Token: 0x04001F86 RID: 8070
			None,
			// Token: 0x04001F87 RID: 8071
			Crit
		}
	}
}
