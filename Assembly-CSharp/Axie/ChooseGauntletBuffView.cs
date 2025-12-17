using System;
using System.Collections;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D5D RID: 3421
	public class ChooseGauntletBuffView : BaseUIView
	{
		// Token: 0x06007629 RID: 30249 RVA: 0x00106978 File Offset: 0x00104B78
		private void Awake()
		{
			this._view.BtnReroll.onClick.AddListener(new UnityAction(this.OnRerollClicked));
			this._view.BtnChoose.onClick.AddListener(new UnityAction(this.OnChooseBuffClicked));
		}

		// Token: 0x0600762A RID: 30250 RVA: 0x001069C8 File Offset: 0x00104BC8
		protected override void OnBeforeShow(object initData)
		{
			this._viewData = (ChooseGauntletBuffView.ViewData)initData;
			this._buffInfo = Locators.DataSystem.Get<GameModeBuffInfos>(null).Get("gauntlet");
			this._lastRerollChance = this._viewData.buffData.reroll_chances;
			this._cacheUserQuantity = GameServerAPI.UserItems.GetQuantity(this._buffInfo.rerollItemId);
			this.UpdateTeamInfos();
			this.UpdateBuffItems();
			this.UpdateCooldown();
			this.UpdateBankroll();
			this.UpdateReroll();
			this._view.TfRerollGroup.gameObject.SetActive(this._buffInfo.AllowReroll);
			this._view.TextBuffDesc.text = string.Empty;
			this._view.BtnChoose.interactable = false;
			UnitySingleton<AudioManager>.instance.PlaySfxSound("rps_start", null);
		}

		// Token: 0x0600762B RID: 30251 RVA: 0x00106AA4 File Offset: 0x00104CA4
		public void UpdateRerollBuffs(GauntletChooseBuffData buffData)
		{
			this._viewData.buffData = buffData;
			if (this._viewData.buffData.reroll_chances != this._lastRerollChance)
			{
				this._lastRerollChance = this._viewData.buffData.reroll_chances;
				GameServerAPI.UserItems.Find(this._buffInfo.rerollItemId).quantity -= this._buffInfo.rerollItemQuantity;
			}
			this.UpdateBuffItems();
			this.UpdateReroll();
			this.UpdateBankroll();
			this._view.TextBuffDesc.text = string.Empty;
			this._view.BtnChoose.interactable = false;
			UnitySingleton<AudioManager>.instance.PlaySfxSound("rps_start", null);
		}

		// Token: 0x0600762C RID: 30252 RVA: 0x00106B60 File Offset: 0x00104D60
		private void UpdateTeamInfos()
		{
			ValueTuple<TeamData, TeamData> teams = this._viewData.buffData.GetTeams();
			TeamData item = teams.Item1;
			TeamData item2 = teams.Item2;
			this._view.LeftTeam.Init(item, 1.25f, true, true);
			this._view.RightTeam.Init(item2, 1.25f, false, true);
			if (item2 == null)
			{
				this._view.RightTeam.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600762D RID: 30253 RVA: 0x00106BD4 File Offset: 0x00104DD4
		private void UpdateBuffItems()
		{
			this._view.PrefabBuff.gameObject.SetActive(false);
			this._choosingBuffView = null;
			this._buffViews.ForEach(delegate(ChooseGauntletBuffView.BuffView view)
			{
				UnityEngine.Object.Destroy(view.GameObject);
			});
			this._buffViews.Clear();
			string[] game_buff_candidates = this._viewData.buffData.game_buff_candidates;
			for (int i = 0; i < game_buff_candidates.Length; i++)
			{
				string buffId = game_buff_candidates[i];
				ComponentLinker linker = UnityEngine.Object.Instantiate<ComponentLinker>(this._view.PrefabBuff, this._view.TfBuffGroup);
				ChooseGauntletBuffView.BuffView buffView = new ChooseGauntletBuffView.BuffView(linker, buffId);
				buffView.GameObject.SetActive(true);
				buffView.Button.onClick.AddListener(delegate
				{
					this.OnBuffChosen(buffView);
				});
				this._buffViews.Add(buffView);
			}
		}

		// Token: 0x0600762E RID: 30254 RVA: 0x00106CD8 File Offset: 0x00104ED8
		private void OnBuffChosen(ChooseGauntletBuffView.BuffView buffView)
		{
			this._choosingBuffView = buffView;
			this._buffViews.ForEach(delegate(ChooseGauntletBuffView.BuffView bView)
			{
				bool flag = bView == buffView;
				bView.Button.interactable = !flag;
				bView.ImgBG.sprite = (flag ? this._view.SprItemBGSelected : this._view.SprItemBGNormal);
			});
			StatusInfo info = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(this._choosingBuffView.BuffId);
			this._view.TextBuffDesc.text = info.LDesc();
			this._view.BtnChoose.interactable = true;
		}

		// Token: 0x0600762F RID: 30255 RVA: 0x00106D5F File Offset: 0x00104F5F
		private void OnRerollClicked()
		{
			Action<RequestJson> requester = this._viewData.requester;
			if (requester != null)
			{
				requester(RequestJsons.RerollGauntletBuff());
			}
			this._view.BtnReroll.interactable = false;
			GauntletView.NeedToRefetchRerollItemQuantity = true;
		}

		// Token: 0x06007630 RID: 30256 RVA: 0x00106D94 File Offset: 0x00104F94
		private void OnChooseBuffClicked()
		{
			Action<RequestJson> requester = this._viewData.requester;
			if (requester != null)
			{
				requester(RequestJsons.ChooseGauntletBuff(this._choosingBuffView.BuffId));
			}
			this._view.BtnChoose.interactable = false;
			this._view.BtnReroll.interactable = false;
			this._buffViews.ForEach(delegate(ChooseGauntletBuffView.BuffView bView)
			{
				bView.Button.interactable = false;
			});
		}

		// Token: 0x06007631 RID: 30257 RVA: 0x00106E14 File Offset: 0x00105014
		private void UpdateCooldown()
		{
			this._view.ImgRemainTime.DOKill(false);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this._view.ImgRemainTime.transform.DORotate(new Vector3(0f, 0f, -180f), 0.5f, RotateMode.LocalAxisAdd));
			sequence.AppendInterval(1f);
			sequence.Append(this._view.ImgRemainTime.transform.DORotate(new Vector3(0f, 0f, -180f), 0.5f, RotateMode.LocalAxisAdd));
			sequence.SetLoops(-1);
			sequence.SetTarget(this._view.ImgRemainTime);
			Runner.StartCoroutine(this.Countdown(), null);
		}

		// Token: 0x06007632 RID: 30258 RVA: 0x00106ED8 File Offset: 0x001050D8
		private void UpdateReroll()
		{
			ItemInfo info = Locators.DataSystem.Get<ItemInfos>(null).Get(this._buffInfo.rerollItemId);
			bool flag = GameServerAPI.UserItems.GetQuantity(this._buffInfo.rerollItemId) >= this._buffInfo.rerollItemQuantity;
			bool flag2 = this._viewData.buffData.reroll_chances > 0;
			int num = Mathf.Min(this._buffInfo.maxRerollTime, this._cacheUserQuantity) - this._viewData.buffData.reroll_chances;
			this._view.BtnReroll.interactable = (flag && flag2);
			this._view.ImgRerollPriceItem.sprite = info.GetSprite();
			this._view.TextRerollPriceQuantity.text = this._buffInfo.rerollItemQuantity.ToSeprateNumber(" ");
			this._view.TextRerollPriceQuantity.color = (flag ? ColorConstants.DefaultText : Color.red);
			this._view.TextRerollRemain.text = string.Format("{0}/{1}", num, this._buffInfo.maxRerollTime);
		}

		// Token: 0x06007633 RID: 30259 RVA: 0x00107000 File Offset: 0x00105200
		private void UpdateBankroll()
		{
			List<string> list = new List<string>();
			list.Add(this._buffInfo.rerollItemId);
			this._view.PoolBankroll.Clear();
			foreach (string itemId in list)
			{
				new BankrollView(this._view.PoolBankroll.Get<ComponentLinker>(), itemId);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(this._view.PoolBankroll.Root as RectTransform);
		}

		// Token: 0x06007634 RID: 30260 RVA: 0x001070A0 File Offset: 0x001052A0
		private IEnumerator Countdown()
		{
			int cooldown = this._buffInfo.chooseBuffTime;
			WaitForSeconds waitForOneSecond = new WaitForSeconds(1f);
			while (cooldown > 0)
			{
				this._view.TextRemainTime.text = cooldown.ToString();
				yield return waitForOneSecond;
				cooldown--;
			}
			this._view.TextRemainTime.text = cooldown.ToString();
			if (this._view.BtnChoose.interactable && this._choosingBuffView != null)
			{
				this.OnChooseBuffClicked();
			}
			else
			{
				this._buffViews.ForEach(delegate(ChooseGauntletBuffView.BuffView bView)
				{
					bView.Button.interactable = false;
				});
			}
			if (this._viewData.autoClose)
			{
				this.Hide();
			}
			yield break;
		}

		// Token: 0x040031B6 RID: 12726
		[SerializeField]
		private ChooseGauntletBuffView.View _view;

		// Token: 0x040031B7 RID: 12727
		private ChooseGauntletBuffView.ViewData _viewData;

		// Token: 0x040031B8 RID: 12728
		private GameModeBuffInfo _buffInfo;

		// Token: 0x040031B9 RID: 12729
		private int _lastRerollChance;

		// Token: 0x040031BA RID: 12730
		private ChooseGauntletBuffView.BuffView _choosingBuffView;

		// Token: 0x040031BB RID: 12731
		private List<ChooseGauntletBuffView.BuffView> _buffViews = new List<ChooseGauntletBuffView.BuffView>();

		// Token: 0x040031BC RID: 12732
		private int _cacheUserQuantity;

		// Token: 0x02000D5E RID: 3422
		public class ViewData
		{
			// Token: 0x040031BD RID: 12733
			public GauntletChooseBuffData buffData;

			// Token: 0x040031BE RID: 12734
			public Action<RequestJson> requester;

			// Token: 0x040031BF RID: 12735
			public bool autoClose;
		}

		// Token: 0x02000D5F RID: 3423
		[Serializable]
		private class View
		{
			// Token: 0x17001477 RID: 5239
			// (get) Token: 0x06007637 RID: 30263 RVA: 0x001070C2 File Offset: 0x001052C2
			public Image ImgRemainTime
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x17001478 RID: 5240
			// (get) Token: 0x06007638 RID: 30264 RVA: 0x001070D0 File Offset: 0x001052D0
			public TextMeshProUGUI TextRemainTime
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x17001479 RID: 5241
			// (get) Token: 0x06007639 RID: 30265 RVA: 0x001070DE File Offset: 0x001052DE
			public RectTransform TfBuffGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(2);
				}
			}

			// Token: 0x1700147A RID: 5242
			// (get) Token: 0x0600763A RID: 30266 RVA: 0x001070EC File Offset: 0x001052EC
			public ComponentLinker PrefabBuff
			{
				get
				{
					return this._linker.UnsafeGet<ComponentLinker>(3);
				}
			}

			// Token: 0x1700147B RID: 5243
			// (get) Token: 0x0600763B RID: 30267 RVA: 0x001070FA File Offset: 0x001052FA
			public RectTransform TfRerollGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(4);
				}
			}

			// Token: 0x1700147C RID: 5244
			// (get) Token: 0x0600763C RID: 30268 RVA: 0x00107108 File Offset: 0x00105308
			public Button BtnReroll
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x1700147D RID: 5245
			// (get) Token: 0x0600763D RID: 30269 RVA: 0x00107116 File Offset: 0x00105316
			public TextMeshProUGUI TextRerollRemain
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(6);
				}
			}

			// Token: 0x1700147E RID: 5246
			// (get) Token: 0x0600763E RID: 30270 RVA: 0x00107124 File Offset: 0x00105324
			public Image ImgRerollPriceItem
			{
				get
				{
					return this._linker.UnsafeGet<Image>(7);
				}
			}

			// Token: 0x1700147F RID: 5247
			// (get) Token: 0x0600763F RID: 30271 RVA: 0x00107132 File Offset: 0x00105332
			public TextMeshProUGUI TextRerollPriceQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(8);
				}
			}

			// Token: 0x17001480 RID: 5248
			// (get) Token: 0x06007640 RID: 30272 RVA: 0x00107140 File Offset: 0x00105340
			public TeamAvatarView LeftTeam
			{
				get
				{
					return this._linker.UnsafeGet<TeamAvatarView>(9);
				}
			}

			// Token: 0x17001481 RID: 5249
			// (get) Token: 0x06007641 RID: 30273 RVA: 0x0010714F File Offset: 0x0010534F
			public TeamAvatarView RightTeam
			{
				get
				{
					return this._linker.UnsafeGet<TeamAvatarView>(10);
				}
			}

			// Token: 0x17001482 RID: 5250
			// (get) Token: 0x06007642 RID: 30274 RVA: 0x0010715E File Offset: 0x0010535E
			public Button BtnChoose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(11);
				}
			}

			// Token: 0x17001483 RID: 5251
			// (get) Token: 0x06007643 RID: 30275 RVA: 0x0010716D File Offset: 0x0010536D
			public TextMeshProUGUI TextBuffDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(12);
				}
			}

			// Token: 0x17001484 RID: 5252
			// (get) Token: 0x06007644 RID: 30276 RVA: 0x0010717C File Offset: 0x0010537C
			public MonoBehaviourPool PoolBankroll
			{
				get
				{
					return this._linker.UnsafeGet<MonoBehaviourPool>(13);
				}
			}

			// Token: 0x040031C0 RID: 12736
			[SerializeField]
			private ComponentLinker _linker;

			// Token: 0x040031C1 RID: 12737
			public Sprite SprItemBGNormal;

			// Token: 0x040031C2 RID: 12738
			public Sprite SprItemBGSelected;
		}

		// Token: 0x02000D60 RID: 3424
		private class BuffView
		{
			// Token: 0x17001485 RID: 5253
			// (get) Token: 0x06007646 RID: 30278 RVA: 0x0010718B File Offset: 0x0010538B
			// (set) Token: 0x06007647 RID: 30279 RVA: 0x00107193 File Offset: 0x00105393
			public string BuffId { get; private set; }

			// Token: 0x17001486 RID: 5254
			// (get) Token: 0x06007648 RID: 30280 RVA: 0x0010719C File Offset: 0x0010539C
			public GameObject GameObject
			{
				get
				{
					return this._linker.gameObject;
				}
			}

			// Token: 0x17001487 RID: 5255
			// (get) Token: 0x06007649 RID: 30281 RVA: 0x001071A9 File Offset: 0x001053A9
			public Button Button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x17001488 RID: 5256
			// (get) Token: 0x0600764A RID: 30282 RVA: 0x001071B7 File Offset: 0x001053B7
			public Image ImgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x17001489 RID: 5257
			// (get) Token: 0x0600764B RID: 30283 RVA: 0x001071C5 File Offset: 0x001053C5
			public Image ImgBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(2);
				}
			}

			// Token: 0x1700148A RID: 5258
			// (get) Token: 0x0600764C RID: 30284 RVA: 0x001071D3 File Offset: 0x001053D3
			public TooltipSource TooltipSource
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(3);
				}
			}

			// Token: 0x0600764D RID: 30285 RVA: 0x001071E4 File Offset: 0x001053E4
			public BuffView(ComponentLinker linker, string buffId)
			{
				this.BuffId = buffId;
				this._linker = linker;
				StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(this.BuffId);
				this.ImgIcon.LoadSpriteAsync(statusInfo.image, null);
				this.TooltipSource.staticText = buffId;
			}

			// Token: 0x040031C4 RID: 12740
			private readonly ComponentLinker _linker;
		}
	}
}
