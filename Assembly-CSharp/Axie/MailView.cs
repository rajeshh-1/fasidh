using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CDF RID: 3295
	public class MailView : MonoBehaviour
	{
		// Token: 0x06007324 RID: 29476 RVA: 0x000FD2D7 File Offset: 0x000FB4D7
		public void Setup(UserMail mail2, Action<MailView> onOpen, Action<MailView> onClose, Action<MailView> onClaim)
		{
			this.mail = mail2;
			this.OnClaim = onClaim;
			this.OnOpen = onOpen;
			this.OnClose = onClose;
			this.Refresh();
		}

		// Token: 0x06007325 RID: 29477 RVA: 0x000FD2FC File Offset: 0x000FB4FC
		public void Refresh()
		{
			this.tmpSender.SafeText(Utils.FormatWithUserInfo(this.mail.sender2L));
			this.tmpTitle.SafeText(Utils.FormatWithUserInfo(this.mail.title2L));
			string text = Utils.FormatWithUserInfo(this.mail.content2L);
			text = TimestampUtils.ConvertTimestampToLocal(text, "mail");
			this.tmpContent.SafeText(text);
			long seconds = this.mail.expiresAt - DateTime.UtcNow.ToUnixTimeS();
			this.tmpTimer.SafeText(I2L.delete_after + " " + seconds.GetSimpleTimeFormat(false));
			this.buttonClaim.SafeInteractable(this.mail.claimable);
			if (this.grayScale != null)
			{
				this.grayScale.SetGrayscaleForce((float)(this.mail.claimable ? 0 : 1));
			}
			List<UserItem> list = new List<UserItem>();
			if (this.mail.reward != null)
			{
				ItemPackInfos itemPackInfos = Locator<DataSystem>.Instance.Get<ItemPackInfos>(null);
				foreach (UserMail.PackItem packItem in this.mail.reward.packItems)
				{
					ItemPackInfo itemPackInfo = itemPackInfos.Get(packItem.packID);
					if (itemPackInfo != null)
					{
						list.AddRange(itemPackInfo.GetDisplayableEntries().ToUserItems());
					}
				}
				ItemInfos source = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
				using (List<UserMail.Item>.Enumerator enumerator2 = this.mail.reward.items.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						UserMail.Item rewardItem = enumerator2.Current;
						ItemInfo itemInfo = source.FirstOrDefault((ItemInfo x) => x.id == rewardItem.itemID);
						if (itemInfo != null)
						{
							list.Add(new UserItem
							{
								itemID = itemInfo.id,
								quantity = rewardItem.quantity
							});
						}
					}
				}
			}
			this.CheckAndInjectConvertedItems();
			list = (from x in list
			group x by x.itemID).Select(delegate(IGrouping<string, UserItem> x)
			{
				UserItem userItem = new UserItem();
				userItem.itemID = x.Key;
				userItem.quantity = x.Sum((UserItem y) => y.quantity);
				return userItem;
			}).ToList<UserItem>();
			this.buttonClaim.SafeActive(list.Count > 0 && !this.mail.isClaimed);
			if (this.listItemView != null)
			{
				this.listItemView.Setup(list, false);
				this.listItemView.SetTooltip(true);
			}
			if (this.mailBG != null)
			{
				this.mailBG.sprite = (this.mail.isRead ? this.readBGSprite : this.unreadBgSprite);
			}
		}

		// Token: 0x06007326 RID: 29478 RVA: 0x000FD5EC File Offset: 0x000FB7EC
		private void CheckAndInjectConvertedItems()
		{
			if (this.convertedItemView == null)
			{
				return;
			}
			object value;
			if (!this.mail.extraData.TryGetValue(HttpConstants.Current.injectMail.keyConvertItemFrom, out value))
			{
				this.convertedItemView.gameObject.SetActive(false);
				return;
			}
			List<UserItem> list = JsonConvert.DeserializeObject<List<UserItem>>(JsonConvert.SerializeObject(value));
			if (list != null && list.Count == 0)
			{
				this.convertedItemView.gameObject.SetActive(false);
				return;
			}
			this.convertedItemView.gameObject.SetActive(true);
			this.convertedItemView.Setup(list, false);
		}

		// Token: 0x06007327 RID: 29479 RVA: 0x000FD684 File Offset: 0x000FB884
		public void ClickOpen()
		{
			Action<MailView> onOpen = this.OnOpen;
			if (onOpen == null)
			{
				return;
			}
			onOpen(this);
		}

		// Token: 0x06007328 RID: 29480 RVA: 0x000FD697 File Offset: 0x000FB897
		public void ClickClaim()
		{
			Action<MailView> onClaim = this.OnClaim;
			if (onClaim == null)
			{
				return;
			}
			onClaim(this);
		}

		// Token: 0x06007329 RID: 29481 RVA: 0x000FD6AA File Offset: 0x000FB8AA
		public void ClickClose()
		{
			Action<MailView> onClose = this.OnClose;
			if (onClose == null)
			{
				return;
			}
			onClose(this);
		}

		// Token: 0x04003056 RID: 12374
		public Button buttonClaim;

		// Token: 0x04003057 RID: 12375
		public UIGrayScale grayScale;

		// Token: 0x04003058 RID: 12376
		public TextMeshProUGUI tmpSender;

		// Token: 0x04003059 RID: 12377
		public TextMeshProUGUI tmpTitle;

		// Token: 0x0400305A RID: 12378
		public TextMeshProUGUI tmpContent;

		// Token: 0x0400305B RID: 12379
		public TextMeshProUGUI tmpTimer;

		// Token: 0x0400305C RID: 12380
		public ListUserItemView listItemView;

		// Token: 0x0400305D RID: 12381
		public ListUserItemView convertedItemView;

		// Token: 0x0400305E RID: 12382
		public UserMail mail;

		// Token: 0x0400305F RID: 12383
		public Action<MailView> OnClaim;

		// Token: 0x04003060 RID: 12384
		public Action<MailView> OnOpen;

		// Token: 0x04003061 RID: 12385
		public Action<MailView> OnClose;

		// Token: 0x04003062 RID: 12386
		[SerializeField]
		private Image mailBG;

		// Token: 0x04003063 RID: 12387
		[SerializeField]
		private Sprite unreadBgSprite;

		// Token: 0x04003064 RID: 12388
		[SerializeField]
		private Sprite readBGSprite;
	}
}
