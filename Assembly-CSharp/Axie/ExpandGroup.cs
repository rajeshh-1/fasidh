using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using EasyButtons;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BF3 RID: 3059
	[ExecuteInEditMode]
	public class ExpandGroup : MonoBehaviour
	{
		// Token: 0x06006DF0 RID: 28144 RVA: 0x000E976E File Offset: 0x000E796E
		private void OnValidate()
		{
			if (this.children.Count == 0)
			{
				this.ReloadChildren();
			}
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.GetComponent<CanvasGroup>();
			}
		}

		// Token: 0x06006DF1 RID: 28145 RVA: 0x000E979D File Offset: 0x000E799D
		private void OnEnable()
		{
			this.OnValidate();
			this.CloseWithoutAnimation();
		}

		// Token: 0x06006DF2 RID: 28146 RVA: 0x000E97AB File Offset: 0x000E79AB
		private void OnChildrenChanged()
		{
			this.ReloadChildren();
			if (this.canvasGroup.alpha > 0.02f)
			{
				base.Invoke("OpenWithoutAnimation", 0.05f);
				return;
			}
			base.Invoke("CloseWithoutAnimation", 0.05f);
		}

		// Token: 0x06006DF3 RID: 28147 RVA: 0x000E97E8 File Offset: 0x000E79E8
		private void Update()
		{
			int num = 0;
			for (int i = 0; i < base.transform.childCount; i++)
			{
				if (base.transform.GetChild(i).gameObject.activeSelf)
				{
					num++;
				}
			}
			if (num != this.children.Count)
			{
				this.OnChildrenChanged();
			}
		}

		// Token: 0x06006DF4 RID: 28148 RVA: 0x000E9840 File Offset: 0x000E7A40
		[Button]
		public void ReloadChildren()
		{
			foreach (RectTransform rectTransform in this.children)
			{
				if (!(rectTransform == null))
				{
					Button componentInChildren = rectTransform.GetComponentInChildren<Button>();
					if (!(componentInChildren == null))
					{
						componentInChildren.onClick.RemoveListener(new UnityAction(this.Close));
					}
				}
			}
			this.children.Clear();
			for (int i = 0; i < base.transform.childCount; i++)
			{
				RectTransform component = base.transform.GetChild(i).GetComponent<RectTransform>();
				if (component.gameObject.activeSelf)
				{
					this.children.Add(component);
				}
			}
			foreach (RectTransform rectTransform2 in this.children)
			{
				Button componentInChildren2 = rectTransform2.GetComponentInChildren<Button>();
				if (!(componentInChildren2 == null))
				{
					componentInChildren2.onClick.AddListener(new UnityAction(this.Close));
				}
			}
		}

		// Token: 0x06006DF5 RID: 28149 RVA: 0x000E9970 File Offset: 0x000E7B70
		[Button]
		public void Switch()
		{
			if (this.canvasGroup.alpha > 0.02f)
			{
				this.Close();
				return;
			}
			this.Open();
		}

		// Token: 0x06006DF6 RID: 28150 RVA: 0x000E9994 File Offset: 0x000E7B94
		[Button]
		public void Open()
		{
			Sequence sequence = this.tweener;
			if (sequence != null)
			{
				sequence.Kill(false);
			}
			this.tweener = DOTween.Sequence();
			this.tweener.Append(this.canvasGroup.DOFade(1f, this.duration * 1.25f));
			List<RectTransform> list = (from x in this.children
			where x != null && x.gameObject.activeSelf
			select x).ToList<RectTransform>();
			for (int i = 0; i < list.Count; i++)
			{
				Vector2 endValue = this.offset + (float)i * this.spacing;
				this.tweener.Join(this.children[i].DOAnchorPos(endValue, this.duration, false));
			}
		}

		// Token: 0x06006DF7 RID: 28151 RVA: 0x000E9A68 File Offset: 0x000E7C68
		[Button]
		public void Close()
		{
			Sequence sequence = this.tweener;
			if (sequence != null)
			{
				sequence.Kill(false);
			}
			this.tweener = DOTween.Sequence();
			this.tweener.Append(this.canvasGroup.DOFade(0f, this.duration * 0.8f));
			foreach (RectTransform rectTransform in this.children)
			{
				if (!(rectTransform == null))
				{
					this.tweener.Join(rectTransform.DOAnchorPos(this.offset, this.duration, false));
				}
			}
		}

		// Token: 0x06006DF8 RID: 28152 RVA: 0x000E9B24 File Offset: 0x000E7D24
		[Button]
		private void CloseWithoutAnimation()
		{
			this.canvasGroup.alpha = 0f;
			foreach (RectTransform rectTransform in this.children)
			{
				if (!(rectTransform == null))
				{
					rectTransform.anchoredPosition = this.offset;
				}
			}
		}

		// Token: 0x06006DF9 RID: 28153 RVA: 0x000E9B98 File Offset: 0x000E7D98
		[Button]
		private void OpenWithoutAnimation()
		{
			this.canvasGroup.alpha = 1f;
			List<RectTransform> list = (from x in this.children
			where x != null && x.gameObject.activeSelf
			select x).ToList<RectTransform>();
			for (int i = 0; i < list.Count; i++)
			{
				Vector2 anchoredPosition = this.offset + (float)i * this.spacing;
				this.children[i].anchoredPosition = anchoredPosition;
			}
		}

		// Token: 0x04002CD5 RID: 11477
		public List<RectTransform> children = new List<RectTransform>();

		// Token: 0x04002CD6 RID: 11478
		public CanvasGroup canvasGroup;

		// Token: 0x04002CD7 RID: 11479
		public Vector2 offset;

		// Token: 0x04002CD8 RID: 11480
		public Vector2 spacing;

		// Token: 0x04002CD9 RID: 11481
		public float duration = 0.5f;

		// Token: 0x04002CDA RID: 11482
		private Sequence tweener;
	}
}
