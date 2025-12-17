using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000916 RID: 2326
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class BalloonTextController : MonoBehaviour
	{
		// Token: 0x06006176 RID: 24950 RVA: 0x000BE714 File Offset: 0x000BC914
		private void Awake()
		{
			this.OnValidate();
			this.msg.text = "";
			base.enabled = false;
			this.animationCurve = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0.5f),
				new Keyframe(0.2f, 1.1f),
				new Keyframe(0.7f, 1f),
				new Keyframe(1f, 0f)
			});
			this.animationCurve.SmoothTangents(1, 0.5f);
			this.animationCurve.SmoothTangents(2, 0.5f);
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x000BE7CC File Offset: 0x000BC9CC
		private void Update()
		{
			this.lifeTime -= Time.unscaledDeltaTime;
			float num = (2f - this.lifeTime) / 2f;
			if (num >= 1f)
			{
				base.enabled = false;
			}
			float num2 = this.animationCurve.Evaluate(num);
			this.canvasGroup.alpha = num2;
			base.transform.localScale = Vector3.one * num2;
		}

		// Token: 0x06006178 RID: 24952 RVA: 0x000BE83C File Offset: 0x000BCA3C
		private void OnValidate()
		{
			if (this.msg == null)
			{
				this.msg = base.gameObject.GetComponent<TextMeshProUGUI>();
			}
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.gameObject.GetComponent<CanvasGroup>();
			}
		}

		// Token: 0x06006179 RID: 24953 RVA: 0x000BE87C File Offset: 0x000BCA7C
		public void SetText(string text)
		{
			this.SetText(text, Color.white);
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x000BE88A File Offset: 0x000BCA8A
		public void SetText(string text, Color color)
		{
			this.msg.text = text;
			this.msg.color = color;
			if (!base.enabled)
			{
				base.enabled = true;
			}
			this.lifeTime = 2f;
		}

		// Token: 0x0400223D RID: 8765
		private const float MaxLifeTime = 2f;

		// Token: 0x0400223E RID: 8766
		public CanvasGroup canvasGroup;

		// Token: 0x0400223F RID: 8767
		public TextMeshProUGUI msg;

		// Token: 0x04002240 RID: 8768
		private AnimationCurve animationCurve;

		// Token: 0x04002241 RID: 8769
		private float lifeTime;
	}
}
