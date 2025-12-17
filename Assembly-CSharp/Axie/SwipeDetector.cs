using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011BF RID: 4543
	public class SwipeDetector : MonoBehaviour
	{
		// Token: 0x0600874A RID: 34634 RVA: 0x0013A6F4 File Offset: 0x001388F4
		private void Update()
		{
			foreach (Touch touch in Input.touches)
			{
				if (touch.phase == TouchPhase.Began)
				{
					this.fingerUp = touch.position;
					this.fingerDown = touch.position;
				}
				if (touch.phase == TouchPhase.Moved && !this.detectAfterRelease)
				{
					this.fingerDown = touch.position;
					this.checkSwipe();
				}
				if (touch.phase == TouchPhase.Ended)
				{
					this.fingerDown = touch.position;
					this.checkSwipe();
				}
			}
		}

		// Token: 0x0600874B RID: 34635 RVA: 0x0013A784 File Offset: 0x00138984
		private void checkSwipe()
		{
			if (this.verticalMove() > this.threshold && this.verticalMove() > this.horizontalValMove())
			{
				if (this.fingerDown.y - this.fingerUp.y > 0f)
				{
					this.OnSwipeUp();
				}
				else if (this.fingerDown.y - this.fingerUp.y < 0f)
				{
					this.OnSwipeDown();
				}
				this.fingerUp = this.fingerDown;
				return;
			}
			if (this.horizontalValMove() > this.threshold && this.horizontalValMove() > this.verticalMove())
			{
				if (this.fingerDown.x - this.fingerUp.x > 0f)
				{
					this.OnSwipeRight();
				}
				else if (this.fingerDown.x - this.fingerUp.x < 0f)
				{
					this.OnSwipeLeft();
				}
				this.fingerUp = this.fingerDown;
			}
		}

		// Token: 0x0600874C RID: 34636 RVA: 0x0013A876 File Offset: 0x00138A76
		private float verticalMove()
		{
			return Mathf.Abs(this.fingerDown.y - this.fingerUp.y);
		}

		// Token: 0x0600874D RID: 34637 RVA: 0x0013A894 File Offset: 0x00138A94
		private float horizontalValMove()
		{
			return Mathf.Abs(this.fingerDown.x - this.fingerUp.x);
		}

		// Token: 0x0600874E RID: 34638 RVA: 0x0013A8B2 File Offset: 0x00138AB2
		private void OnSwipeUp()
		{
			UnityAction<MoveDirection> unityAction = this.onSwipe;
			if (unityAction == null)
			{
				return;
			}
			unityAction(MoveDirection.Up);
		}

		// Token: 0x0600874F RID: 34639 RVA: 0x0013A8C5 File Offset: 0x00138AC5
		private void OnSwipeDown()
		{
			UnityAction<MoveDirection> unityAction = this.onSwipe;
			if (unityAction == null)
			{
				return;
			}
			unityAction(MoveDirection.Down);
		}

		// Token: 0x06008750 RID: 34640 RVA: 0x0013A8D8 File Offset: 0x00138AD8
		private void OnSwipeLeft()
		{
			UnityAction<MoveDirection> unityAction = this.onSwipe;
			if (unityAction == null)
			{
				return;
			}
			unityAction(MoveDirection.Left);
		}

		// Token: 0x06008751 RID: 34641 RVA: 0x0013A8EB File Offset: 0x00138AEB
		private void OnSwipeRight()
		{
			UnityAction<MoveDirection> unityAction = this.onSwipe;
			if (unityAction == null)
			{
				return;
			}
			unityAction(MoveDirection.Right);
		}

		// Token: 0x04004005 RID: 16389
		public bool detectAfterRelease = true;

		// Token: 0x04004006 RID: 16390
		public float threshold = 20f;

		// Token: 0x04004007 RID: 16391
		private Vector2 fingerDown;

		// Token: 0x04004008 RID: 16392
		private Vector2 fingerUp;

		// Token: 0x04004009 RID: 16393
		public UnityAction<MoveDirection> onSwipe;
	}
}
