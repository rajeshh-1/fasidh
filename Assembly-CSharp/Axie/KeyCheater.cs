using System;
using EasyButtons;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x0200085E RID: 2142
	[RequireComponent(typeof(SwipeDetector))]
	public class KeyCheater : MonoBehaviour
	{
		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06005DDA RID: 24026 RVA: 0x000B221E File Offset: 0x000B041E
		protected virtual KeyCode[] keys { get; }

		// Token: 0x06005DDB RID: 24027 RVA: 0x000B2228 File Offset: 0x000B0428
		protected virtual void Update()
		{
			if (!this.ShouldCheckKey())
			{
				return;
			}
			if (Input.GetKeyDown(this.keys[this.keyIndex]))
			{
				this.keyIndex++;
				if (this.keyIndex >= this.keys.Length)
				{
					this.Execute();
					this.keyIndex = 0;
					return;
				}
			}
			else if (Input.anyKeyDown)
			{
				this.keyIndex = 0;
			}
		}

		// Token: 0x06005DDC RID: 24028 RVA: 0x000B228C File Offset: 0x000B048C
		protected virtual bool ShouldCheckKey()
		{
			return !Application.isMobilePlatform;
		}

		// Token: 0x06005DDD RID: 24029 RVA: 0x000B2296 File Offset: 0x000B0496
		protected virtual bool ShouldCheckSwipe()
		{
			return Application.isMobilePlatform;
		}

		// Token: 0x06005DDE RID: 24030 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Execute()
		{
		}

		// Token: 0x06005DDF RID: 24031 RVA: 0x000B229D File Offset: 0x000B049D
		private void OnValidate()
		{
			if (this.swipeDetector == null)
			{
				this.swipeDetector = base.GetComponent<SwipeDetector>();
			}
		}

		// Token: 0x06005DE0 RID: 24032 RVA: 0x000B22BC File Offset: 0x000B04BC
		protected virtual void Awake()
		{
			this.OnValidate();
			if (this.swipeDetector)
			{
				SwipeDetector swipeDetector = this.swipeDetector;
				swipeDetector.onSwipe = (UnityAction<MoveDirection>)Delegate.Remove(swipeDetector.onSwipe, new UnityAction<MoveDirection>(this.OnSwipe));
				SwipeDetector swipeDetector2 = this.swipeDetector;
				swipeDetector2.onSwipe = (UnityAction<MoveDirection>)Delegate.Combine(swipeDetector2.onSwipe, new UnityAction<MoveDirection>(this.OnSwipe));
			}
		}

		// Token: 0x06005DE1 RID: 24033 RVA: 0x000B232C File Offset: 0x000B052C
		[Button]
		protected virtual void OnSwipe(MoveDirection direction)
		{
			if (!this.ShouldCheckSwipe())
			{
				return;
			}
			if (KeyCheater.KeyCodeFromDirection(direction) == this.keys[this.keyIndex])
			{
				this.keyIndex++;
				if (this.keyIndex >= this.keys.Length)
				{
					this.Execute();
					this.keyIndex = 0;
					return;
				}
			}
			else
			{
				this.keyIndex = 0;
			}
		}

		// Token: 0x06005DE2 RID: 24034 RVA: 0x000B238C File Offset: 0x000B058C
		private static KeyCode KeyCodeFromDirection(MoveDirection direction)
		{
			KeyCode result;
			switch (direction)
			{
			case MoveDirection.Left:
				result = KeyCode.LeftArrow;
				break;
			case MoveDirection.Up:
				result = KeyCode.UpArrow;
				break;
			case MoveDirection.Right:
				result = KeyCode.RightArrow;
				break;
			case MoveDirection.Down:
				result = KeyCode.DownArrow;
				break;
			default:
				result = KeyCode.End;
				break;
			}
			return result;
		}

		// Token: 0x04001EB9 RID: 7865
		private int keyIndex;

		// Token: 0x04001EBB RID: 7867
		public SwipeDetector swipeDetector;
	}
}
