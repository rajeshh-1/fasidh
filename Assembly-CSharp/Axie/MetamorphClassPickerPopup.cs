using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D10 RID: 3344
	public class MetamorphClassPickerPopup : BaseUIView
	{
		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x0600747F RID: 29823 RVA: 0x00102163 File Offset: 0x00100363
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06007480 RID: 29824 RVA: 0x00102171 File Offset: 0x00100371
		public Button BtnRevert
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06007481 RID: 29825 RVA: 0x0010217F File Offset: 0x0010037F
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(2);
			}
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06007482 RID: 29826 RVA: 0x0010218D File Offset: 0x0010038D
		public MorphClassView BaseClassView
		{
			get
			{
				return this._linker.UnsafeGet<MorphClassView>(3);
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x06007483 RID: 29827 RVA: 0x0010219B File Offset: 0x0010039B
		public TextMeshProUGUI TextClassView
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(4);
			}
		}

		// Token: 0x06007484 RID: 29828 RVA: 0x001021A9 File Offset: 0x001003A9
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(this.OnCloseClicked));
			this.BtnRevert.AddClickListener(new UnityAction(this.OnRevertClicked));
		}

		// Token: 0x06007485 RID: 29829 RVA: 0x001021DC File Offset: 0x001003DC
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphClassPickerPopup.ViewData)initData;
			AxieClass originClass = this._viewData.model.BodyData.OriginClass;
			AxieClass fromClass = this._viewData.model.BodyData.FromClass;
			this._classes = new List<AxieClass>(this._viewData.model.BodyData.CanMorphToClasses)
			{
				this._viewData.model.Axie.originClass
			};
			this._classes = (from clazz in (from clazz in this._classes
			where clazz != fromClass && clazz != originClass
			select clazz).Distinct<AxieClass>()
			orderby clazz
			select clazz).ToList<AxieClass>();
			this.BaseClassView.SetClass(originClass).ShowFrameMorph(false);
			this.TextClassView.text = originClass.LName();
			this.BtnRevert.gameObject.SetActive(this._viewData.model.Axie.IsClassMorphed());
			this.ScrollView.FuncItemType = ((int _) => "cell");
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.ScrollView.DataSource = this._classes;
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06007486 RID: 29830 RVA: 0x00102386 File Offset: 0x00100586
		private void OnCloseClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(AxieClass.None);
		}

		// Token: 0x06007487 RID: 29831 RVA: 0x0010239B File Offset: 0x0010059B
		private void OnRevertClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(this._viewData.model.Axie.originClass);
		}

		// Token: 0x06007488 RID: 29832 RVA: 0x001023C4 File Offset: 0x001005C4
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			MetamorphClassPickerPopup.CellView cellView = new MetamorphClassPickerPopup.CellView(viewItem.GetComponent<ComponentLinker>());
			AxieClass axieClass = this._classes[viewItem.Index];
			cellView.ClassView.SetClass(axieClass).ShowFrameMorph(axieClass != this._viewData.model.Axie.originClass);
			cellView.TextClass.text = axieClass.LName();
		}

		// Token: 0x06007489 RID: 29833 RVA: 0x0010242B File Offset: 0x0010062B
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			base.HideAndDestroy();
			this._viewData.Complete(this._classes[viewItem.Index]);
		}

		// Token: 0x040030FD RID: 12541
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040030FE RID: 12542
		private MetamorphClassPickerPopup.ViewData _viewData;

		// Token: 0x040030FF RID: 12543
		private List<AxieClass> _classes;

		// Token: 0x02000D11 RID: 3345
		public class ViewData
		{
			// Token: 0x0600748B RID: 29835 RVA: 0x00102450 File Offset: 0x00100650
			public Task<AxieClass> WaitForResult()
			{
				MetamorphClassPickerPopup.ViewData.<WaitForResult>d__3 <WaitForResult>d__;
				<WaitForResult>d__.<>t__builder = AsyncTaskMethodBuilder<AxieClass>.Create();
				<WaitForResult>d__.<>4__this = this;
				<WaitForResult>d__.<>1__state = -1;
				<WaitForResult>d__.<>t__builder.Start<MetamorphClassPickerPopup.ViewData.<WaitForResult>d__3>(ref <WaitForResult>d__);
				return <WaitForResult>d__.<>t__builder.Task;
			}

			// Token: 0x0600748C RID: 29836 RVA: 0x00102493 File Offset: 0x00100693
			public void Complete(AxieClass axieClass)
			{
				this.resultClass = axieClass;
				this.isCompleted = true;
			}

			// Token: 0x04003100 RID: 12544
			public MetamorphDetailView.Model model;

			// Token: 0x04003101 RID: 12545
			private bool isCompleted;

			// Token: 0x04003102 RID: 12546
			private AxieClass resultClass;
		}

		// Token: 0x02000D13 RID: 3347
		public class CellView
		{
			// Token: 0x06007490 RID: 29840 RVA: 0x0010257E File Offset: 0x0010077E
			public CellView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17001422 RID: 5154
			// (get) Token: 0x06007491 RID: 29841 RVA: 0x0010258D File Offset: 0x0010078D
			public MorphClassView ClassView
			{
				get
				{
					return this._linker.UnsafeGet<MorphClassView>(0);
				}
			}

			// Token: 0x17001423 RID: 5155
			// (get) Token: 0x06007492 RID: 29842 RVA: 0x0010259B File Offset: 0x0010079B
			public TextMeshProUGUI TextClass
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x04003107 RID: 12551
			private ComponentLinker _linker;
		}
	}
}
