using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D54 RID: 3412
	public class BaseGameModeButton : ComponentLinker
	{
		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x060075EE RID: 30190 RVA: 0x00105C78 File Offset: 0x00103E78
		public Button Button
		{
			get
			{
				return base.Get<Button>("Button");
			}
		}

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x060075EF RID: 30191 RVA: 0x00105C85 File Offset: 0x00103E85
		public TextMeshProUGUI TextTitle
		{
			get
			{
				return base.Get<TextMeshProUGUI>("TextTitle");
			}
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x060075F0 RID: 30192 RVA: 0x00105C92 File Offset: 0x00103E92
		public Image ImgIcon
		{
			get
			{
				return base.Get<Image>("ImgIcon");
			}
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x060075F1 RID: 30193 RVA: 0x00105C9F File Offset: 0x00103E9F
		public TextMeshProUGUI TextDesc
		{
			get
			{
				return base.Get<TextMeshProUGUI>("TextDesc");
			}
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x060075F2 RID: 30194 RVA: 0x00105CAC File Offset: 0x00103EAC
		public Image ImgSubIcon
		{
			get
			{
				return base.Get<Image>("ImgSubIcon");
			}
		}

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x060075F3 RID: 30195 RVA: 0x00105CB9 File Offset: 0x00103EB9
		public string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x060075F4 RID: 30196 RVA: 0x00105CC4 File Offset: 0x00103EC4
		public void Init(GameModeVisual gameModeVisual)
		{
			this._gameModeVisual = gameModeVisual;
			if (this._gameModeVisual == null || !this._gameModeVisual.ShouldShowButton())
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.gameObject.SetActive(true);
			if (this.Button != null)
			{
				this.Button.onClick.RemoveAllListeners();
				this.Button.onClick.AddListener(new UnityAction(this.OnClick));
			}
			if (this._gameModeVisual.title.IsOk() && this.TextTitle != null)
			{
				this.TextTitle.text = I2L.SafeGet(this._gameModeVisual.title, this._gameModeVisual.title, null);
			}
			if (this._gameModeVisual.description.IsOk() && this.TextDesc != null)
			{
				this.TextDesc.text = I2L.SafeGet(this._gameModeVisual.description, this._gameModeVisual.description, null);
			}
			if (this._gameModeVisual.icon.IsOk() && this.ImgIcon != null)
			{
				this.ImgIcon.LoadSpriteAsync(this._gameModeVisual.icon, null);
			}
			if (this._gameModeVisual.subIcon.IsOk() && this.ImgSubIcon != null)
			{
				this.ImgSubIcon.LoadSpriteAsync(this._gameModeVisual.subIcon, null);
			}
			if (this._gameModeVisual.order >= 0)
			{
				base.transform.SetSiblingIndex(this._gameModeVisual.order);
			}
			this.Setup();
		}

		// Token: 0x060075F5 RID: 30197 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Setup()
		{
		}

		// Token: 0x060075F6 RID: 30198 RVA: 0x00105E68 File Offset: 0x00104068
		protected virtual void OnClick()
		{
			GameMode gameMode;
			if (HttpConstants.Current.gameModeDictV2.TryGetValue(this._gameModeVisual.gameMode, out gameMode))
			{
				MatchMaker.QueueMode(gameMode, 12, null);
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal(gameMode.analyticEvent, "lobby_arena"));
			}
		}

		// Token: 0x040031A0 RID: 12704
		[SerializeField]
		protected string _id;

		// Token: 0x040031A1 RID: 12705
		protected GameModeVisual _gameModeVisual;
	}
}
