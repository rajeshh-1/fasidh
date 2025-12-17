using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000A49 RID: 2633
	public class BaseLoadingScroller : MonoBehaviour, IDynamicScrollerDelegate
	{
		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x0600652D RID: 25901 RVA: 0x000CBD76 File Offset: 0x000C9F76
		private int MinIndex
		{
			get
			{
				return this.scroller.BeginIndex * this.scroller.CellPerLine;
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x0600652E RID: 25902 RVA: 0x000CBD8F File Offset: 0x000C9F8F
		private int MaxIndex
		{
			get
			{
				return this.scroller.EndIndex * this.scroller.CellPerLine;
			}
		}

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x0600652F RID: 25903 RVA: 0x000CBDA8 File Offset: 0x000C9FA8
		// (set) Token: 0x06006530 RID: 25904 RVA: 0x000CBDB0 File Offset: 0x000C9FB0
		private int ItemCount { get; set; }

		// Token: 0x06006531 RID: 25905 RVA: 0x000CBDB9 File Offset: 0x000C9FB9
		private void Awake()
		{
			this.Init();
		}

		// Token: 0x06006532 RID: 25906 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void Reset()
		{
		}

		// Token: 0x06006533 RID: 25907 RVA: 0x000CBDC1 File Offset: 0x000C9FC1
		private void Update()
		{
			this.MyUpdate();
		}

		// Token: 0x06006534 RID: 25908 RVA: 0x000CBDC9 File Offset: 0x000C9FC9
		public virtual int GetCellCount(DynamicScroller scroller)
		{
			return this.ItemCount;
		}

		// Token: 0x06006535 RID: 25909 RVA: 0x000CBDD1 File Offset: 0x000C9FD1
		public virtual float GetCellSize(DynamicScroller scroller, int dataIndex)
		{
			return this.cellSize;
		}

		// Token: 0x06006536 RID: 25910 RVA: 0x0001F930 File Offset: 0x0001DB30
		public virtual MonoBehaviour GetCellView(DynamicScroller scroller, int dataIndex)
		{
			return null;
		}

		// Token: 0x06006537 RID: 25911 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void UpdateScroller(DynamicScroller scroller)
		{
		}

		// Token: 0x06006538 RID: 25912 RVA: 0x000CBDDC File Offset: 0x000C9FDC
		public virtual Vector2 GetViewportSize(DynamicScroller scroller)
		{
			return scroller.GetComponent<RectTransform>().rect.size;
		}

		// Token: 0x06006539 RID: 25913 RVA: 0x000CBDFC File Offset: 0x000C9FFC
		protected virtual void Init()
		{
			this.prefabEntry.gameObject.SetActive(false);
			this.scroller.Delegate = this;
			Vector2 size = this.prefabEntry.GetComponent<RectTransform>().rect.size;
			this.cellSize = ((this.scroller.ScrollerType == DynamicScrollerType.Vertical) ? size.y : size.x);
			if (this.cellSize <= 0f)
			{
				this.cellSize = 100f;
			}
			this.loadingCircle = UIHelper.New<LoadingCircle>("LoadingCircle", base.transform);
			this.SetMode(BaseLoadingScroller.Mode.FixedData);
		}

		// Token: 0x0600653A RID: 25914 RVA: 0x000CBE98 File Offset: 0x000CA098
		public void SetMode(BaseLoadingScroller.Mode mode)
		{
			if (mode == BaseLoadingScroller.Mode.Idle)
			{
				this.loadingCircle.gameObject.SetActive(false);
				return;
			}
			if (mode != BaseLoadingScroller.Mode.Loading)
			{
				this.loadingCircle.gameObject.SetActive(false);
				return;
			}
			this.loadingCircle.gameObject.SetActive(true);
		}

		// Token: 0x0600653B RID: 25915 RVA: 0x000CBEE4 File Offset: 0x000CA0E4
		protected virtual void MyUpdate()
		{
			bool flag = false;
			if (this.MaxIndex >= this.lastedReachedMaxIndex)
			{
				this.lastedReachedMaxIndex = this.MaxIndex;
				flag = true;
			}
			if (this.MinIndex <= this.lastedReachedMinIndex)
			{
				this.lastedReachedMinIndex = this.MinIndex;
				flag = true;
			}
			if (flag)
			{
				UnityAction<int, int> onReachedIndexAction = this.OnReachedIndexAction;
				if (onReachedIndexAction == null)
				{
					return;
				}
				onReachedIndexAction(this.lastedReachedMinIndex, this.lastedReachedMaxIndex);
			}
		}

		// Token: 0x0600653C RID: 25916 RVA: 0x000CBF4A File Offset: 0x000CA14A
		public void ResetReachedIndex()
		{
			this.ResetReachedIndex(this.scroller.BeginIndex, this.scroller.BeginIndex);
		}

		// Token: 0x0600653D RID: 25917 RVA: 0x000CBF68 File Offset: 0x000CA168
		public void ResetReachedIndex(int min, int max)
		{
			this.lastedReachedMinIndex = min;
			this.lastedReachedMaxIndex = max;
		}

		// Token: 0x0600653E RID: 25918 RVA: 0x000CBF78 File Offset: 0x000CA178
		public void SetData<T>(List<T> listData)
		{
			this.ItemCount = listData.Count;
			this.OnFillData<T>(listData);
		}

		// Token: 0x0600653F RID: 25919 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnFillData<T>(List<T> listData)
		{
		}

		// Token: 0x040026A1 RID: 9889
		public DynamicScroller scroller;

		// Token: 0x040026A2 RID: 9890
		public ScrollerCellView prefabEntry;

		// Token: 0x040026A3 RID: 9891
		private float cellSize;

		// Token: 0x040026A4 RID: 9892
		private int lastedReachedMaxIndex;

		// Token: 0x040026A5 RID: 9893
		private int lastedReachedMinIndex;

		// Token: 0x040026A6 RID: 9894
		private LoadingCircle loadingCircle;

		// Token: 0x040026A7 RID: 9895
		private UnityAction<int, int> OnReachedIndexAction;

		// Token: 0x02000A4A RID: 2634
		public enum Mode
		{
			// Token: 0x040026AA RID: 9898
			FixedData,
			// Token: 0x040026AB RID: 9899
			Idle,
			// Token: 0x040026AC RID: 9900
			Loading
		}
	}
}
