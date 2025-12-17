using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B27 RID: 2855
	public class SortAxieButton : MonoBehaviour
	{
		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x060069EE RID: 27118 RVA: 0x000DC536 File Offset: 0x000DA736
		// (set) Token: 0x060069EF RID: 27119 RVA: 0x000DC558 File Offset: 0x000DA758
		public AxieSortMode sortMode
		{
			get
			{
				return (AxieSortMode)Enum.Parse(typeof(AxieSortMode), this.text.text);
			}
			private set
			{
				this.text.text = I2L.SafeGet("AxieSortMode".ToLower() + "_" + value.ToString().ToLower(), null, null);
				ClientData.CommonData.axieSortParam.sortMode = value;
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x060069F0 RID: 27120 RVA: 0x000DC5AD File Offset: 0x000DA7AD
		// (set) Token: 0x060069F1 RID: 27121 RVA: 0x000DC5C6 File Offset: 0x000DA7C6
		public bool sortDown
		{
			get
			{
				return this.arrowDown.localScale.x > 0f;
			}
			private set
			{
				this.arrowDown.localScale = new Vector3((float)(value ? 1 : -1), 1f, 1f);
				ClientData.CommonData.axieSortParam.sortDown = value;
			}
		}

		// Token: 0x060069F2 RID: 27122 RVA: 0x000DC5FA File Offset: 0x000DA7FA
		private void Awake()
		{
			this.template.SafeActive(false);
			this.dropdownRect.SafeActive(false);
		}

		// Token: 0x060069F3 RID: 27123 RVA: 0x000DC614 File Offset: 0x000DA814
		private void Update()
		{
			if (!this.recentClicked && Input.GetMouseButtonUp(0) && !RectTransformUtility.RectangleContainsScreenPoint(this.contentRect, Input.mousePosition) && this.dropdownRect.gameObject.activeSelf)
			{
				this.dropdownRect.SafeActive(false);
			}
			this.recentClicked = false;
		}

		// Token: 0x060069F4 RID: 27124 RVA: 0x000DC66D File Offset: 0x000DA86D
		private void OnEnable()
		{
			this.Initialize();
		}

		// Token: 0x060069F5 RID: 27125 RVA: 0x000DC675 File Offset: 0x000DA875
		public void Initialize()
		{
			this.Setup(ClientData.CommonData.axieSortParam.sortMode, ClientData.CommonData.axieSortParam.sortDown);
		}

		// Token: 0x060069F6 RID: 27126 RVA: 0x000DC69C File Offset: 0x000DA89C
		private void Setup(AxieSortMode mode, bool down)
		{
			this.sortMode = mode;
			this.sortDown = down;
			List<AxieSortMode> list = Enum.GetValues(typeof(AxieSortMode)).Cast<AxieSortMode>().ToList<AxieSortMode>();
			for (int i = 0; i < list.Count; i++)
			{
				AxieSortMode axieSortMode = list[i];
				SortAxieItem item;
				if (i < this.caches.Count)
				{
					item = this.caches[i];
				}
				else
				{
					item = UnityEngine.Object.Instantiate<SortAxieItem>(this.template, this.contentRect);
					this.caches.Add(item);
					item.button.onClick.RemoveAllListeners();
					item.button.onClick.AddListener(delegate
					{
						this.OnClickItem(item);
					});
				}
				item.SafeActive(true);
				item.Setup(axieSortMode, mode != axieSortMode || !down, (i % 2 == 0) ? this.dropdownEvenSprite : this.dropdownOddSprite);
			}
			for (int j = list.Count; j < this.caches.Count; j++)
			{
				this.caches[j].SafeActive(false);
			}
		}

		// Token: 0x060069F7 RID: 27127 RVA: 0x000DC7E5 File Offset: 0x000DA9E5
		public void OnClick()
		{
			this.recentClicked = true;
			this.dropdownRect.SafeActive(!this.dropdownRect.gameObject.activeSelf);
		}

		// Token: 0x060069F8 RID: 27128 RVA: 0x000DC80C File Offset: 0x000DAA0C
		private void OnClickItem(SortAxieItem item)
		{
			this.sortMode = item.sortMode;
			this.sortDown = item.sortDown;
			this.dropdownRect.SafeActive(false);
			AxieSortModeEvent onSortModeChange = this.OnSortModeChange;
			if (onSortModeChange != null)
			{
				onSortModeChange.Invoke(item.sortMode, item.sortDown);
			}
			item.sortDown = !item.sortDown;
			SignalHub.Emit<AxieSortSignal>(new AxieSortSignal
			{
				sortMode = this.sortMode
			});
		}

		// Token: 0x04002A2C RID: 10796
		public AxieSortModeEvent OnSortModeChange;

		// Token: 0x04002A2D RID: 10797
		[SerializeField]
		private TextMeshProUGUI text;

		// Token: 0x04002A2E RID: 10798
		[SerializeField]
		private Transform arrowDown;

		// Token: 0x04002A2F RID: 10799
		[SerializeField]
		private SortAxieItem template;

		// Token: 0x04002A30 RID: 10800
		[SerializeField]
		private RectTransform dropdownRect;

		// Token: 0x04002A31 RID: 10801
		[SerializeField]
		private RectTransform contentRect;

		// Token: 0x04002A32 RID: 10802
		private readonly List<SortAxieItem> caches = new List<SortAxieItem>();

		// Token: 0x04002A33 RID: 10803
		[SerializeField]
		private Sprite dropdownEvenSprite;

		// Token: 0x04002A34 RID: 10804
		[SerializeField]
		private Sprite dropdownOddSprite;

		// Token: 0x04002A35 RID: 10805
		private bool recentClicked;
	}
}
