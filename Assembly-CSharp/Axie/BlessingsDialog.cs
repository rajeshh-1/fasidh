using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A4F RID: 2639
	public class BlessingsDialog : BaseUIView
	{
		// Token: 0x06006555 RID: 25941 RVA: 0x000CC169 File Offset: 0x000CA369
		private void Start()
		{
			Locator<DataSystem>.Instance.OnChange.Connect<UserBlessingData>(new Action<UserBlessingData>(this.OnUserBlessingsChanged));
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x06006556 RID: 25942 RVA: 0x000CC197 File Offset: 0x000CA397
		private void OnDestroy()
		{
			Locator<DataSystem>.Instance.OnChange.Disconnect<UserBlessingData>(new Action<UserBlessingData>(this.OnUserBlessingsChanged));
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x06006557 RID: 25943 RVA: 0x000CC1C5 File Offset: 0x000CA3C5
		private void OnUserBlessingsChanged(UserBlessingData _)
		{
			this.Refresh();
		}

		// Token: 0x06006558 RID: 25944 RVA: 0x000CC1C5 File Offset: 0x000CA3C5
		private void OnUserItemsChanged(UserItemsData arg1, UserItemsData arg2)
		{
			this.Refresh();
		}

		// Token: 0x06006559 RID: 25945 RVA: 0x000CC1C5 File Offset: 0x000CA3C5
		protected override void OnShown()
		{
			this.Refresh();
		}

		// Token: 0x0600655A RID: 25946 RVA: 0x000CC1D0 File Offset: 0x000CA3D0
		[Button]
		private void Refresh()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			IEnumerable<BlessingInfo> source = instance.Get<BlessingInfos>(null);
			UserBlessingData userBlessingData = instance.Get<UserBlessingData>(null);
			List<ValueTuple<UserBlessing, BlessingInfo>> list = (from blessing in source.Where(delegate(BlessingInfo blessing)
			{
				BlessingInfo blessing2 = blessing;
				bool flag = blessing2 != null && blessing2.metadata.isDisplayOnInactive && blessing.IsValid();
				bool flag2 = userBlessingData.Any((UserBlessing active) => active.blessingID == blessing.blessingId);
				return flag || flag2;
			})
			select new ValueTuple<UserBlessing, BlessingInfo>(userBlessingData.FirstOrDefault((UserBlessing userBlessing) => userBlessing.blessingID == blessing.BlessingId), blessing)).ToList<ValueTuple<UserBlessing, BlessingInfo>>();
			if (list.Count >= 2)
			{
				this.gridLayout.cellSize = this.multiCellSize;
			}
			else
			{
				this.gridLayout.cellSize = this.singleCelSize;
			}
			list.Sort(([TupleElementNames(new string[]
			{
				"userBlessing",
				"blessing"
			})] ValueTuple<UserBlessing, BlessingInfo> x, [TupleElementNames(new string[]
			{
				"userBlessing",
				"blessing"
			})] ValueTuple<UserBlessing, BlessingInfo> y) => string.Compare(x.Item2.idc, y.Item2.idc, StringComparison.Ordinal));
			Utils.ShowCachedViews<ValueTuple<UserBlessing, BlessingInfo>, BlessingView>(this.prefab, list, this.blessingViews, delegate(BlessingView view, [TupleElementNames(new string[]
			{
				"userBlessing",
				"blessing"
			})] ValueTuple<UserBlessing, BlessingInfo> tuple)
			{
				view.Setup(tuple.Item1, tuple.Item2);
			});
			this.textAvailableBlessing.SafeActive(list.Count > 0);
			this.textNoBlessing.SafeActive(list.Count == 0);
		}

		// Token: 0x0600655B RID: 25947 RVA: 0x000CC2D0 File Offset: 0x000CA4D0
		[Button]
		public void OnClickUseBoosters()
		{
			InventoryView.ViewData initData = new InventoryView.ViewData
			{
				items = new Func<List<UserItem>>(this.userBoosters)
			};
			UnitySingleton<UIManager>.instance.Show("Home/Inventory", LayerType.Panel, ViewTransitionType.Active, null, initData, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x0600655C RID: 25948 RVA: 0x000CC318 File Offset: 0x000CA518
		private List<UserItem> userBoosters()
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			return (from x in Locator<DataSystem>.Instance.Get<PotionInfos>(null)
			select userItems.Find(x.id) into x
			where x != null
			select x).ToList<UserItem>();
		}

		// Token: 0x040026B7 RID: 9911
		public TMP_Text textAvailableBlessing;

		// Token: 0x040026B8 RID: 9912
		public TMP_Text textNoBlessing;

		// Token: 0x040026B9 RID: 9913
		public BlessingView prefab;

		// Token: 0x040026BA RID: 9914
		public List<BlessingView> blessingViews = new List<BlessingView>();

		// Token: 0x040026BB RID: 9915
		public GridLayoutGroup gridLayout;

		// Token: 0x040026BC RID: 9916
		public Vector2 singleCelSize = Vector2.one;

		// Token: 0x040026BD RID: 9917
		public Vector2 multiCellSize = Vector2.one;
	}
}
