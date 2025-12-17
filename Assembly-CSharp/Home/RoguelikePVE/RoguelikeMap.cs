using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x020000FB RID: 251
	public class RoguelikeMap : BaseUIView
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x000147C0 File Offset: 0x000129C0
		public static void ShowPopup(int level, int unlockedNodeId = -1)
		{
			UnitySingleton<UIManager>.instance.ShowPanel("Roguelike/RoguelikeMap", new RoguelikeMap.ViewData
			{
				level = level,
				nodeId = unlockedNodeId
			}, null, null);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000147E8 File Offset: 0x000129E8
		private void Awake()
		{
			this.View.btnAbandon.SetClickListener(new UnityAction(this.OnClick_Abandon));
			this.View.btnBuff.SetClickListener(new UnityAction(this.OnClick_Buff));
			this.View.btnStatistics.SetClickListener(new UnityAction(this.OnClick_Statistics));
			this.View.btnHistory.SetClickListener(new UnityAction(this.OnClick_History));
			this.View.btnReward.SetClickListener(new UnityAction(this.OnClick_RewardInfo));
			this.View.btnLeaderboard.SetClickListener(new UnityAction(this.OnClick_Leaderboard));
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x000148A0 File Offset: 0x00012AA0
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			RoguelikeMap.ViewData viewData = initData as RoguelikeMap.ViewData;
			if (viewData != null)
			{
				this._level = viewData.level;
				this._unlockedNodeId = viewData.nodeId;
			}
			string text = I2L.SafeGet("level_param", null, null);
			this.View.txtLevel.text = text.Replace("{x}", this._level.ToString() ?? "");
			this.FillTeam();
			bool flag = this.FillNodes(this._level);
			Vector2 anchoredPosition = this.View.rtCurrent.anchoredPosition;
			this.View.rtCurrent.DOKill(true);
			DOTween.Sequence().Append(this.View.rtCurrent.DOAnchorPos(anchoredPosition + new Vector2(0f, 10f), 0.5f, false)).Append(this.View.rtCurrent.DOAnchorPos(anchoredPosition, 0.5f, false)).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Restart);
			Axie.Runner.StartCoroutine(this.RelayoutNodes(this._nodeViews, !flag), null);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000149C0 File Offset: 0x00012BC0
		private void FillTeam()
		{
			List<RoguelikeAxieView> list = new List<RoguelikeAxieView>
			{
				this.View.axieView0,
				this.View.axieView1,
				this.View.axieView2
			};
			RoguelikeLobby.ShowTeamMember(RoguelikeData.RoguelikeTeamId, list);
			foreach (RoguelikeAxieView roguelikeAxieView in list)
			{
				AxieMember axieMember = roguelikeAxieView.AxieMember;
				axieMember.View.hoverZoom.Initialize(true);
				axieMember.View.cursor.cursor = CursorType.hand;
				axieMember.View.button.SetClickListener(delegate
				{
					RoguelikeBuffInfo.ShowPopup(axieMember.PackedId, axieMember.BuffIds);
				});
			}
			foreach (RoguelikeAxieView roguelikeAxieView2 in list)
			{
				AxieMember axieMember2 = roguelikeAxieView2.AxieMember;
				AxieData axieData = axieMember2.AxieData;
				AxieBuffsUI axieBuffs = roguelikeAxieView2.AxieBuffs;
				Component locked = roguelikeAxieView2.Locked;
				Image banned = roguelikeAxieView2.Banned;
				bool isLocked = axieMember2.AxieData.IsLocked;
				bool active = axieMember2.AxieData.IsBanned();
				locked.SafeActive(isLocked);
				banned.SafeActive(active);
				axieBuffs.View.button.SetClickListener(delegate
				{
					RoguelikeBuffInfo.ShowPopup(axieBuffs.PackedId, axieBuffs.BuffIds);
				});
				roguelikeAxieView2.ButtonLocked.SetClickListener(delegate
				{
					RoguelikeLobby.ShowLockedMessage(axieData);
				});
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00014B8C File Offset: 0x00012D8C
		private bool FillNodes(int level)
		{
			ChimeraMapData mapData = Locator<RoguelikeData>.Instance.GetMapData(level);
			List<ChimeraNodeInfo> nodes = mapData.Nodes;
			List<RectTransform> list = this.View.map.CreateAchors(nodes);
			GameObject gameObject = this.View.nodeTemplate.gameObject;
			int firstNodeId = mapData.FirstNodeId;
			bool result = true;
			gameObject.SafeActive(false);
			this._nodeViews.DestroyChildren<RoguelikeNodeView>();
			int num = 0;
			while (num < nodes.Count && num < list.Count)
			{
				RectTransform rectTransform = list[num];
				ChimeraNodeInfo node = nodes[num];
				int nodeId = node.nodeId;
				ChimeraNodeInfo.NoteTag tags = node.tags;
				int consumeStamina = node.consumeStamina;
				RoguelikeNodeView roguelikeNodeView = gameObject.CreateInstance(rectTransform.transform.parent, false, true);
				RectTransform rectTransform2 = (RectTransform)roguelikeNodeView.transform;
				result = (num == list.Count - 1);
				if (this._unlockedNodeId < firstNodeId && num == 0)
				{
					this._playbleNodeId = nodeId;
				}
				if (this._unlockedNodeId == nodeId && num < nodes.Count - 1)
				{
					this._playbleNodeId = nodes[num + 1].nodeId;
				}
				bool flag = this._unlockedNodeId >= nodeId;
				bool flag2 = this._playbleNodeId == nodeId;
				rectTransform2.name = "Node " + nodeId.ToString();
				rectTransform2.position = rectTransform.position;
				roguelikeNodeView.Node = node;
				roguelikeNodeView.View.txtName.SafeText(nodeId);
				roguelikeNodeView.View.txtStamina.SafeText(consumeStamina);
				roguelikeNodeView.View.rtStamina.SafeActive(consumeStamina > 0);
				roguelikeNodeView.View.button.SetClickListener(delegate
				{
					this.OnClick_Node(node);
				});
				roguelikeNodeView.View.button.SafeInteractable(flag2);
				if (nodeId == this._playbleNodeId)
				{
					this.View.rtCurrent.SetParent(roguelikeNodeView.View.rtAnchorTop, false);
					this.View.rtCurrent.localPosition = Vector3.zero;
				}
				roguelikeNodeView.View.grayscale.SetGrayscaleForce((float)(flag ? 1 : 0));
				roguelikeNodeView.View.imgLocked.SafeActive(!flag2 && !flag);
				if (flag && !flag2)
				{
					roguelikeNodeView.View.imgIcon.SafeColor(new Color(0.67f, 0.67f, 0.67f));
				}
				else if (!flag && !flag2)
				{
					roguelikeNodeView.View.imgIcon.SafeColor(new Color(0.39f, 0.39f, 0.39f));
				}
				Sprite sprite = this._sprNormal;
				if (tags == ChimeraNodeInfo.NoteTag.final_boss)
				{
					sprite = this._sprBoss;
				}
				if (tags == ChimeraNodeInfo.NoteTag.elite)
				{
					sprite = this._sprElite;
				}
				roguelikeNodeView.View.imgIcon.SafeSprite(sprite);
				this._nodeViews.Add(roguelikeNodeView);
				num++;
			}
			return result;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00014EA5 File Offset: 0x000130A5
		private IEnumerator RelayoutNodes(List<RoguelikeNodeView> nodeViews, bool trimMap)
		{
			RectTransform content = this.View.scrollRect.content;
			ContentSizeFitter sizeFilter = content.GetComponent<ContentSizeFitter>();
			bool rebuiltLayout = false;
			sizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			yield return null;
			this.RebuildLayout_ForChildren(this.View.scrollRect.transform.ToRectTransform(), delegate
			{
				rebuiltLayout = true;
			});
			yield return new WaitUntil(() => rebuiltLayout);
			RoguelikeNodeView focusNodeView = nodeViews.FirstOrDefault((RoguelikeNodeView e) => e.Node.nodeId == this._playbleNodeId);
			if (focusNodeView == null)
			{
				focusNodeView = nodeViews.FirstOrDefault((RoguelikeNodeView e) => e.Node.nodeId == this._unlockedNodeId);
			}
			if (nodeViews.Count > 0 && trimMap)
			{
				List<ValueTuple<float, RoguelikeNodeView>> list = (from view in nodeViews
				select new ValueTuple<float, RoguelikeNodeView>(view.transform.position.x, view)).ToList<ValueTuple<float, RoguelikeNodeView>>();
				Rect rect = content.rect;
				sizeFilter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
				list.SortAscBy(([TupleElementNames(new string[]
				{
					"x",
					"view"
				})] ValueTuple<float, RoguelikeNodeView> e) => e.Item1);
				RoguelikeNodeView item = list.Last<ValueTuple<float, RoguelikeNodeView>>().Item2;
				Rect rect2 = item.transform.ToRectTransform().rect;
				Vector3 vector = item.transform.TransformPoint(Vector3.zero);
				vector = content.InverseTransformPoint(vector);
				float width = Mathf.Min(vector.x + rect2.width * 2f, rect.width);
				content.SetWidth(width);
			}
			yield return null;
			foreach (RoguelikeNodeView roguelikeNodeView in nodeViews)
			{
				roguelikeNodeView.transform.SetParent(this.View.rtfNodes, true);
				roguelikeNodeView.View.imgIcon.SetNativeSize();
			}
			if (focusNodeView != null)
			{
				yield return null;
				base.StartCoroutine(this.View.scrollRect.FocusOnItemCoroutine(focusNodeView.transform.ToRectTransform(), 2f));
			}
			yield break;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00014EC4 File Offset: 0x000130C4
		private void OnClick_Node(ChimeraNodeInfo node)
		{
			int roguelikeTeamId = RoguelikeData.RoguelikeTeamId;
			bool flag = MatchMaker.IsAnyAxieLocked(roguelikeTeamId);
			bool flag2 = MatchMaker.IsAnyAxieBanned(roguelikeTeamId);
			if (!flag && !flag2)
			{
				this.StartBattle(node);
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00014EF0 File Offset: 0x000130F0
		private void StartBattle(ChimeraNodeInfo node)
		{
			RoguelikeMap.<StartBattle>d__16 <StartBattle>d__;
			<StartBattle>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<StartBattle>d__.node = node;
			<StartBattle>d__.<>1__state = -1;
			<StartBattle>d__.<>t__builder.Start<RoguelikeMap.<StartBattle>d__16>(ref <StartBattle>d__);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00014F27 File Offset: 0x00013127
		private void OnClick_Abandon()
		{
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.SafeGet("abandon_confirm_text", null, null), false, delegate(bool isOk)
			{
				if (isOk)
				{
					this.<OnClick_Abandon>g__OnConfirmAbandon|17_1();
				}
			}, true);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00014028 File Offset: 0x00012228
		private void OnClick_Buff()
		{
			GauntletBuffPopup.ShowPopup("pve");
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00014F54 File Offset: 0x00013154
		private void OnClick_Statistics()
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeStatistics", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x000140AD File Offset: 0x000122AD
		private void OnClick_History()
		{
			MatchHistoryView.ShowPopupPvE();
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000140B4 File Offset: 0x000122B4
		private void OnClick_RewardInfo()
		{
			RoguelikeRewardDetail.ShowPopup();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnClick_Leaderboard()
		{
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00014F81 File Offset: 0x00013181
		public RoguelikeMap.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeMap.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00014FD0 File Offset: 0x000131D0
		[CompilerGenerated]
		private void <OnClick_Abandon>g__OnConfirmAbandon|17_1()
		{
			RoguelikeMap.<<OnClick_Abandon>g__OnConfirmAbandon|17_1>d <<OnClick_Abandon>g__OnConfirmAbandon|17_1>d;
			<<OnClick_Abandon>g__OnConfirmAbandon|17_1>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<OnClick_Abandon>g__OnConfirmAbandon|17_1>d.<>4__this = this;
			<<OnClick_Abandon>g__OnConfirmAbandon|17_1>d.<>1__state = -1;
			<<OnClick_Abandon>g__OnConfirmAbandon|17_1>d.<>t__builder.Start<RoguelikeMap.<<OnClick_Abandon>g__OnConfirmAbandon|17_1>d>(ref <<OnClick_Abandon>g__OnConfirmAbandon|17_1>d);
		}

		// Token: 0x04000437 RID: 1079
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04000438 RID: 1080
		[SerializeField]
		private Sprite _sprBoss;

		// Token: 0x04000439 RID: 1081
		[SerializeField]
		private Sprite _sprElite;

		// Token: 0x0400043A RID: 1082
		[SerializeField]
		private Sprite _sprNormal;

		// Token: 0x0400043B RID: 1083
		private int _level = 1;

		// Token: 0x0400043C RID: 1084
		private int _unlockedNodeId = -1;

		// Token: 0x0400043D RID: 1085
		private int _playbleNodeId;

		// Token: 0x0400043E RID: 1086
		private List<RoguelikeNodeView> _nodeViews = new List<RoguelikeNodeView>();

		// Token: 0x0400043F RID: 1087
		private RoguelikeMap.LinkerView _view;

		// Token: 0x020000FC RID: 252
		public class ViewData
		{
			// Token: 0x04000440 RID: 1088
			public int level;

			// Token: 0x04000441 RID: 1089
			public int nodeId;
		}

		// Token: 0x020000FD RID: 253
		[Serializable]
		public class LinkerView
		{
			// Token: 0x0600076C RID: 1900 RVA: 0x00015007 File Offset: 0x00013207
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700034D RID: 845
			// (get) Token: 0x0600076D RID: 1901 RVA: 0x00015016 File Offset: 0x00013216
			public TextMeshProUGUI txtChapterName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x1700034E RID: 846
			// (get) Token: 0x0600076E RID: 1902 RVA: 0x00015024 File Offset: 0x00013224
			public RectTransform rtfNodes
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x1700034F RID: 847
			// (get) Token: 0x0600076F RID: 1903 RVA: 0x00015032 File Offset: 0x00013232
			public RectTransform nodeTemplate
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(2);
				}
			}

			// Token: 0x17000350 RID: 848
			// (get) Token: 0x06000770 RID: 1904 RVA: 0x00015040 File Offset: 0x00013240
			public RectTransform rtCurrent
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(3);
				}
			}

			// Token: 0x17000351 RID: 849
			// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001504E File Offset: 0x0001324E
			public RoguelikeAxieView axieView0
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(4);
				}
			}

			// Token: 0x17000352 RID: 850
			// (get) Token: 0x06000772 RID: 1906 RVA: 0x0001505C File Offset: 0x0001325C
			public RoguelikeAxieView axieView1
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(5);
				}
			}

			// Token: 0x17000353 RID: 851
			// (get) Token: 0x06000773 RID: 1907 RVA: 0x0001506A File Offset: 0x0001326A
			public RoguelikeAxieView axieView2
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(6);
				}
			}

			// Token: 0x17000354 RID: 852
			// (get) Token: 0x06000774 RID: 1908 RVA: 0x00015078 File Offset: 0x00013278
			public Button btnAbandon
			{
				get
				{
					return this._linker.UnsafeGet<Button>(7);
				}
			}

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x06000775 RID: 1909 RVA: 0x00015086 File Offset: 0x00013286
			public Button btnBuff
			{
				get
				{
					return this._linker.UnsafeGet<Button>(8);
				}
			}

			// Token: 0x17000356 RID: 854
			// (get) Token: 0x06000776 RID: 1910 RVA: 0x00015094 File Offset: 0x00013294
			public ScrollingMap map
			{
				get
				{
					return this._linker.UnsafeGet<ScrollingMap>(9);
				}
			}

			// Token: 0x17000357 RID: 855
			// (get) Token: 0x06000777 RID: 1911 RVA: 0x000150A3 File Offset: 0x000132A3
			public ScrollRect scrollRect
			{
				get
				{
					return this._linker.UnsafeGet<ScrollRect>(10);
				}
			}

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x06000778 RID: 1912 RVA: 0x000150B2 File Offset: 0x000132B2
			public Button btnStatistics
			{
				get
				{
					return this._linker.UnsafeGet<Button>(11);
				}
			}

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x06000779 RID: 1913 RVA: 0x000150C1 File Offset: 0x000132C1
			public Button btnHistory
			{
				get
				{
					return this._linker.UnsafeGet<Button>(12);
				}
			}

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x0600077A RID: 1914 RVA: 0x000150D0 File Offset: 0x000132D0
			public TextMeshProUGUI txtLevel
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(13);
				}
			}

			// Token: 0x1700035B RID: 859
			// (get) Token: 0x0600077B RID: 1915 RVA: 0x000150DF File Offset: 0x000132DF
			public Button btnReward
			{
				get
				{
					return this._linker.UnsafeGet<Button>(14);
				}
			}

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x0600077C RID: 1916 RVA: 0x000150EE File Offset: 0x000132EE
			public Button btnLeaderboard
			{
				get
				{
					return this._linker.UnsafeGet<Button>(15);
				}
			}

			// Token: 0x04000442 RID: 1090
			private ComponentLinker _linker;
		}
	}
}
