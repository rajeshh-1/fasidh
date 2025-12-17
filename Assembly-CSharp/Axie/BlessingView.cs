using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A57 RID: 2647
	public class BlessingView : MonoBehaviour
	{
		// Token: 0x06006571 RID: 25969 RVA: 0x000CC550 File Offset: 0x000CA750
		public void Setup(UserBlessing userData, BlessingInfo data)
		{
			this.userBlessing = userData;
			this.blessing = data;
			this.tmpInvalidCondition.SafeActive(this.userBlessing == null);
			this.grayScaleIcon.SetGrayscaleForce((this.userBlessing == null) ? 1f : 0f);
			this.tmpName.SafeText(this.blessing.LName());
			TMP_Text tmp = this.tmpDescription;
			UserBlessing userBlessing = this.userBlessing;
			tmp.SafeText(((userBlessing != null) ? userBlessing.LDesc() : null) ?? this.blessing.LDesc());
			this.tooltip.type = TooltipType.None;
			this.tooltip.staticText = this.blessing.TooltipKey();
			this.tooltip.SafeActive(!string.IsNullOrEmpty(this.blessing.TooltipKey()));
			this.tmpLink.SafeText(this.blessing.LLink());
			this.tmpLink.SafeActive(this.userBlessing == null && !string.IsNullOrEmpty(this.blessing.metadata.link));
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.blessing.metadata.iconURL, delegate(string s, Sprite sprite)
			{
				this.icon.SafeActive(sprite != null);
				this.icon.SafeSprite(sprite);
			}, null);
			this.tmpStack.SafeActive(this.userBlessing != null && this.blessing.stacks.Count > 1);
			TMP_Text tmp2 = this.tmpStack;
			string blessing_stack = I2L.blessing_stack;
			string oldValue = "{stack}";
			UserBlessing userBlessing2 = this.userBlessing;
			tmp2.SafeText(blessing_stack.Replace(oldValue, (userBlessing2 != null) ? userBlessing2.stack.ToString() : null));
			this.UpdateTimer();
			List<ValueTuple<PotionInfo, ItemInfo>> boosters = data.GetBoosters();
			this.itemView.SafeActive(boosters.Count > 0);
			if (boosters.Count > 0)
			{
				UserItem item = BlessingView.GetOnePotion(data).Item3;
				this.itemView.Setup(item);
				this.itemView.SetQuantityColor((item.quantity > 0) ? ItemView.colorNormal : ItemView.colorDown);
				this.buttonUse.SafeActive(item.quantity > 0);
				this.buttonBuy.SafeActive(item.quantity <= 0);
				return;
			}
			this.buttonUse.SafeActive(false);
			this.buttonBuy.SafeActive(false);
		}

		// Token: 0x06006572 RID: 25970 RVA: 0x000CC78C File Offset: 0x000CA98C
		[return: TupleElementNames(new string[]
		{
			"potion",
			"item",
			"userItem"
		})]
		public static ValueTuple<PotionInfo, ItemInfo, UserItem> GetOnePotion(BlessingInfo data)
		{
			List<ValueTuple<PotionInfo, ItemInfo>> boosters = data.GetBoosters();
			if (boosters.Count == 0)
			{
				return new ValueTuple<PotionInfo, ItemInfo, UserItem>(null, null, null);
			}
			bool hasAny = false;
			List<ValueTuple<PotionInfo, ItemInfo, UserItem>> source = boosters.Select(delegate([TupleElementNames(new string[]
			{
				"potion",
				"item"
			})] ValueTuple<PotionInfo, ItemInfo> x)
			{
				UserItem userItem = GameServerAPI.UserItems.SafeFind(x.Item2.id);
				if (userItem.quantity > 0)
				{
					hasAny = true;
				}
				return new ValueTuple<PotionInfo, ItemInfo, UserItem>(x.Item1, x.Item2, userItem);
			}).ToList<ValueTuple<PotionInfo, ItemInfo, UserItem>>();
			if (hasAny)
			{
				return (from x in source
				where x.Item3.quantity > 0
				orderby x.Item1.minValue
				select x).Last<ValueTuple<PotionInfo, ItemInfo, UserItem>>();
			}
			return (from x in source
			orderby x.Item1.minValue
			select x).First<ValueTuple<PotionInfo, ItemInfo, UserItem>>();
		}

		// Token: 0x06006573 RID: 25971 RVA: 0x000CC857 File Offset: 0x000CAA57
		private void OnEnable()
		{
			base.StartCoroutine(this.ScheduleUpdateTimer());
		}

		// Token: 0x06006574 RID: 25972 RVA: 0x000CC866 File Offset: 0x000CAA66
		private IEnumerator ScheduleUpdateTimer()
		{
			WaitForSecondsRealtime wait = new WaitForSecondsRealtime(0.25f);
			for (;;)
			{
				this.UpdateTimer();
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06006575 RID: 25973 RVA: 0x000CC878 File Offset: 0x000CAA78
		[Button]
		private void UpdateTimer()
		{
			if (this.userBlessing != null)
			{
				UserBlessing userBlessing = this.userBlessing;
				string text = ((userBlessing != null) ? userBlessing.LDesc() : null) ?? this.blessing.LDesc();
				long num = this.userBlessing.expiredAt - DateTime.UtcNow.ToUnixTimeS();
				string str = I2L.booster_time_left.Replace("{duration}", num.GetSimpleTimeFormat(false));
				if (num > 0L)
				{
					text = text + "\n\n<b>" + str + "</b>";
				}
				this.tmpDescription.SafeText(text);
			}
		}

		// Token: 0x06006576 RID: 25974 RVA: 0x000CC900 File Offset: 0x000CAB00
		[Button]
		public void OnClickLink()
		{
			Main.GotoPath(this.blessing.metadata.link);
		}

		// Token: 0x06006577 RID: 25975 RVA: 0x000CC918 File Offset: 0x000CAB18
		[Button]
		public void OnClickUse()
		{
			if (this.blessing.GetBoosters() == null)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.ShowLoading("use_blessing", -1f, null);
			ValueTuple<PotionInfo, ItemInfo, UserItem> onePotion = BlessingView.GetOnePotion(this.blessing);
			ItemInfo item = onePotion.Item2;
			GameServerAPI.Dispatch(FluxActions.ConsumePotion(item.id, 1, null, null), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
				else
				{
					UnitySingleton<UIManager>.instance.Show("Home/BoosterSuccess", LayerType.Popup, ViewTransitionType.Active, null, new BoosterSuccessView.ViewData
					{
						item = item
					}, LayerQueueType.Normal, "", 0.8f, false, null);
				}
				UnitySingleton<UIManager>.instance.HideLoading("use_blessing");
			});
		}

		// Token: 0x06006578 RID: 25976 RVA: 0x000CC994 File Offset: 0x000CAB94
		[Button]
		public void OnClickBuy()
		{
			ShopsData shopsData = UnitySingleton<ShopService>.instance.shopsData;
			if (shopsData.Items.Count > 0)
			{
				string id = shopsData.Items[0].id;
				UnitySingleton<UIManager>.instance.Show("ShopView", LayerType.Panel, ViewTransitionType.Active, null, id + ":mini_shop_upgrade", LayerQueueType.FreezeAllOthers, "", 0f, false, null);
			}
		}

		// Token: 0x040026C8 RID: 9928
		public Image icon;

		// Token: 0x040026C9 RID: 9929
		public TooltipSource tooltip;

		// Token: 0x040026CA RID: 9930
		public GameObject tmpInvalidCondition;

		// Token: 0x040026CB RID: 9931
		public TextMeshProUGUI tmpName;

		// Token: 0x040026CC RID: 9932
		public TextMeshProUGUI tmpStack;

		// Token: 0x040026CD RID: 9933
		public TextMeshProUGUI tmpDescription;

		// Token: 0x040026CE RID: 9934
		public TextMeshProUGUI tmpLink;

		// Token: 0x040026CF RID: 9935
		public UIGrayScale grayScaleIcon;

		// Token: 0x040026D0 RID: 9936
		public ItemView itemView;

		// Token: 0x040026D1 RID: 9937
		public Button buttonUse;

		// Token: 0x040026D2 RID: 9938
		public Button buttonBuy;

		// Token: 0x040026D3 RID: 9939
		private UserBlessing userBlessing;

		// Token: 0x040026D4 RID: 9940
		private BlessingInfo blessing;
	}
}
