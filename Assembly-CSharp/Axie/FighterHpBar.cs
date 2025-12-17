using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Coffee.UIExtensions;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using Origin.State;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200091F RID: 2335
	public class FighterHpBar : MonoBehaviour, IPointerUpHandler, IEventSystemHandler
	{
		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x060061A7 RID: 24999 RVA: 0x000BF1A9 File Offset: 0x000BD3A9
		// (set) Token: 0x060061A8 RID: 25000 RVA: 0x000BF1B1 File Offset: 0x000BD3B1
		private string fighterId { get; set; }

		// Token: 0x060061A9 RID: 25001 RVA: 0x000BF1BC File Offset: 0x000BD3BC
		private void Awake()
		{
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterHP, delegate(object param)
			{
				this.OnSetFighterHp((SetAxieHPParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterShield, delegate(object param)
			{
				this.OnSetFighterShield((SetCharacterShieldParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterStatuses, delegate(object param)
			{
				this.OnSetFighterStatuses((SetAllBuffsParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSetFighterIntents, delegate(object param)
			{
				this.OnSetFighterIntents((SetAllIntentsParam)param);
			});
		}

		// Token: 0x060061AA RID: 25002 RVA: 0x000BF218 File Offset: 0x000BD418
		private void OnEnable()
		{
			FighterHpBar.onShowPercent += this.OnShowPercent;
		}

		// Token: 0x060061AB RID: 25003 RVA: 0x000BF22B File Offset: 0x000BD42B
		private void OnDisable()
		{
			FighterHpBar.onShowPercent -= this.OnShowPercent;
		}

		// Token: 0x060061AC RID: 25004 RVA: 0x000BF23E File Offset: 0x000BD43E
		public void Reset()
		{
			this.ResetStatuses();
			this.ResetIntents();
		}

		// Token: 0x060061AD RID: 25005 RVA: 0x000BF24C File Offset: 0x000BD44C
		public void SetInfo(string theFighterId, AxieClass @class, int hp, int theMaxHp)
		{
			this.fighterId = theFighterId;
			this.maxHp = Mathf.Max(this.maxHp, Mathf.Max(hp, theMaxHp));
			this.UpdateHP(hp, this.maxHp);
		}

		// Token: 0x060061AE RID: 25006 RVA: 0x000BF27B File Offset: 0x000BD47B
		private void OnSetFighterHp(SetAxieHPParam param)
		{
			if (string.CompareOrdinal(this.fighterId, param.fighterId) == 0)
			{
				this.UpdateHP(param.hp, param.maxHp);
			}
		}

		// Token: 0x060061AF RID: 25007 RVA: 0x000BF2A2 File Offset: 0x000BD4A2
		private void OnSetFighterShield(SetCharacterShieldParam param)
		{
			if (string.CompareOrdinal(this.fighterId, param.fighterId) == 0)
			{
				this.UpdateShield(param.val);
			}
		}

		// Token: 0x060061B0 RID: 25008 RVA: 0x000BF2C3 File Offset: 0x000BD4C3
		private void OnSetFighterStatuses(SetAllBuffsParam param)
		{
			if (string.CompareOrdinal(this.fighterId, param.fighterId) == 0)
			{
				this.SetStatuses(param.statuses);
			}
		}

		// Token: 0x060061B1 RID: 25009 RVA: 0x000BF2E4 File Offset: 0x000BD4E4
		private void OnSetFighterIntents(SetAllIntentsParam param)
		{
			if (string.CompareOrdinal(this.fighterId, param.fighterId) == 0)
			{
				this.SetIntents(param.intents);
			}
		}

		// Token: 0x060061B2 RID: 25010 RVA: 0x000BF308 File Offset: 0x000BD508
		private void OnShowPercent(string group, bool show)
		{
			if (this.showingPer || group != this.groupId || this.percentText == null || this.hpText == null)
			{
				return;
			}
			this.showingPer = true;
			this.percentText.alpha = 0f;
			this.hpText.alpha = 1f;
			this.percentText.SafeActive(true);
			this.hpText.SafeActive(true);
			TweenerCore<float, float, FloatOptions> t = DOTween.To(() => this.percentText.alpha, delegate(float x)
			{
				this.percentText.alpha = x;
			}, 1f, 0.7f);
			TweenerCore<float, float, FloatOptions> t2 = DOTween.To(() => this.hpText.alpha, delegate(float x)
			{
				this.hpText.alpha = x;
			}, 0f, 1f);
			TweenerCore<float, float, FloatOptions> t3 = DOTween.To(() => this.percentText.alpha, delegate(float x)
			{
				this.percentText.alpha = x;
			}, 0f, 0.3f);
			TweenerCore<float, float, FloatOptions> t4 = DOTween.To(() => this.hpText.alpha, delegate(float x)
			{
				this.hpText.alpha = x;
			}, 1f, 0.5f);
			DOTween.Sequence().Append(DOTween.Sequence().Append(t).Join(t2)).AppendInterval(2f).Append(DOTween.Sequence().Append(t3).Join(t4)).OnComplete(delegate
			{
				this.percentText.alpha = 0f;
				this.hpText.alpha = 1f;
				this.showingPer = false;
			});
		}

		// Token: 0x060061B3 RID: 25011 RVA: 0x000BF474 File Offset: 0x000BD674
		public void OnPointerUp(PointerEventData eventData)
		{
			if (this.percentText == null)
			{
				return;
			}
			FighterHpBar.ShowPercentEvent showPercentEvent = FighterHpBar.onShowPercent;
			if (showPercentEvent == null)
			{
				return;
			}
			showPercentEvent(this.groupId, !this.percentText.gameObject.activeSelf);
		}

		// Token: 0x140002E9 RID: 745
		// (add) Token: 0x060061B4 RID: 25012 RVA: 0x000BF4B0 File Offset: 0x000BD6B0
		// (remove) Token: 0x060061B5 RID: 25013 RVA: 0x000BF4E4 File Offset: 0x000BD6E4
		public static event FighterHpBar.ShowPercentEvent onShowPercent;

		// Token: 0x060061B6 RID: 25014 RVA: 0x000BF517 File Offset: 0x000BD717
		private void Update()
		{
			this.OnUpdateHp();
			this.OnUpdateShield();
		}

		// Token: 0x060061B7 RID: 25015 RVA: 0x000BF525 File Offset: 0x000BD725
		private void OnUpdateHp()
		{
			if (!this.hpSmoothValue.isDone)
			{
				this.hpSmoothValue.OnUpdate(Time.deltaTime * 2f);
				this.SetHpProcess((float)this.hpSmoothValue.currentValue / (float)this.maxHp);
			}
		}

		// Token: 0x060061B8 RID: 25016 RVA: 0x000BF564 File Offset: 0x000BD764
		public void UpdateHP(int tartgetHP, int theMaxHp)
		{
			this.maxHp = theMaxHp;
			if (tartgetHP != this.hpSmoothValue.targetValue)
			{
				this.hpSmoothValue.SetValue((float)tartgetHP, 0.5f);
				this.hpText.SafeText(this.showMaxHP ? string.Format("{0}/{1}", tartgetHP, theMaxHp) : string.Format("{0}", tartgetHP));
				this.percentText.SafeText(string.Format("{0}%", (int)((float)(tartgetHP * 100) / (float)this.maxHp)));
			}
		}

		// Token: 0x060061B9 RID: 25017 RVA: 0x000BF5FC File Offset: 0x000BD7FC
		[Button]
		private void SetHpProcess(float hpAmount)
		{
			this.SetHpProcessDelay(hpAmount);
			this.hpSlider.value = hpAmount;
			this.hpFillImage.enabled = (hpAmount > 0f);
			if (this.gradient != null)
			{
				foreach (FighterHpBar.ColorRange colorRange in this.colorRanges)
				{
					if (hpAmount <= colorRange.to && hpAmount > colorRange.from)
					{
						this.gradient.color1 = colorRange.fromColor;
						this.gradient.color2 = colorRange.toColor;
						break;
					}
				}
			}
		}

		// Token: 0x060061BA RID: 25018 RVA: 0x000BF6B4 File Offset: 0x000BD8B4
		private void SetHpProcessDelay(float hpAmount)
		{
			FighterHpBar.<>c__DisplayClass38_0 CS$<>8__locals1 = new FighterHpBar.<>c__DisplayClass38_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.hpAmount = hpAmount;
			if (this.lastHpAmount >= 0f)
			{
				this.RunAfterSeconds(1f, delegate
				{
					base.<SetHpProcessDelay>g__SetHpDelay|0(CS$<>8__locals1.hpAmount);
				});
			}
			else
			{
				CS$<>8__locals1.<SetHpProcessDelay>g__SetHpDelay|0(CS$<>8__locals1.hpAmount);
			}
			this.lastHpAmount = CS$<>8__locals1.hpAmount;
		}

		// Token: 0x060061BB RID: 25019 RVA: 0x000BF714 File Offset: 0x000BD914
		private void ResetIntents()
		{
			foreach (Image image in from icon in this.intentViews
			where icon.gameObject.activeSelf
			select icon)
			{
				image.transform.DOKill(true);
				image.gameObject.SetActive(false);
			}
		}

		// Token: 0x060061BC RID: 25020 RVA: 0x000BF798 File Offset: 0x000BD998
		private void AddIntent(string type)
		{
			IntentInfo intentInfo = Locator<DataSystem>.Instance.Get<IntentInfos>(null).Get(type);
			if (intentInfo == null || intentInfo.image.IsNullOrEmpty())
			{
				return;
			}
			Image rawImage = null;
			foreach (Image image in this.intentViews)
			{
				if (image.name == type)
				{
					rawImage = image;
					break;
				}
			}
			if (rawImage == null)
			{
				rawImage = UnityEngine.Object.Instantiate<Image>(this.prefabIntent, Vector3.zero, Quaternion.identity, this.intentHolder);
				this.intentViews.Add(rawImage);
			}
			else if (!rawImage.gameObject.activeSelf)
			{
				rawImage.transform.SetAsLastSibling();
			}
			rawImage.SafeActive(true);
			rawImage.name = type;
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync("intent/" + type + ".png", delegate(string _, Sprite sprite)
			{
				rawImage.sprite = sprite;
				AspectRatioFitter component = rawImage.GetComponent<AspectRatioFitter>();
				if (component != null)
				{
					component.aspectRatio = sprite.rect.width / sprite.rect.height;
				}
			}, null);
			TooltipSource tooltipSource = rawImage.gameObject.GetComponent<TooltipSource>();
			if (tooltipSource == null)
			{
				tooltipSource = rawImage.gameObject.AddComponent<TooltipSource>();
			}
			tooltipSource.type = TooltipType.Intent;
			tooltipSource.staticText = type;
			this.AlignIntents();
		}

		// Token: 0x060061BD RID: 25021 RVA: 0x000BF914 File Offset: 0x000BDB14
		private void RemoveIntent(string type)
		{
			IEnumerable<Image> source = this.intentViews;
			Func<Image, bool> <>9__0;
			Func<Image, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((Image view) => view.name == type));
			}
			using (IEnumerator<Image> enumerator = source.Where(predicate).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Image view = enumerator.Current;
					if (view.gameObject.activeSelf)
					{
						Transform transform = view.transform;
						transform.DOKill(true);
						transform.localScale = Vector3.one;
						view.transform.DOScale(4f, 0.5f).OnComplete(delegate
						{
							view.transform.localScale = Vector3.one;
							view.gameObject.SetActive(false);
						}).SetTarget(transform);
					}
				}
			}
		}

		// Token: 0x060061BE RID: 25022 RVA: 0x000BFA04 File Offset: 0x000BDC04
		private void SetIntents(List<string> intents)
		{
			this.intentRoot.SafeActive(intents.Count > 0);
			foreach (string type in intents)
			{
				this.AddIntent(type);
			}
			using (List<Image>.Enumerator enumerator2 = this.intentViews.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Image intentIcon = enumerator2.Current;
					if (intentIcon.gameObject.activeSelf && intents.All((string x) => x != intentIcon.name))
					{
						this.RemoveIntent(intentIcon.name);
					}
				}
			}
			this.AlignIntents();
		}

		// Token: 0x060061BF RID: 25023 RVA: 0x000BFAEC File Offset: 0x000BDCEC
		private void AlignIntents()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.intentHolder);
			this.RunAfterFrames(2, delegate
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.intentHolder);
			});
		}

		// Token: 0x060061C0 RID: 25024 RVA: 0x000BFB10 File Offset: 0x000BDD10
		private void OnUpdateShield()
		{
			if (!this.shieldSmoothValue.isDone)
			{
				this.shieldSmoothValue.OnUpdate(Time.deltaTime);
				this.shieldText.SafeText(this.shieldSmoothValue.currentValue.ToString());
			}
			this.shieldImage.SafeActive(this.shieldSmoothValue.currentValue > 0);
		}

		// Token: 0x060061C1 RID: 25025 RVA: 0x000BFB74 File Offset: 0x000BDD74
		public void UpdateShield(int val)
		{
			if (this.shieldSmoothValue.targetValue != val)
			{
				this.shieldSmoothValue.SetValue((float)val, 0.5f);
				this.shieldText.SafeText(this.shieldSmoothValue.currentValue.ToString());
			}
		}

		// Token: 0x060061C2 RID: 25026 RVA: 0x000BFBC0 File Offset: 0x000BDDC0
		private void ResetStatuses()
		{
			foreach (StatusView statusView in from view in this.statusViews
			where view.gameObject.activeSelf
			select view)
			{
				statusView.transform.DOKill(true);
				statusView.gameObject.SetActive(false);
			}
		}

		// Token: 0x060061C3 RID: 25027 RVA: 0x000BFC44 File Offset: 0x000BDE44
		private void AddStatus(StatusState state)
		{
			StatusView statusView = this.statusViews.FirstOrDefault((StatusView view) => view.id == state.Info.Id);
			bool flag = false;
			if (statusView != null)
			{
				flag = (statusView.stack == state.Stacks && statusView.turn == state.Turns && statusView.active == state.IsActive);
			}
			bool flag2 = statusView == null || !statusView.gameObject.activeSelf || !flag;
			if (statusView == null)
			{
				statusView = UnityEngine.Object.Instantiate<StatusView>(this.prefabStatus, Vector3.zero, Quaternion.identity, this.statusHolder);
				this.statusViews.Add(statusView);
			}
			else if (!statusView.gameObject.activeSelf)
			{
				statusView.transform.SetAsLastSibling();
			}
			statusView.SafeActive(true);
			statusView.Setup(state);
			statusView.SetTooltipVisible(true);
			TooltipSource tooltipSource = statusView.gameObject.GetComponent<TooltipSource>();
			if (tooltipSource == null)
			{
				tooltipSource = statusView.gameObject.AddComponent<TooltipSource>();
			}
			tooltipSource.type = TooltipType.Status;
			tooltipSource.staticText = state.Info.statusCode;
			this.AlignStatuses();
			StatusInfo master = state.Info.master;
			if (flag2)
			{
				statusView.Emphasize();
				FighterFigure componentInParent = base.GetComponentInParent<FighterFigure>();
				if (componentInParent != null)
				{
					if (master.id == "Rage")
					{
						componentInParent.fighterEffect.PlayBuff("rage", null);
						return;
					}
					if (master.id == "Fury")
					{
						componentInParent.fighterEffect.PlayBuff("fury_form", null);
						return;
					}
					if (master.id == "Stealth")
					{
						componentInParent.fighterEffect.PlayBuff("stealth", null);
					}
				}
			}
		}

		// Token: 0x060061C4 RID: 25028 RVA: 0x000BFE28 File Offset: 0x000BE028
		private void RemoveStatus(uint id)
		{
			IEnumerable<StatusView> source = this.statusViews;
			Func<StatusView, bool> <>9__0;
			Func<StatusView, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((StatusView view) => view.id == id));
			}
			using (IEnumerator<StatusView> enumerator = source.Where(predicate).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					StatusView view = enumerator.Current;
					if (view.gameObject.activeSelf)
					{
						Transform transform = view.transform;
						transform.DOKill(true);
						transform.localScale = Vector3.one;
						view.transform.DOScale(4f, 0.5f).OnComplete(delegate
						{
							view.transform.localScale = Vector3.one;
							view.gameObject.SetActive(false);
						}).SetTarget(transform);
						StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(view.type);
						FighterFigure componentInParent = base.GetComponentInParent<FighterFigure>();
						if (statusInfo != null && componentInParent != null)
						{
							if (statusInfo.id == "Fury")
							{
								componentInParent.fighterEffect.HideBuff("fury_form");
							}
							else if (statusInfo.id == "Stealth")
							{
								componentInParent.fighterEffect.HideBuff("stealth");
							}
						}
					}
				}
			}
		}

		// Token: 0x060061C5 RID: 25029 RVA: 0x000BFFA8 File Offset: 0x000BE1A8
		private void SetStatuses(List<StatusState> statuses)
		{
			this.prefabStatus.SafeActive(false);
			foreach (StatusState statusState in statuses)
			{
				if (statusState.ShouldShowStacks || statusState.ShouldShowTurns)
				{
					this.AddStatus(statusState);
				}
				else
				{
					this.RemoveStatus(statusState.Info.Id);
				}
			}
			using (List<StatusView>.Enumerator enumerator2 = this.statusViews.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					StatusView view = enumerator2.Current;
					if (view.gameObject.activeSelf && statuses.All((StatusState x) => x.Info.Id != view.id))
					{
						this.RemoveStatus(view.id);
					}
				}
			}
			this.AlignStatuses();
		}

		// Token: 0x060061C6 RID: 25030 RVA: 0x000C00A8 File Offset: 0x000BE2A8
		private void AlignStatuses()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.statusHolder);
			this.RunAfterFrames(2, delegate
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.statusHolder);
			});
		}

		// Token: 0x04002264 RID: 8804
		public Transform root;

		// Token: 0x04002266 RID: 8806
		private bool showingPer;

		// Token: 0x04002268 RID: 8808
		public Slider hpSlider;

		// Token: 0x04002269 RID: 8809
		public Slider hpSliderDelay;

		// Token: 0x0400226A RID: 8810
		public Image hpFillImage;

		// Token: 0x0400226B RID: 8811
		public Image hpFillImageDelay;

		// Token: 0x0400226C RID: 8812
		public TextMeshProUGUI hpText;

		// Token: 0x0400226D RID: 8813
		public TextMeshProUGUI percentText;

		// Token: 0x0400226E RID: 8814
		public string groupId = "default";

		// Token: 0x0400226F RID: 8815
		public bool showMaxHP;

		// Token: 0x04002270 RID: 8816
		[Header("Gradient")]
		public UIGradient gradient;

		// Token: 0x04002271 RID: 8817
		public List<FighterHpBar.ColorRange> colorRanges = new List<FighterHpBar.ColorRange>();

		// Token: 0x04002272 RID: 8818
		private int maxHp;

		// Token: 0x04002273 RID: 8819
		private float lastHpAmount = -1f;

		// Token: 0x04002274 RID: 8820
		private readonly SmoothNumber hpSmoothValue = new SmoothNumber();

		// Token: 0x04002275 RID: 8821
		public Transform intentRoot;

		// Token: 0x04002276 RID: 8822
		public RectTransform intentHolder;

		// Token: 0x04002277 RID: 8823
		public Image prefabIntent;

		// Token: 0x04002278 RID: 8824
		private readonly List<Image> intentViews = new List<Image>();

		// Token: 0x04002279 RID: 8825
		public TextMeshProUGUI shieldText;

		// Token: 0x0400227A RID: 8826
		public Image shieldImage;

		// Token: 0x0400227B RID: 8827
		private readonly SmoothNumber shieldSmoothValue = new SmoothNumber();

		// Token: 0x0400227C RID: 8828
		public RectTransform statusHolder;

		// Token: 0x0400227D RID: 8829
		public StatusView prefabStatus;

		// Token: 0x0400227E RID: 8830
		private readonly List<StatusView> statusViews = new List<StatusView>();

		// Token: 0x02000920 RID: 2336
		// (Invoke) Token: 0x060061D8 RID: 25048
		public delegate void ShowPercentEvent(string groupId, bool show);

		// Token: 0x02000921 RID: 2337
		[Serializable]
		public class ColorRange
		{
			// Token: 0x0400227F RID: 8831
			public float from;

			// Token: 0x04002280 RID: 8832
			public float to;

			// Token: 0x04002281 RID: 8833
			public Color fromColor;

			// Token: 0x04002282 RID: 8834
			public Color toColor;
		}
	}
}
