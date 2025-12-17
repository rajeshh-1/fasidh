using System;
using System.Linq;
using Axie;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000053 RID: 83
public class UserConfirmPopup : BaseUIView
{
	// Token: 0x060001CE RID: 462 RVA: 0x00007C5B File Offset: 0x00005E5B
	protected override void OnBeforeShow(object initData)
	{
		this.viewData = (UserConfirmPopup.ViewData)initData;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00007C6C File Offset: 0x00005E6C
	protected override void OnShown()
	{
		this.titleText.SafeText(this.viewData.title);
		this.messageText.SafeText(this.viewData.message);
		this.yesText.SafeText(this.viewData.yes);
		this.noText.SafeText(this.viewData.no);
		this.popupFrame.autoTitleColor = false;
		this.popupFrame.SetTitleColor(this.viewData.titleColor);
		this.buttonClose.SafeActive(this.viewData.closable);
		this.buttonYes.SafeActive(this.viewData.yes.IsOk());
		this.buttonNo.SafeActive(this.viewData.no.IsOk());
		if (this.viewData.buttonsLayout == UserConfirmPopup.ButtonsLayout.YesNo)
		{
			this.buttonNo.transform.SetAsLastSibling();
		}
		else if (this.viewData.buttonsLayout == UserConfirmPopup.ButtonsLayout.NoYes)
		{
			this.buttonYes.transform.SetAsLastSibling();
		}
		((Image)this.buttonYes.targetGraphic).sprite = (this.viewData.focusYes ? this.redSprite : this.normalSprite);
		TMP_Text tmp = this.nameText;
		IProfileData profile = this.viewData.profile;
		tmp.SafeText((profile != null) ? profile.name : null);
		this.avatarView.Setup(this.viewData.profile);
		this.profilePanel.SafeActive(this.viewData.profile != null);
		foreach (RectTransform rectTransform in from r in this.layoutGroups
		where r != null
		select r)
		{
			this.RebuildLayout_ForChildren(rectTransform, null);
		}
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00007E64 File Offset: 0x00006064
	public void OnClickYes()
	{
		Action<bool> onConfirm = this.viewData.onConfirm;
		if (onConfirm != null)
		{
			onConfirm(true);
		}
		this.Hide();
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00007E83 File Offset: 0x00006083
	public void OnClickNo()
	{
		Action<bool> onConfirm = this.viewData.onConfirm;
		if (onConfirm != null)
		{
			onConfirm(false);
		}
		this.Hide();
	}

	// Token: 0x040000B5 RID: 181
	public Button buttonClose;

	// Token: 0x040000B6 RID: 182
	public Button buttonYes;

	// Token: 0x040000B7 RID: 183
	public Button buttonNo;

	// Token: 0x040000B8 RID: 184
	public UserAvatarView avatarView;

	// Token: 0x040000B9 RID: 185
	public TextMeshProUGUI titleText;

	// Token: 0x040000BA RID: 186
	public TextMeshProUGUI messageText;

	// Token: 0x040000BB RID: 187
	public TextMeshProUGUI nameText;

	// Token: 0x040000BC RID: 188
	public TextMeshProUGUI yesText;

	// Token: 0x040000BD RID: 189
	public TextMeshProUGUI noText;

	// Token: 0x040000BE RID: 190
	public GameObject profilePanel;

	// Token: 0x040000BF RID: 191
	public PopupFrame popupFrame;

	// Token: 0x040000C0 RID: 192
	public Sprite redSprite;

	// Token: 0x040000C1 RID: 193
	public Sprite normalSprite;

	// Token: 0x040000C2 RID: 194
	public RectTransform[] layoutGroups = new RectTransform[0];

	// Token: 0x040000C3 RID: 195
	private UserConfirmPopup.ViewData viewData;

	// Token: 0x02000054 RID: 84
	public enum ButtonsLayout
	{
		// Token: 0x040000C5 RID: 197
		YesNo,
		// Token: 0x040000C6 RID: 198
		NoYes
	}

	// Token: 0x02000055 RID: 85
	public class ViewData
	{
		// Token: 0x040000C7 RID: 199
		public string title;

		// Token: 0x040000C8 RID: 200
		public string message;

		// Token: 0x040000C9 RID: 201
		public string yes = I2L.yes;

		// Token: 0x040000CA RID: 202
		public string no = I2L.no;

		// Token: 0x040000CB RID: 203
		public IProfileData profile;

		// Token: 0x040000CC RID: 204
		public bool closable;

		// Token: 0x040000CD RID: 205
		public UserConfirmPopup.ButtonsLayout buttonsLayout;

		// Token: 0x040000CE RID: 206
		public bool focusYes;

		// Token: 0x040000CF RID: 207
		public PopupFrame.TitleColor titleColor;

		// Token: 0x040000D0 RID: 208
		public Action<bool> onConfirm;
	}
}
