using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000909 RID: 2313
	[Serializable]
	public class TransitionData
	{
		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x0600612B RID: 24875 RVA: 0x000BD52C File Offset: 0x000BB72C
		// (set) Token: 0x0600612C RID: 24876 RVA: 0x000BD534 File Offset: 0x000BB734
		public float t { get; set; }

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x0600612D RID: 24877 RVA: 0x000BD53D File Offset: 0x000BB73D
		// (set) Token: 0x0600612E RID: 24878 RVA: 0x000BD545 File Offset: 0x000BB745
		public bool isDone { get; set; }

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x0600612F RID: 24879 RVA: 0x000BD550 File Offset: 0x000BB750
		public float ft
		{
			get
			{
				if (this.moveBack && this.t > this.delay + this.duration)
				{
					return this.animationCurve.Evaluate(Mathf.Max(0f, 2f * this.duration - (this.t - this.delay)) * 1f / this.duration);
				}
				return this.animationCurve.Evaluate(Mathf.Max(0f, this.t - this.delay) * 1f / this.duration);
			}
		}

		// Token: 0x06006130 RID: 24880 RVA: 0x000BD5E8 File Offset: 0x000BB7E8
		public static TransitionData NewAlphaTransition(float start, float end, float duration, bool moveBack = false, float delay = 0f)
		{
			return new TransitionData
			{
				transitionType = TransitionType.Alpha,
				animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f),
				beginFloat = start,
				targetFloat = end,
				duration = duration,
				delay = delay,
				moveBack = moveBack,
				isDone = true
			};
		}

		// Token: 0x06006131 RID: 24881 RVA: 0x000BD64C File Offset: 0x000BB84C
		public static TransitionData NewScaleTransition(float start, float end, float duration, bool moveBack = false, float delay = 0f)
		{
			return new TransitionData
			{
				transitionType = TransitionType.Scale,
				animationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f),
				beginFloat = start,
				targetFloat = end,
				duration = duration,
				delay = delay,
				moveBack = moveBack,
				isDone = true
			};
		}

		// Token: 0x06006132 RID: 24882 RVA: 0x000BD6B0 File Offset: 0x000BB8B0
		public static TransitionData NewMoveTransition(Vector2 start, Vector2 end, float duration, bool moveBack = false, float delay = 0f)
		{
			return new TransitionData
			{
				transitionType = TransitionType.Move,
				animationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f),
				beginVector2 = start,
				targetVector2 = end,
				duration = duration,
				delay = delay,
				moveBack = moveBack,
				isDone = true
			};
		}

		// Token: 0x06006133 RID: 24883 RVA: 0x000BD713 File Offset: 0x000BB913
		public float GetCurrentFloatValue()
		{
			return Mathf.Lerp(this.beginFloat, this.targetFloat, this.ft);
		}

		// Token: 0x06006134 RID: 24884 RVA: 0x000BD72C File Offset: 0x000BB92C
		public Color GetCurrentColorValue()
		{
			return Color.Lerp(this.beginColor, this.targetColor, this.ft);
		}

		// Token: 0x06006135 RID: 24885 RVA: 0x000BD745 File Offset: 0x000BB945
		public Vector2 GetCurrentVector2Value()
		{
			return Vector2.Lerp(this.beginVector2, this.targetVector2, this.ft);
		}

		// Token: 0x06006136 RID: 24886 RVA: 0x000BD760 File Offset: 0x000BB960
		public void Play(GameObject target)
		{
			this.rectTransform = target.GetComponent<RectTransform>();
			if (this.rectTransform == null)
			{
				this.isDone = true;
				return;
			}
			this.target = target;
			this.uiImage = target.GetComponent<Image>();
			this.rawImage = target.GetComponent<RawImage>();
			this.canvasGroup = target.GetComponent<CanvasGroup>();
			this.t = 0f;
			this.isDone = false;
		}

		// Token: 0x06006137 RID: 24887 RVA: 0x000BD7CC File Offset: 0x000BB9CC
		public void ForceDone()
		{
			if (this.isDone)
			{
				return;
			}
			if (this.moveBack)
			{
				this.t = this.duration * 2f + this.delay;
				this.isDone = true;
			}
			else
			{
				this.t = this.duration + this.delay;
				this.isDone = true;
			}
			this.SetValueToTarget();
		}

		// Token: 0x06006138 RID: 24888 RVA: 0x000BD82C File Offset: 0x000BBA2C
		public void UpdateTarget(float dtTime)
		{
			if (this.isDone)
			{
				return;
			}
			this.t += dtTime;
			if (this.moveBack)
			{
				if (this.t >= this.duration * 2f + this.delay)
				{
					this.t = this.duration * 2f + this.delay;
					this.isDone = true;
				}
			}
			else if (this.t >= this.duration + this.delay)
			{
				this.t = this.duration + this.delay;
				this.isDone = true;
			}
			if (this.t < this.delay)
			{
				return;
			}
			this.SetValueToTarget();
		}

		// Token: 0x06006139 RID: 24889 RVA: 0x000BD8DC File Offset: 0x000BBADC
		private void SetValueToTarget()
		{
			switch (this.transitionType)
			{
			case TransitionType.Color:
			{
				Color currentColorValue = this.GetCurrentColorValue();
				if (this.uiImage != null)
				{
					this.uiImage.color = currentColorValue;
				}
				else if (this.rawImage != null)
				{
					this.rawImage.color = currentColorValue;
				}
				UIEffectHelper.ColorRecursive(this.rectTransform, currentColorValue);
				return;
			}
			case TransitionType.Alpha:
			{
				float currentFloatValue = this.GetCurrentFloatValue();
				if (this.canvasGroup != null)
				{
					this.canvasGroup.alpha = currentFloatValue;
					return;
				}
				if (this.uiImage != null)
				{
					Color color = this.uiImage.color;
					color.a = currentFloatValue;
					this.uiImage.color = color;
				}
				else if (this.rawImage != null)
				{
					Color color2 = this.rawImage.color;
					color2.a = currentFloatValue;
					this.rawImage.color = color2;
				}
				UIEffectHelper.AlphaRecursive(this.rectTransform, currentFloatValue, 0);
				return;
			}
			case TransitionType.Scale:
				this.target.transform.localScale = Vector3.one * this.GetCurrentFloatValue();
				return;
			case TransitionType.Move:
				this.rectTransform.anchoredPosition = this.GetCurrentVector2Value();
				return;
			default:
				return;
			}
		}

		// Token: 0x04002207 RID: 8711
		public TransitionType transitionType;

		// Token: 0x04002208 RID: 8712
		public float duration = 1f;

		// Token: 0x04002209 RID: 8713
		public float delay;

		// Token: 0x0400220A RID: 8714
		public bool moveBack;

		// Token: 0x0400220B RID: 8715
		public AnimationCurve animationCurve;

		// Token: 0x0400220C RID: 8716
		[DrawIf("transitionType", "float")]
		public float beginFloat = 1f;

		// Token: 0x0400220D RID: 8717
		[DrawIf("transitionType", "float")]
		public float targetFloat = 1f;

		// Token: 0x0400220E RID: 8718
		[DrawIf("transitionType", "color")]
		public Color beginColor = Color.white;

		// Token: 0x0400220F RID: 8719
		[DrawIf("transitionType", "color")]
		public Color targetColor = Color.white;

		// Token: 0x04002210 RID: 8720
		[DrawIf("transitionType", "vector2")]
		public Vector2 beginVector2 = Vector2.zero;

		// Token: 0x04002211 RID: 8721
		[DrawIf("transitionType", "vector2")]
		public Vector2 targetVector2 = Vector2.zero;

		// Token: 0x04002212 RID: 8722
		private CanvasGroup canvasGroup;

		// Token: 0x04002213 RID: 8723
		private RawImage rawImage;

		// Token: 0x04002214 RID: 8724
		private RectTransform rectTransform;

		// Token: 0x04002215 RID: 8725
		private GameObject target;

		// Token: 0x04002216 RID: 8726
		private Image uiImage;
	}
}
