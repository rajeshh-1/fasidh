using System;
using System.Collections.Generic;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C6D RID: 3181
	public class RuneUpgradeResultPopup : BaseUIView
	{
		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600705E RID: 28766 RVA: 0x000F290B File Offset: 0x000F0B0B
		public Image ImgBanner
		{
			get
			{
				return this._linker.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x0600705F RID: 28767 RVA: 0x000F2919 File Offset: 0x000F0B19
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06007060 RID: 28768 RVA: 0x000F2927 File Offset: 0x000F0B27
		public SimpleRuneView RuneView
		{
			get
			{
				return this._linker.UnsafeGet<SimpleRuneView>(2);
			}
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06007061 RID: 28769 RVA: 0x000F2935 File Offset: 0x000F0B35
		public Button ButtonClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06007062 RID: 28770 RVA: 0x000F2943 File Offset: 0x000F0B43
		public Image ImgRuneBG
		{
			get
			{
				return this._linker.UnsafeGet<Image>(4);
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06007063 RID: 28771 RVA: 0x000F2951 File Offset: 0x000F0B51
		public Image ImgRuneBorder
		{
			get
			{
				return this._linker.UnsafeGet<Image>(5);
			}
		}

		// Token: 0x06007064 RID: 28772 RVA: 0x000F2960 File Offset: 0x000F0B60
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (RuneUpgradeResultPopup.ViewData)initData;
			this.View.SingleRuneContainter.SafeActive(this._viewData.upgradedRuneInfos.Count == 1);
			this.View.MultipleRuneContainer.SafeActive(this._viewData.upgradedRuneInfos.Count > 1);
			if (this._viewData.upgradedRuneInfos.Count == 1)
			{
				RuneInfo item = this._viewData.upgradedRuneInfos[0].Item1;
				int item2 = this._viewData.upgradedRuneInfos[0].Item2;
				RuneUpgradeResultPopup.RuneViewControl runeViewControl = RuneUpgradeResultPopup.RuneViewControl.Parse(this.View.SingleRuneView.Linker);
				this.View.SingleRuneView.Setup(item);
				this.View.ImgRuneBG.material = item.GetUpgradeMaterial("cell");
				runeViewControl.ImgBorder.material = item.GetUpgradeMaterial("border");
				runeViewControl.TxtQuantity.SafeText(string.Format("x{0}", item2));
			}
			else
			{
				Utils.ShowCachedViews<Tuple<RuneInfo, int>, SimpleRuneView>(this.View.MultipleRuneView, this._viewData.upgradedRuneInfos, this._runeViews, delegate(SimpleRuneView view, Tuple<RuneInfo, int> tuple)
				{
					view.Setup(tuple.Item1);
					RuneUpgradeResultPopup.RuneViewControl runeViewControl2 = RuneUpgradeResultPopup.RuneViewControl.Parse(view.Linker);
					runeViewControl2.ImgBorder.material = tuple.Item1.GetUpgradeMaterial("border");
					runeViewControl2.TxtQuantity.SafeText(string.Format("x{0}", tuple.Item2));
				});
			}
			this.ButtonClose.AddClickListener(new UnityAction(base.HideAndDestroy));
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06007065 RID: 28773 RVA: 0x000F2AD4 File Offset: 0x000F0CD4
		public RuneUpgradeResultPopup.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RuneUpgradeResultPopup.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04002E71 RID: 11889
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002E72 RID: 11890
		private RuneUpgradeResultPopup.ViewData _viewData;

		// Token: 0x04002E73 RID: 11891
		private List<SimpleRuneView> _runeViews = new List<SimpleRuneView>();

		// Token: 0x04002E74 RID: 11892
		private RuneUpgradeResultPopup.LinkerView _view;

		// Token: 0x02000C6E RID: 3182
		public class ViewData
		{
			// Token: 0x04002E75 RID: 11893
			public List<Tuple<RuneInfo, int>> upgradedRuneInfos;
		}

		// Token: 0x02000C6F RID: 3183
		public class RuneViewControl
		{
			// Token: 0x06007068 RID: 28776 RVA: 0x000F2B08 File Offset: 0x000F0D08
			public static RuneUpgradeResultPopup.RuneViewControl Parse(ComponentLinker linker)
			{
				return new RuneUpgradeResultPopup.RuneViewControl
				{
					_linker = linker
				};
			}

			// Token: 0x1700131D RID: 4893
			// (get) Token: 0x06007069 RID: 28777 RVA: 0x000F2B16 File Offset: 0x000F0D16
			public Image ImgBorder
			{
				get
				{
					return this._linker.Get<Image>("ImgBorder");
				}
			}

			// Token: 0x1700131E RID: 4894
			// (get) Token: 0x0600706A RID: 28778 RVA: 0x000F2B28 File Offset: 0x000F0D28
			public TMP_Text TxtQuantity
			{
				get
				{
					return this._linker.Get<TMP_Text>("TxtQuantity");
				}
			}

			// Token: 0x04002E76 RID: 11894
			private ComponentLinker _linker;
		}

		// Token: 0x02000C70 RID: 3184
		[Serializable]
		public class LinkerView
		{
			// Token: 0x0600706C RID: 28780 RVA: 0x000F2B3A File Offset: 0x000F0D3A
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700131F RID: 4895
			// (get) Token: 0x0600706D RID: 28781 RVA: 0x000F2B49 File Offset: 0x000F0D49
			public Image ImgBanner
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x17001320 RID: 4896
			// (get) Token: 0x0600706E RID: 28782 RVA: 0x000F2B57 File Offset: 0x000F0D57
			public TextMeshProUGUI TextInfo
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x17001321 RID: 4897
			// (get) Token: 0x0600706F RID: 28783 RVA: 0x000F2B65 File Offset: 0x000F0D65
			public SimpleRuneView SingleRuneView
			{
				get
				{
					return this._linker.UnsafeGet<SimpleRuneView>(2);
				}
			}

			// Token: 0x17001322 RID: 4898
			// (get) Token: 0x06007070 RID: 28784 RVA: 0x000F2B73 File Offset: 0x000F0D73
			public Button ButtonClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x17001323 RID: 4899
			// (get) Token: 0x06007071 RID: 28785 RVA: 0x000F2B81 File Offset: 0x000F0D81
			public Image ImgRuneBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x17001324 RID: 4900
			// (get) Token: 0x06007072 RID: 28786 RVA: 0x000F2B8F File Offset: 0x000F0D8F
			public Image ImgRuneBorder
			{
				get
				{
					return this._linker.UnsafeGet<Image>(5);
				}
			}

			// Token: 0x17001325 RID: 4901
			// (get) Token: 0x06007073 RID: 28787 RVA: 0x000F2B9D File Offset: 0x000F0D9D
			public RectTransform SingleRune
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x17001326 RID: 4902
			// (get) Token: 0x06007074 RID: 28788 RVA: 0x000F2BAB File Offset: 0x000F0DAB
			public RectTransform MultipleRuneContainer
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(7);
				}
			}

			// Token: 0x17001327 RID: 4903
			// (get) Token: 0x06007075 RID: 28789 RVA: 0x000F2BB9 File Offset: 0x000F0DB9
			public RectTransform SingleRuneContainter
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(8);
				}
			}

			// Token: 0x17001328 RID: 4904
			// (get) Token: 0x06007076 RID: 28790 RVA: 0x000F2BC7 File Offset: 0x000F0DC7
			public SimpleRuneView MultipleRuneView
			{
				get
				{
					return this._linker.UnsafeGet<SimpleRuneView>(9);
				}
			}

			// Token: 0x04002E77 RID: 11895
			private ComponentLinker _linker;
		}
	}
}
