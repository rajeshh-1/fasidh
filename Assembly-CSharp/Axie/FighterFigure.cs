using System;
using System.Collections;
using System.Linq;
using Axie.Vfx;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008EC RID: 2284
	[RequireComponent(typeof(FighterFigureMovement))]
	public class FighterFigure : MonoBehaviour
	{
		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06006099 RID: 24729 RVA: 0x000BB3C3 File Offset: 0x000B95C3
		public string fighterId
		{
			get
			{
				RustFighterInfo rustFighterInfo = this.fighterInfo;
				return ((rustFighterInfo != null) ? rustFighterInfo.packedId : null) ?? "";
			}
		}

		// Token: 0x0600609A RID: 24730 RVA: 0x000BB3E0 File Offset: 0x000B95E0
		private void Start()
		{
			this.RegisterCardBattleListener(CardBattleEventID.ActiveSelectFighter, new Action<object>(this.ActiveSelectFighter));
		}

		// Token: 0x0600609B RID: 24731 RVA: 0x000BB3F6 File Offset: 0x000B95F6
		private void OnDestroy()
		{
			this.RemoveCardBattleListener(CardBattleEventID.ActiveSelectFighter, new Action<object>(this.ActiveSelectFighter));
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x000BB40C File Offset: 0x000B960C
		private void ActiveSelectFighter(object isActive)
		{
			if ((bool)isActive)
			{
				this.figure.onMouseEnter = new UnityAction(this.OnPointerEnter);
				this.figure.onMouseExit = new UnityAction(this.OnPointerExit);
				this.figure.onMouseClick = new UnityAction(this.OnPointerClick);
				return;
			}
			this.figure.onMouseEnter = null;
			this.figure.onMouseExit = null;
			this.figure.onMouseClick = null;
		}

		// Token: 0x0600609D RID: 24733 RVA: 0x000BB48B File Offset: 0x000B968B
		public void OnPointerEnter()
		{
			if (string.IsNullOrEmpty(UnitySingleton<UIManager>.instance.GetTopViewName(LayerType.Popup)))
			{
				if (this.targetHighlight)
				{
					this.targetHighlight.SetHover(true);
				}
				this.PostCardBattleEvent(CardBattleEventID.CursorChange, CursorType.hand);
			}
		}

		// Token: 0x0600609E RID: 24734 RVA: 0x000BB4C6 File Offset: 0x000B96C6
		public void OnPointerExit()
		{
			if (this.targetHighlight)
			{
				this.targetHighlight.SetHover(false);
			}
			this.PostCardBattleEvent(CardBattleEventID.CursorChange);
		}

		// Token: 0x0600609F RID: 24735 RVA: 0x000BB4E9 File Offset: 0x000B96E9
		public void OnPointerClick()
		{
			if (!this.isClickable)
			{
				return;
			}
			this.PostCardBattleEvent(CardBattleEventID.OnSelectFighter, this);
		}

		// Token: 0x060060A0 RID: 24736 RVA: 0x000BB4FD File Offset: 0x000B96FD
		public bool IsIdle()
		{
			return this.figure == null || this.figure.IsIdle();
		}

		// Token: 0x060060A1 RID: 24737 RVA: 0x000BB51A File Offset: 0x000B971A
		public bool IsAlive()
		{
			return !this.markDeath;
		}

		// Token: 0x060060A2 RID: 24738 RVA: 0x000BB525 File Offset: 0x000B9725
		public void EnterDead()
		{
			if (this.markDeath)
			{
				return;
			}
			this.markDeath = true;
			Runner.StartCoroutine(this.waitPlayDeath(), null);
		}

		// Token: 0x060060A3 RID: 24739 RVA: 0x000BB544 File Offset: 0x000B9744
		private IEnumerator waitPlayDeath()
		{
			float startTime = Time.realtimeSinceStartup;
			while (ActionProcessor.stack.Count != 0 && Time.realtimeSinceStartup - startTime <= 8f)
			{
				yield return null;
			}
			this.SafeActive(!this.markDeath);
			yield break;
		}

		// Token: 0x060060A4 RID: 24740 RVA: 0x000BB554 File Offset: 0x000B9754
		public void SetInteractable(bool interactable)
		{
			Collider2D component = this.figure.GetComponent<Collider2D>();
			if (component != null)
			{
				component.enabled = interactable;
			}
		}

		// Token: 0x060060A5 RID: 24741 RVA: 0x000BB580 File Offset: 0x000B9780
		public void SetClickable(string shouldCast)
		{
			bool flag;
			if (bool.TryParse(shouldCast, out flag))
			{
				this.isClickable = flag;
			}
		}

		// Token: 0x060060A6 RID: 24742 RVA: 0x000BB5A0 File Offset: 0x000B97A0
		private void SafeAddCanvasToFigher()
		{
			if (this.canvas != null)
			{
				return;
			}
			this.canvas = base.gameObject.AddComponent<Canvas>();
			base.gameObject.AddComponent<GraphicRaycaster>();
			this.canvas.overrideSorting = true;
			this.canvas.sortingLayerName = "Object";
		}

		// Token: 0x060060A7 RID: 24743 RVA: 0x000BB5F5 File Offset: 0x000B97F5
		public void SetSortingOrder(int order)
		{
			this.SafeAddCanvasToFigher();
			this.canvas.sortingOrder = order;
		}

		// Token: 0x060060A8 RID: 24744 RVA: 0x000BB609 File Offset: 0x000B9809
		public void SetFighterState(RustFighterInfo fs)
		{
			this.fighterInfo = fs;
			this.tmpIndex.SafeText(fs.state.FighterIndex);
			if (!this.fighterInfo.alive)
			{
				this.EnterDead();
				return;
			}
			this.markDeath = false;
		}

		// Token: 0x060060A9 RID: 24745 RVA: 0x000BB648 File Offset: 0x000B9848
		public void MoveBackToSlot(bool playAnimation = true, UnityAction onComplete = null)
		{
			this.movement.MoveBackToSlot(playAnimation, onComplete);
		}

		// Token: 0x060060AA RID: 24746 RVA: 0x000BB657 File Offset: 0x000B9857
		public void MoveToTarget(Vector3 target, UnityAction onComplete)
		{
			this.movement.MoveToTarget(target, onComplete);
		}

		// Token: 0x060060AB RID: 24747 RVA: 0x000BB666 File Offset: 0x000B9866
		public void SetSlot(GameObject slot, bool moveAfterSet = false, UnityAction onCompleteMoveAfterSet = null)
		{
			this.movement.SetSlot(slot, moveAfterSet, onCompleteMoveAfterSet);
		}

		// Token: 0x060060AC RID: 24748 RVA: 0x000BB676 File Offset: 0x000B9876
		public void SetFocusMode(FocusMode mode)
		{
			if (this.targetHighlight)
			{
				this.targetHighlight.SetMode(mode);
			}
		}

		// Token: 0x060060AD RID: 24749 RVA: 0x000BB694 File Offset: 0x000B9894
		public void ConstructFighter(GameObject slot, RustFighterInfo initialState)
		{
			this.SetSlot(slot, false, null);
			this.SetFighterState(initialState);
			if (this.hpBar == null)
			{
				Log.Error("null hpbar", null);
			}
			if (this.hpBar.root == null)
			{
				Log.Error("null hpbar.root", null);
			}
			this.hpBar.SetInfo(this.fighterInfo.packedId, this.fighterInfo.@class, (int)this.fighterInfo.hp, (int)this.fighterInfo.maxHp);
			this.hpBar.root.transform.localScale = new Vector3((float)((base.transform.localScale.x > 0f) ? 1 : -1), 1f, 1f);
			if (this.figure == null)
			{
				Log.Error("null figure", null);
			}
			if (this.figure.spine == null)
			{
				Log.Error("null figure.spine", null);
			}
			this.figure.spine.color = new Color(1f, 1f, 1f, 1f);
			this.figure.Initialize();
			this.figure.onMouseEnter = new UnityAction(this.OnPointerEnter);
			this.figure.onMouseExit = new UnityAction(this.OnPointerExit);
			this.figure.onMouseClick = new UnityAction(this.OnPointerClick);
		}

		// Token: 0x060060AE RID: 24750 RVA: 0x000BB810 File Offset: 0x000B9A10
		private void OnValidate()
		{
			if (this.figure == null)
			{
				this.figure = base.gameObject.GetComponentInChildren<FigureController>();
			}
			if (this.movement == null)
			{
				this.movement = base.gameObject.GetComponent<FighterFigureMovement>();
			}
			if (this.hpBar == null)
			{
				this.hpBar = base.gameObject.GetComponentsInChildren<FighterHpBar>().FirstOrDefault<FighterHpBar>();
			}
		}

		// Token: 0x04002195 RID: 8597
		private const string kFighterSortingLayer = "Object";

		// Token: 0x04002196 RID: 8598
		public FigureHighlighter targetHighlight;

		// Token: 0x04002197 RID: 8599
		public FighterEffect fighterEffect;

		// Token: 0x04002198 RID: 8600
		public FighterFigureMovement movement;

		// Token: 0x04002199 RID: 8601
		public FigureController figure;

		// Token: 0x0400219A RID: 8602
		public FighterHpBar hpBar;

		// Token: 0x0400219B RID: 8603
		public TextMeshProUGUI tmpIndex;

		// Token: 0x0400219C RID: 8604
		public RustFighterInfo fighterInfo;

		// Token: 0x0400219D RID: 8605
		private bool markDeath;

		// Token: 0x0400219E RID: 8606
		private Canvas canvas;

		// Token: 0x0400219F RID: 8607
		private bool isClickable = true;
	}
}
