using System;
using DG.Tweening;
using UnityEngine;

namespace Axie.Notice
{
	// Token: 0x020012F1 RID: 4849
	public class NoticeBubble : MonoBehaviour, INoticeBubble
	{
		// Token: 0x06008DD6 RID: 36310 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Awake()
		{
		}

		// Token: 0x06008DD7 RID: 36311 RVA: 0x00150FEA File Offset: 0x0014F1EA
		protected virtual void Start()
		{
			this.CheckAnimation();
		}

		// Token: 0x06008DD8 RID: 36312 RVA: 0x00150FF2 File Offset: 0x0014F1F2
		private void Update()
		{
			if (this.IsDirty)
			{
				this.Execute();
				if (!this.HasGroup)
				{
					if (this.CanShow)
					{
						this.Show();
					}
					else
					{
						this.Hide();
					}
				}
				this.IsDirty = false;
			}
		}

		// Token: 0x06008DD9 RID: 36313 RVA: 0x00151027 File Offset: 0x0014F227
		public void SetGroup(INoticeBubbleGroup group)
		{
			this._group = group;
		}

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x06008DDA RID: 36314 RVA: 0x00151030 File Offset: 0x0014F230
		// (set) Token: 0x06008DDB RID: 36315 RVA: 0x00151038 File Offset: 0x0014F238
		public bool IsDirty { get; set; }

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x06008DDC RID: 36316 RVA: 0x00151041 File Offset: 0x0014F241
		public bool HasGroup
		{
			get
			{
				return this._group != null;
			}
		}

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x06008DDD RID: 36317 RVA: 0x0015104C File Offset: 0x0014F24C
		// (set) Token: 0x06008DDE RID: 36318 RVA: 0x00151054 File Offset: 0x0014F254
		public bool CanShow { get; set; }

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x06008DDF RID: 36319 RVA: 0x0015105D File Offset: 0x0014F25D
		// (set) Token: 0x06008DE0 RID: 36320 RVA: 0x00151065 File Offset: 0x0014F265
		public bool Animate
		{
			get
			{
				return this._animate;
			}
			set
			{
				this._animate = value;
				this.CheckAnimation();
			}
		}

		// Token: 0x06008DE1 RID: 36321 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Execute()
		{
		}

		// Token: 0x06008DE2 RID: 36322 RVA: 0x00151074 File Offset: 0x0014F274
		public virtual void Show()
		{
			if (!this._root.gameObject.activeSelf)
			{
				this._root.SafeActive(true);
			}
		}

		// Token: 0x06008DE3 RID: 36323 RVA: 0x00151094 File Offset: 0x0014F294
		public virtual void Hide()
		{
			if (this._root.gameObject.activeSelf)
			{
				this._root.SafeActive(false);
			}
		}

		// Token: 0x06008DE4 RID: 36324 RVA: 0x001510B4 File Offset: 0x0014F2B4
		private void CheckAnimation()
		{
			if (this._bubble != null)
			{
				this._bubble.anchoredPosition = Vector2.zero;
				if (this._animate)
				{
					this._tweener = this._bubble.DOBlendableLocalMoveBy(new Vector3(0f, 10f, 0f), 0.5f, false).SetLoops(-1, LoopType.Yoyo).SetDelay(UnityEngine.Random.Range(0.1f, 1f));
					return;
				}
				if (this._tweener != null)
				{
					this._tweener.Kill(false);
					this._tweener = null;
				}
			}
		}

		// Token: 0x04004407 RID: 17415
		[SerializeField]
		protected RectTransform _root;

		// Token: 0x04004408 RID: 17416
		[SerializeField]
		protected RectTransform _bubble;

		// Token: 0x04004409 RID: 17417
		[SerializeField]
		protected bool _animate = true;

		// Token: 0x0400440A RID: 17418
		[SerializeField]
		protected INoticeBubbleGroup _group;

		// Token: 0x0400440B RID: 17419
		private Tweener _tweener;
	}
}
