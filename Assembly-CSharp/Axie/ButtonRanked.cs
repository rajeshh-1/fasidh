using System;
using System.Collections.Generic;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D57 RID: 3415
	public class ButtonRanked : MonoBehaviour
	{
		// Token: 0x06007603 RID: 30211 RVA: 0x001060D8 File Offset: 0x001042D8
		private void OnEnable()
		{
			this.RefreshUI();
			this.FirstTime_OnEnable();
		}

		// Token: 0x06007604 RID: 30212 RVA: 0x001060E8 File Offset: 0x001042E8
		[Button]
		public void RefreshUI()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			AssetDB instance2 = Locator<AssetDB>.Instance;
			VstarRankInfos vstarRankInfos = instance.Get<VstarRankInfos>(null);
			UserRank yourRank = instance.Get<UserRankData>(null).yourRank;
			VstarRankInfo vstarRankInfo = vstarRankInfos.Get(yourRank.rank, yourRank.tier);
			this.tmpRankName.SafeText(yourRank.LRankTier());
			this.imgRank.sprite = instance2.Get<Sprite>(vstarRankInfo.image);
			this.ShowStars(yourRank.vstar - vstarRankInfo.vstar, vstarRankInfo.requiredToNext);
			this.tmpStar.SafeText(yourRank.vstar);
			this.panelChallenger.SafeActive(vstarRankInfo.requiredToNext == 0);
		}

		// Token: 0x06007605 RID: 30213 RVA: 0x00106194 File Offset: 0x00104394
		private void ShowStars(int currentStars, int totalStarsNextRank)
		{
			Env.Battle battle = HttpConstants.Current.battle;
			currentStars /= battle.starPerPoint;
			totalStarsNextRank /= battle.starPerPoint;
			foreach (ButtonRanked.PresetHolder presetHolder in this.presetHolders)
			{
				if (presetHolder.IsValid(totalStarsNextRank))
				{
					presetHolder.Show(currentStars, totalStarsNextRank);
					break;
				}
			}
		}

		// Token: 0x06007606 RID: 30214 RVA: 0x00106214 File Offset: 0x00104414
		private void FirstTime_OnEnable()
		{
			this.sheep.SafeActive(false);
			this.bubble.SafeActive(false);
			if (GameServerAPI.UserItems.Find("exp") == null)
			{
				this.FirstTime_Animate();
			}
		}

		// Token: 0x06007607 RID: 30215 RVA: 0x00106248 File Offset: 0x00104448
		[Button]
		private void FirstTime_Animate()
		{
			if (!this.sheep || !this.bubble)
			{
				return;
			}
			this.sheep.SafeActive(false);
			this.bubble.SafeActive(false);
			this.sheep.DOKill(false);
			this.bubble.DOKill(false);
			this.sheep.anchoredPosition = new Vector2(-300f, -55f);
			this.sheep.SafeActive(true);
			this.sheep.DOAnchorPos(new Vector2(-203f, -83f), 0.5f, false).SetEase(Ease.OutSine).OnComplete(delegate
			{
				this.bubble.anchoredPosition = new Vector2(this.bubble.anchoredPosition.x, -265f);
				this.bubble.SafeActive(true);
				this.bubble.DOAnchorPosY(-255f, 1f, false).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
			}).SetDelay(0.5f);
		}

		// Token: 0x040031A3 RID: 12707
		public TextMeshProUGUI tmpRankName;

		// Token: 0x040031A4 RID: 12708
		public Image imgRank;

		// Token: 0x040031A5 RID: 12709
		public GameObject panelChallenger;

		// Token: 0x040031A6 RID: 12710
		public TextMeshProUGUI tmpStar;

		// Token: 0x040031A7 RID: 12711
		public List<ButtonRanked.PresetHolder> presetHolders;

		// Token: 0x040031A8 RID: 12712
		[Header("First Time Tutorial")]
		public RectTransform sheep;

		// Token: 0x040031A9 RID: 12713
		public RectTransform bubble;

		// Token: 0x02000D58 RID: 3416
		[Serializable]
		public class PresetHolder
		{
			// Token: 0x0600760A RID: 30218 RVA: 0x00106370 File Offset: 0x00104570
			public void Hide()
			{
				List<GameObject> list = this.holders;
				if (list != null && list.Count > 0)
				{
					Transform parent = this.holders[0].transform.parent;
					if (parent != null)
					{
						parent.SafeActive(false);
					}
				}
			}

			// Token: 0x0600760B RID: 30219 RVA: 0x001063BC File Offset: 0x001045BC
			public void Show(int currentStars, int totalStars)
			{
				this.holders[0].transform.parent.SafeActive(true);
				int num = (this.holders.Count - 1) / (totalStars - 1);
				int num2 = 0;
				int num3 = 0;
				int num4 = currentStars - 1;
				for (int i = 0; i < this.holders.Count; i++)
				{
					this.holders[i].SafeActive(i == num2);
					if (i == num2)
					{
						Transform child = this.holders[i].transform.GetChild(0);
						bool flag = num3 <= num4;
						bool activeSelf = child.gameObject.activeSelf;
						if (flag)
						{
							child.SafeActive(true);
							if (!activeSelf)
							{
								child.DOKill(false);
								child.localScale = Vector3.zero;
								child.DOScale(1f, 0.25f).SetTarget(child);
							}
						}
						else
						{
							child.SafeActive(false);
						}
						num3++;
						num2 += num;
					}
				}
			}

			// Token: 0x0600760C RID: 30220 RVA: 0x001064B8 File Offset: 0x001046B8
			public bool IsValid(int totalStars)
			{
				return totalStars > 1 && this.holders.Count >= totalStars && (this.holders.Count - 1) % (totalStars - 1) == 0;
			}

			// Token: 0x040031AA RID: 12714
			[SerializeField]
			private List<GameObject> holders;
		}
	}
}
