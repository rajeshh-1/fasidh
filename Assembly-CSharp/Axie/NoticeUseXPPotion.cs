using System;
using System.Linq;
using Core;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000DBB RID: 3515
	public class NoticeUseXPPotion : MonoBehaviour
	{
		// Token: 0x06007816 RID: 30742 RVA: 0x0010C220 File Offset: 0x0010A420
		public void Setup(AxieData data)
		{
			this.axieData = data;
			this.Refresh();
		}

		// Token: 0x06007817 RID: 30743 RVA: 0x0010C22F File Offset: 0x0010A42F
		private void Awake()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieChanges));
		}

		// Token: 0x06007818 RID: 30744 RVA: 0x0010C253 File Offset: 0x0010A453
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieChanges));
		}

		// Token: 0x06007819 RID: 30745 RVA: 0x0010C27F File Offset: 0x0010A47F
		private void OnUserItemChanges(UserItemsData oldData, UserItemsData newData)
		{
			this.Refresh();
		}

		// Token: 0x0600781A RID: 30746 RVA: 0x0010C287 File Offset: 0x0010A487
		private void OnAxieChanges(AxiesData oldData, AxiesData newData)
		{
			AxieData axieData = this.axieData;
			this.axieData = newData.Find((axieData != null) ? axieData.PackedId : null);
			this.Refresh();
		}

		// Token: 0x0600781B RID: 30747 RVA: 0x0010C27F File Offset: 0x0010A47F
		private void OnEnable()
		{
			this.Refresh();
		}

		// Token: 0x0600781C RID: 30748 RVA: 0x0010C2B0 File Offset: 0x0010A4B0
		[Button]
		private void Refresh()
		{
			AxieData axieData = this.axieData;
			bool flag;
			if (axieData == null)
			{
				flag = true;
			}
			else
			{
				bool ascendable = axieData.xp.ascendable;
				flag = false;
			}
			if (flag)
			{
				this.root.SafeActive(false);
				return;
			}
			ItemInfos items = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			bool flag2 = GameServerAPI.UserItems.Items.Any(delegate(UserItem userItem)
			{
				ItemInfo itemInfo;
				return items.TryGet(userItem.itemID, out itemInfo) && itemInfo.itemType == ItemType.AxpPotion && userItem.quantity > 0;
			});
			this.root.SafeActive(flag2 && !this.axieData.xp.ascendable);
		}

		// Token: 0x040032DD RID: 13021
		public RectTransform root;

		// Token: 0x040032DE RID: 13022
		private AxieData axieData;
	}
}
