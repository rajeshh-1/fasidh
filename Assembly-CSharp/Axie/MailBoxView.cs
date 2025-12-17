using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CDA RID: 3290
	public class MailBoxView : BaseUIView
	{
		// Token: 0x06007301 RID: 29441 RVA: 0x000FCBCF File Offset: 0x000FADCF
		private void Start()
		{
			this.template.SafeActive(false);
			GameServerAPI.RegisterStateChangeEvent<UserMailsData>(new Action<UserMailsData, UserMailsData>(this.OnMailsChanged));
		}

		// Token: 0x06007302 RID: 29442 RVA: 0x000FCBEE File Offset: 0x000FADEE
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<UserMailsData>(new Action<UserMailsData, UserMailsData>(this.OnMailsChanged));
		}

		// Token: 0x06007303 RID: 29443 RVA: 0x000FCC09 File Offset: 0x000FAE09
		private void OnMailsChanged(UserMailsData arg1, UserMailsData arg2)
		{
			if (Main.quitting)
			{
				return;
			}
			if (arg2 == null)
			{
				return;
			}
			this.Setup();
		}

		// Token: 0x06007304 RID: 29444 RVA: 0x000FCC20 File Offset: 0x000FAE20
		protected override void OnBeforeShow(object initData)
		{
			this.mailContent.SafeActive(true);
			this.CloseMailDetail();
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.GetMails(0, 100), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				this.Setup();
				this.RefreshDetailView();
			});
		}

		// Token: 0x06007305 RID: 29445 RVA: 0x000FCC74 File Offset: 0x000FAE74
		protected override void OnShown()
		{
			base.OnShown();
			base.StartCoroutine(this.CheckExpiredMail());
		}

		// Token: 0x06007306 RID: 29446 RVA: 0x000FCC89 File Offset: 0x000FAE89
		protected override void OnHided()
		{
			base.OnHided();
			base.StopCoroutine(this.CheckExpiredMail());
		}

		// Token: 0x06007307 RID: 29447 RVA: 0x000FCCA0 File Offset: 0x000FAEA0
		private void Setup()
		{
			this.userMails = new List<UserMail>(GameServerAPI.UserMails.Items);
			this.userMails.Sort(delegate(UserMail x, UserMail y)
			{
				int num = x.isRead.CompareTo(y.isRead);
				if (num == 0)
				{
					num = -x.claimable.CompareTo(y.claimable);
				}
				if (num == 0)
				{
					num = x.expiresAt.CompareTo(y.expiresAt);
				}
				if (num == 0)
				{
					num = y.id.CompareTo(x.id);
				}
				return num;
			});
			bool flag = this.userMails.Count((UserMail x) => x.claimable) > 0;
			this.buttonClaimAll.SafeInteractable(flag);
			this.buttonClaimAll.GetComponent<CanvasGroup>().alpha = (flag ? 1f : 0.5f);
			this.buttonClaimAll.SafeActive(this.userMails.Count > 0 && HttpConstants.Current.common.enableMailClaimAll);
			this.contentNoMail.SafeActive(this.userMails.Count == 0);
			Utils.ShowCachedViews<UserMail, MailView>(this.template, this.userMails, this.listView, delegate(MailView view, UserMail mail)
			{
				view.Setup(mail, new Action<MailView>(this.OnOpen), null, null);
			});
			this.mailCountTxt.SafeText(this.userMails.Count);
			this.RefreshDetailView();
		}

		// Token: 0x06007308 RID: 29448 RVA: 0x000FCDD0 File Offset: 0x000FAFD0
		private void RefreshDetailView()
		{
			if (this.mailDetail != null && this.mailDetail.gameObject.activeInHierarchy && this.mailDetail.mail != null)
			{
				UserMail userMail = GameServerAPI.UserMails.Find(this.mailDetail.mail.Id);
				if (userMail != null)
				{
					this.mailDetail.Setup(userMail, null, new Action<MailView>(this.OnClose), new Action<MailView>(this.OnClaim));
					return;
				}
				this.CloseMailDetail();
			}
		}

		// Token: 0x06007309 RID: 29449 RVA: 0x000FCE54 File Offset: 0x000FB054
		public void ClickClaimAll()
		{
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.ClaimMails((from x in GameServerAPI.UserMails.Items
			where x.claimable
			select x.id).ToArray<long>()), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				if (action.error == null)
				{
					GameServerAPI.UserMails.Items.ForEach(delegate(UserMail userMail)
					{
						userMail.isClaimed = true;
						userMail.isRead = true;
					});
					GameServerAPI.Store.SetState(TheReducer<UserMailsData>.StateName, GameServerAPI.UserMails, true);
				}
			});
		}

		// Token: 0x0600730A RID: 29450 RVA: 0x000FCEEC File Offset: 0x000FB0EC
		private void OnOpen(MailView mailView)
		{
			UserMail mail = mailView.mail;
			if (!mail.isRead)
			{
				GameServerAPI.Dispatch(FluxActions.ReadMails(new long[]
				{
					mail.id
				}), delegate(FluxAction action)
				{
					mail.isRead = true;
					mailView.Refresh();
				});
			}
			this.mailDetail.SafeActive(true);
			this.mailDetail.Setup(mailView.mail, null, new Action<MailView>(this.OnClose), new Action<MailView>(this.OnClaim));
			this.mailContent.SafeActive(false);
			this.titleSign.SafeActive(false);
		}

		// Token: 0x0600730B RID: 29451 RVA: 0x000FCFA1 File Offset: 0x000FB1A1
		private void CloseMailDetail()
		{
			this.mailDetail.SafeActive(false);
			this.OnClose(this.mailDetail);
		}

		// Token: 0x0600730C RID: 29452 RVA: 0x000FCFBB File Offset: 0x000FB1BB
		private void OnClose(MailView mailView)
		{
			this.mailContent.SafeActive(true);
			this.titleSign.SafeActive(true);
		}

		// Token: 0x0600730D RID: 29453 RVA: 0x000FCFD8 File Offset: 0x000FB1D8
		private void OnClaim(MailView mailView)
		{
			GameServerAPI.Dispatch(FluxActions.ClaimMails(new long[]
			{
				mailView.mail.id
			}), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				mailView.mail.isClaimed = true;
				mailView.Refresh();
			});
		}

		// Token: 0x0600730E RID: 29454 RVA: 0x000FD021 File Offset: 0x000FB221
		private IEnumerator CheckExpiredMail()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			while (base.gameObject.activeInHierarchy)
			{
				ReadOnlyCollection<UserMail> items = GameServerAPI.UserMails.Items;
				bool flag = false;
				int i = 0;
				while (i < items.Count)
				{
					if (items[i].expiresAt - DateTime.UtcNow.ToUnixTimeS() <= 0L)
					{
						GameServerAPI.UserMails.Remove(items[i].Id);
						flag = true;
					}
					else
					{
						i++;
					}
				}
				if (flag)
				{
					this.Setup();
				}
				yield return wait;
			}
			yield break;
		}

		// Token: 0x04003040 RID: 12352
		public MailView mailDetail;

		// Token: 0x04003041 RID: 12353
		public Button buttonClaimAll;

		// Token: 0x04003042 RID: 12354
		public MailView template;

		// Token: 0x04003043 RID: 12355
		public List<MailView> listView = new List<MailView>();

		// Token: 0x04003044 RID: 12356
		[SerializeField]
		private RectTransform mailContent;

		// Token: 0x04003045 RID: 12357
		[SerializeField]
		private TextMeshProUGUI mailCountTxt;

		// Token: 0x04003046 RID: 12358
		private List<UserMail> userMails = new List<UserMail>();

		// Token: 0x04003047 RID: 12359
		[SerializeField]
		private RectTransform titleSign;

		// Token: 0x04003048 RID: 12360
		[SerializeField]
		private GameObject contentNoMail;
	}
}
