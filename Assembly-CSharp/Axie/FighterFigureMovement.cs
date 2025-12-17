using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020008EE RID: 2286
	public class FighterFigureMovement : MonoBehaviour
	{
		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060060B6 RID: 24758 RVA: 0x000BB926 File Offset: 0x000B9B26
		// (set) Token: 0x060060B7 RID: 24759 RVA: 0x000BB92E File Offset: 0x000B9B2E
		public FigureController figure { get; protected set; }

		// Token: 0x060060B8 RID: 24760 RVA: 0x000BB937 File Offset: 0x000B9B37
		private void Awake()
		{
			this.figure = base.gameObject.GetComponentInChildren<FigureController>();
		}

		// Token: 0x060060B9 RID: 24761 RVA: 0x000BB94A File Offset: 0x000B9B4A
		private void Update()
		{
			if (!this.isMoving)
			{
				return;
			}
			this.moveTimeOut -= Time.deltaTime;
			if (this.moveTimeOut < 0f)
			{
				this.OnMoveComplete();
			}
		}

		// Token: 0x060060BA RID: 24762 RVA: 0x000BB97C File Offset: 0x000B9B7C
		private void PlayMovement(bool isBack)
		{
			this.isMoving = true;
			float num = 0f;
			MoveAnimationInfo moveAnimationInfo = this.figure.GetMoveAnimationInfo(isBack);
			if (moveAnimationInfo != null)
			{
				num = moveAnimationInfo.duration;
			}
			this.moveTimeOut = num + 0.05f;
			this.figure.PlayMoveAnimation(isBack, null);
		}

		// Token: 0x060060BB RID: 24763 RVA: 0x000BB9C7 File Offset: 0x000B9BC7
		private void OnMoveComplete()
		{
			if (!this.isMoving)
			{
				return;
			}
			this.isMoving = false;
			UnityAction unityAction = this.onComplete;
			if (unityAction != null)
			{
				unityAction();
			}
			this.onComplete = null;
		}

		// Token: 0x060060BC RID: 24764 RVA: 0x000BB9F4 File Offset: 0x000B9BF4
		public void MoveBackToSlot(bool playAnimation = true, UnityAction callback = null)
		{
			if (this.moveTweener != null)
			{
				this.moveTweener.Kill(false);
				this.moveTweener = null;
			}
			if (Vector2.Distance(this.slot.transform.position, base.transform.position) > this.figureSpeed * 0.001f)
			{
				if (playAnimation)
				{
					this.PlayMovement(true);
				}
				MoveAnimationInfo moveAnimationInfo = this.figure.GetMoveAnimationInfo(true);
				float duration = HttpConstants.Current.battleSpeed.fighterMove * (moveAnimationInfo.duration - moveAnimationInfo.middleTime);
				this.moveTweener = base.transform.DOMove(this.slot.transform.position, duration, false).OnComplete(delegate
				{
					UnityAction callback3 = callback;
					if (callback3 != null)
					{
						callback3();
					}
					this.OnMoveComplete();
				}).SetDelay(moveAnimationInfo.middleTime);
				return;
			}
			base.transform.position = this.slot.transform.position;
			UnityAction callback2 = callback;
			if (callback2 == null)
			{
				return;
			}
			callback2();
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x000BBB08 File Offset: 0x000B9D08
		public void MoveToTarget(Vector3 target, UnityAction callback)
		{
			if (this.moveTweener != null)
			{
				this.moveTweener.Kill(false);
				this.moveTweener = null;
			}
			if (Vector2.Distance(target, base.transform.position) > this.figureSpeed * 0.001f)
			{
				this.PlayMovement(false);
				MoveAnimationInfo moveAnimationInfo = this.figure.GetMoveAnimationInfo(false);
				float duration = HttpConstants.Current.battleSpeed.fighterMove * (moveAnimationInfo.duration - moveAnimationInfo.middleTime);
				this.moveTweener = base.transform.DOMove(target, duration, false).OnComplete(delegate
				{
					UnityAction callback3 = callback;
					if (callback3 != null)
					{
						callback3();
					}
					this.OnMoveComplete();
				}).SetDelay(moveAnimationInfo.middleTime);
				return;
			}
			base.transform.position = target;
			UnityAction callback2 = callback;
			if (callback2 == null)
			{
				return;
			}
			callback2();
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x000BBBEC File Offset: 0x000B9DEC
		public void SetSlot(GameObject theSlot, bool moveAfterSet = false, UnityAction onCompleteMoveAfterSet = null)
		{
			this.slot = theSlot;
			if (moveAfterSet)
			{
				this.MoveBackToSlot(true, onCompleteMoveAfterSet);
			}
		}

		// Token: 0x040021A4 RID: 8612
		[SerializeField]
		protected float figureSpeed = 10f;

		// Token: 0x040021A5 RID: 8613
		private bool isMoving;

		// Token: 0x040021A6 RID: 8614
		private float moveTimeOut;

		// Token: 0x040021A7 RID: 8615
		private Tweener moveTweener;

		// Token: 0x040021A8 RID: 8616
		private UnityAction onComplete;

		// Token: 0x040021A9 RID: 8617
		private GameObject slot;
	}
}
