using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Origin.State;
using Steit.Builtins;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000787 RID: 1927
	public class AttackHistoryView : MonoBehaviour, IDynamicScrollerDelegate
	{
		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06005A42 RID: 23106 RVA: 0x000A37E1 File Offset: 0x000A19E1
		private bool isShown
		{
			get
			{
				return this.parentRect.gameObject.activeSelf;
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06005A43 RID: 23107 RVA: 0x000A37F3 File Offset: 0x000A19F3
		public BattleState battleState
		{
			get
			{
				if (!this.controller)
				{
					return null;
				}
				return this.controller.battleState;
			}
		}

		// Token: 0x06005A44 RID: 23108 RVA: 0x000A3810 File Offset: 0x000A1A10
		private void Awake()
		{
			this.historyPnl.SafeActive(false);
			this.template.SafeActive(false);
			this.showPosX = this.historyPnl.rect.width;
		}

		// Token: 0x06005A45 RID: 23109 RVA: 0x000A3850 File Offset: 0x000A1A50
		private void Start()
		{
			this.RegisterCardBattleListener(CardBattleEventID.OnCardEffect, new Action<object>(this.OnCardEffect));
			this.RegisterCardBattleListener(CardBattleEventID.ShowHistory, delegate(object _)
			{
				this.SwitchShowHide();
			});
			this.parentRect.gameObject.SetActive(false);
			this.scroller.Delegate = this;
			this.currentHighestTurn = 0U;
			if (this.controller == null)
			{
				this.controller = UnityEngine.Object.FindObjectOfType<BattleController>();
			}
		}

		// Token: 0x06005A46 RID: 23110 RVA: 0x000A38BB File Offset: 0x000A1ABB
		public void SwitchShowHide()
		{
			if (this.isPlaying)
			{
				return;
			}
			if (this.isShown)
			{
				this.OnHide();
				return;
			}
			this.OnShow();
		}

		// Token: 0x06005A47 RID: 23111 RVA: 0x000A38DC File Offset: 0x000A1ADC
		private void OnShow()
		{
			this.isPlaying = true;
			this.parentRect.gameObject.SetActive(true);
			this.bigClose.enabled = true;
			this.historyPnl.gameObject.SafeActive(true);
			this.historyPnl.DOAnchorPosX(this.showPosX, 0.2f, false).OnComplete(delegate
			{
				this.OnAnimationDone();
				List<AttackEntryView> list = (from x in this.scroller.GetActiveCells()
				select x as AttackEntryView).ToList<AttackEntryView>();
				list.Reverse();
				for (int i = 0; i < list.Count; i++)
				{
					list[i].FlyIn((float)(list.Count - 1) * 0.05f - (float)i * 0.05f, false);
				}
			});
			OpenHistoryViewSignal openHistoryViewSignal = new OpenHistoryViewSignal();
			BattleState battleState = this.battleState;
			bool? flag;
			if (battleState == null)
			{
				flag = null;
			}
			else
			{
				Option<uint> pveNodeId = battleState.PveNodeId;
				flag = ((pveNodeId != null) ? new bool?(pveNodeId.IsSome) : null);
			}
			bool? flag2 = flag;
			openHistoryViewSignal.isPVE = flag2.GetValueOrDefault();
			SignalHub.Emit<OpenHistoryViewSignal>(openHistoryViewSignal);
		}

		// Token: 0x06005A48 RID: 23112 RVA: 0x000A3992 File Offset: 0x000A1B92
		private void OnHide()
		{
			this.historyPnl.DOAnchorPosX(this.hidePosX, 0.2f, false).OnComplete(delegate
			{
				this.isPlaying = true;
				this.bigClose.enabled = false;
				this.parentRect.gameObject.SetActive(false);
				this.OnAnimationDone();
				List<AttackEntryView> list = (from x in this.scroller.GetActiveCells()
				select x as AttackEntryView).ToList<AttackEntryView>();
				list.Reverse();
				for (int i = 0; i < list.Count; i++)
				{
					if (i == list.Count - 1)
					{
						list[i].FlyOut((float)i * 0.02f);
					}
					else
					{
						list[i].FlyOut((float)i * 0.02f);
					}
				}
				this.historyPnl.gameObject.SafeActive(false);
			});
		}

		// Token: 0x06005A49 RID: 23113 RVA: 0x000A39BD File Offset: 0x000A1BBD
		private void OnCardEffect(object data)
		{
			if (!this.isPlaying)
			{
				this.AddNewCard(data as CardActionParam);
				return;
			}
			this.pendings.Enqueue(data as CardActionParam);
		}

		// Token: 0x06005A4A RID: 23114 RVA: 0x000A39E8 File Offset: 0x000A1BE8
		private void OnAnimationDone()
		{
			this.isPlaying = false;
			float num = 0f;
			while (this.pendings.Count > 0)
			{
				num += 0.1f;
				CardActionParam item = this.pendings.Dequeue();
				this.RunAfterSeconds(num, delegate
				{
					this.AddNewCard(item);
				});
			}
		}

		// Token: 0x06005A4B RID: 23115 RVA: 0x000A3A4C File Offset: 0x000A1C4C
		private void AddNewCard(CardActionParam data)
		{
			if (data.turnNumber > this.currentHighestTurn)
			{
				data.isNewTurn = true;
				this.currentHighestTurn = data.turnNumber;
			}
			else
			{
				data.isNewTurn = false;
			}
			if (this.ShouldDiscardCard(data))
			{
				return;
			}
			this.listData.Insert(0, data);
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06005A4C RID: 23116 RVA: 0x000A3AA8 File Offset: 0x000A1CA8
		private bool ShouldDiscardCard(CardActionParam param)
		{
			if (BattleData.instance.liveMode != LiveMode.Live || this.listData.Count == 0 || param.yourTeam)
			{
				return false;
			}
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(param.cardUniqueId);
			if (battleCardInfo == null)
			{
				return false;
			}
			bool flag = battleCardInfo.master.abilityType == AbilityType.Secret;
			CardState cardState = battleCardInfo.cardState;
			if (cardState != null && cardState.Shield > 0U)
			{
				flag = true;
			}
			CardActionParam cardActionParam = this.listData.First<CardActionParam>();
			return flag && cardActionParam.cardUniqueId == param.cardUniqueId;
		}

		// Token: 0x06005A4D RID: 23117 RVA: 0x000A3B3B File Offset: 0x000A1D3B
		private void OnPointerEnter(AttackEntryView view)
		{
			this.ShowDetail(view);
		}

		// Token: 0x06005A4E RID: 23118 RVA: 0x000A3B44 File Offset: 0x000A1D44
		private void OnPointerExit(AttackEntryView view)
		{
			this.HideDetail();
		}

		// Token: 0x06005A4F RID: 23119 RVA: 0x000A3B4C File Offset: 0x000A1D4C
		private void ShowDetail(AttackEntryView view)
		{
			this.currentEntry = view;
			this.isShowDetail = true;
			BattleCardInfo battleCardInfo = view.battleCardInfo;
			if (battleCardInfo == null)
			{
				return;
			}
			if (BattleData.instance.liveMode == LiveMode.Live)
			{
				CardState cardState = battleCardInfo.cardState;
				if (cardState != null && (ulong)cardState.PlayerIndex != (ulong)((long)this.controller.mainViewTeam) && (cardState.Info.AbilityType.IsSecret || cardState.Shield > 0U))
				{
					battleCardInfo = null;
				}
			}
			if (this.detailCard == null)
			{
				this.detailCard = CardFactory.NewNormalCard(battleCardInfo, view.transform);
				this.detailCard.rectTransform.pivot = new Vector2(0f, 1.04f);
				this.detailCard.rectTransform.anchorMin = new Vector2(1f, 1f);
				this.detailCard.rectTransform.anchorMax = new Vector2(1f, 1f);
			}
			else
			{
				this.detailCard.transform.SetParent(this.historyPnl.transform, true);
				this.detailCard.Reset();
				this.detailCard.SetBattleCardInfo(battleCardInfo);
				this.detailCard.DOFade(1f, 0.2f);
			}
			this.moveTime = 0.6f;
		}

		// Token: 0x06005A50 RID: 23120 RVA: 0x000A3C8D File Offset: 0x000A1E8D
		private void HideDetail()
		{
			this.isShowDetail = false;
			this.RunAfterSeconds(0.15f, delegate
			{
				if (!this.isShowDetail && this.detailCard != null)
				{
					this.detailCard.DOFade(0f, 0.2f);
				}
			});
		}

		// Token: 0x06005A51 RID: 23121 RVA: 0x000A3CB0 File Offset: 0x000A1EB0
		private void Update()
		{
			if (this.detailCard != null && this.detailCard.gameObject.activeSelf)
			{
				this.moveTime -= Time.deltaTime;
				float num = this.currentEntry.rectTransform.anchoredPosition.y;
				num += this.parentRect.anchoredPosition.y;
				Vector2 anchoredPosition = this.detailCard.rectTransform.anchoredPosition;
				this.detailCard.rectTransform.anchoredPosition = Vector3.Lerp(new Vector2(16f, num), anchoredPosition, this.moveTime);
			}
		}

		// Token: 0x06005A52 RID: 23122 RVA: 0x000A3D65 File Offset: 0x000A1F65
		int IDynamicScrollerDelegate.GetCellCount(DynamicScroller _)
		{
			return this.listData.Count;
		}

		// Token: 0x06005A53 RID: 23123 RVA: 0x000A3D72 File Offset: 0x000A1F72
		float IDynamicScrollerDelegate.GetCellSize(DynamicScroller _, int dataIndex)
		{
			if (this.listData.Count > dataIndex && this.listData[dataIndex].isNewTurn)
			{
				return this.cellHeightWithTurn;
			}
			return this.cellHeightWithoutTurn;
		}

		// Token: 0x06005A54 RID: 23124 RVA: 0x000A3DA4 File Offset: 0x000A1FA4
		MonoBehaviour IDynamicScrollerDelegate.GetCellView(DynamicScroller _, int dataIndex)
		{
			AttackEntryView cellView = this.scroller.GetCellView<AttackEntryView>(this.template, dataIndex);
			cellView.gameObject.SetActive(true);
			CardActionParam cardActionParam = this.listData[dataIndex];
			if (cardActionParam != null)
			{
				cellView.transform.localScale = Vector3.one;
				cellView.onClick = delegate()
				{
					UnitySingleton<UIManager>.instance.Show("Battle/InGameHistory", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
				};
				cellView.onPointerEnter = new Action<AttackEntryView>(this.OnPointerEnter);
				cellView.onPointerExit = new Action<AttackEntryView>(this.OnPointerExit);
				cellView.Setup(cardActionParam);
				cellView.FlyIn(0f, dataIndex != 0);
			}
			else
			{
				Log.Error(string.Format("Not found data at: {0}", dataIndex), null);
			}
			return cellView;
		}

		// Token: 0x06005A55 RID: 23125 RVA: 0x000072EE File Offset: 0x000054EE
		void IDynamicScrollerDelegate.UpdateScroller(DynamicScroller _)
		{
		}

		// Token: 0x06005A56 RID: 23126 RVA: 0x000A3E68 File Offset: 0x000A2068
		Vector2 IDynamicScrollerDelegate.GetViewportSize(DynamicScroller _)
		{
			float num = (float)this.listData.Count * this.cellHeightWithTurn + this.paddingTop + this.paddingBottom;
			num = Mathf.Min(620f, num);
			return new Vector2(210f, num);
		}

		// Token: 0x04001AE1 RID: 6881
		public DynamicScroller scroller;

		// Token: 0x04001AE2 RID: 6882
		public AttackEntryView template;

		// Token: 0x04001AE3 RID: 6883
		[SerializeField]
		private RectTransform historyPnl;

		// Token: 0x04001AE4 RID: 6884
		public RectTransform parentRect;

		// Token: 0x04001AE5 RID: 6885
		public Image bigClose;

		// Token: 0x04001AE6 RID: 6886
		public List<CardActionParam> listData = new List<CardActionParam>();

		// Token: 0x04001AE7 RID: 6887
		private readonly Queue<CardActionParam> pendings = new Queue<CardActionParam>();

		// Token: 0x04001AE8 RID: 6888
		private float cellHeightWithoutTurn = 55f;

		// Token: 0x04001AE9 RID: 6889
		private readonly float cellHeightWithTurn = 100f;

		// Token: 0x04001AEA RID: 6890
		private uint currentHighestTurn;

		// Token: 0x04001AEB RID: 6891
		private bool isPlaying;

		// Token: 0x04001AEC RID: 6892
		private readonly float paddingBottom;

		// Token: 0x04001AED RID: 6893
		private readonly float paddingTop;

		// Token: 0x04001AEE RID: 6894
		public BattleController controller;

		// Token: 0x04001AEF RID: 6895
		private readonly float hidePosX;

		// Token: 0x04001AF0 RID: 6896
		private float showPosX;

		// Token: 0x04001AF1 RID: 6897
		private bool isShowDetail;

		// Token: 0x04001AF2 RID: 6898
		private CommonCard detailCard;

		// Token: 0x04001AF3 RID: 6899
		private AttackEntryView currentEntry;

		// Token: 0x04001AF4 RID: 6900
		private float moveTime = 0.6f;
	}
}
