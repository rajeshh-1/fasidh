using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000814 RID: 2068
	public class ParallaxV3 : MonoBehaviour
	{
		// Token: 0x06005C60 RID: 23648 RVA: 0x000AD1F1 File Offset: 0x000AB3F1
		private void Update_Chimera()
		{
			if (this.holdingLeft)
			{
				this.leftObject.position = this.holdingLeftPosition;
			}
		}

		// Token: 0x06005C61 RID: 23649 RVA: 0x000AD214 File Offset: 0x000AB414
		[Button]
		public void MoveToNextWave(float multiple = 6f, float time = 3f, Action onComplete = null)
		{
			this.moveStepReal = multiple * this.moveStep * 2f;
			Vector2 vector = new Vector2(-this.moveStepReal + this.vibrate.x, this.vibrate.y);
			this.holdingLeftPosition = this.leftObject.position;
			this.holdingLeft = true;
			this.isMoving = true;
			for (int i = 0; i < this.container.childCount; i++)
			{
				RectTransform component = this.container.GetChild(i).GetComponent<RectTransform>();
				int siblingIndex = component.GetSiblingIndex();
				Vector2 vector2 = component.anchoredPosition + new Vector2(vector.x, vector.y) * (float)siblingIndex;
				if (component == this.fighterParent)
				{
					Vector3 position = component.position;
					component.anchoredPosition = vector2;
					float x = position.x - component.position.x;
					this.rightObject.position += new Vector3(x, 0f, 0f);
					component.position = position;
				}
				component.DOKill(false);
				int i1 = i;
				component.DOAnchorPos(vector2, time, false).SetEase(Ease.Linear).OnComplete(delegate
				{
					this.isMoving = false;
					this.holdingLeft = false;
					if (i1 == 0)
					{
						Action onComplete2 = onComplete;
						if (onComplete2 == null)
						{
							return;
						}
						onComplete2();
					}
				});
			}
			this.firstMove = false;
		}

		// Token: 0x06005C62 RID: 23650 RVA: 0x000AD3A0 File Offset: 0x000AB5A0
		public void Move(Vector2 step, bool playAnimation = false)
		{
			this.isMoving = true;
			for (int i = 0; i < this.container.childCount; i++)
			{
				RectTransform component = this.container.GetChild(i).GetComponent<RectTransform>();
				int siblingIndex = component.GetSiblingIndex();
				Vector2 vector = component.anchoredPosition + new Vector2(step.x, step.y) * (float)siblingIndex;
				component.DOKill(false);
				if (playAnimation)
				{
					component.DOAnchorPos(vector, this.duration, false).SetEase(this.ease).OnComplete(delegate
					{
						this.isMoving = false;
					});
				}
				else
				{
					component.anchoredPosition = vector;
					this.isMoving = false;
				}
			}
		}

		// Token: 0x06005C63 RID: 23651 RVA: 0x000AD454 File Offset: 0x000AB654
		[Button]
		public void MoveLeft()
		{
			this.moveStepReal = (this.firstMove ? this.moveStep : (this.moveStep * 2f));
			this.Move(new Vector2(this.moveStepReal + this.vibrate.x, this.vibrate.y), true);
			this.firstMove = false;
		}

		// Token: 0x06005C64 RID: 23652 RVA: 0x000AD4B4 File Offset: 0x000AB6B4
		[Button]
		public void MoveRight()
		{
			this.moveStepReal = (this.firstMove ? this.moveStep : (this.moveStep * 2f));
			this.Move(new Vector2(-this.moveStepReal + this.vibrate.x, this.vibrate.y), true);
			this.firstMove = false;
		}

		// Token: 0x06005C65 RID: 23653 RVA: 0x000AD514 File Offset: 0x000AB714
		private void Update_Vibrate()
		{
			if (this.isMoving)
			{
				return;
			}
			if (this.vibrateInCircle)
			{
				this.MoveCircle();
				return;
			}
			if (this.vibrateStraight)
			{
				this.MoveStraight();
			}
		}

		// Token: 0x06005C66 RID: 23654 RVA: 0x000AD53C File Offset: 0x000AB73C
		private void MoveCircle()
		{
			this.fi += Time.deltaTime * this.rotateScale;
			float x = this.radius * Mathf.Cos(this.fi);
			float y = this.radius * Mathf.Sin(this.fi);
			Vector2 a = new Vector2(x, y);
			this.Move(a - this.vibrate, false);
			this.vibrate = a;
		}

		// Token: 0x06005C67 RID: 23655 RVA: 0x000AD5AC File Offset: 0x000AB7AC
		private void MoveStraight()
		{
			this.velocity += new Vector2(this.accelerate.x * this.velocityDirection.x, this.accelerate.y * this.velocityDirection.y);
			if (Mathf.Abs(this.velocity.x) >= this.maxVelocity.x)
			{
				this.velocityDirection.x = this.velocityDirection.x * -1f;
			}
			if (Mathf.Abs(this.velocity.y) >= this.maxVelocity.y)
			{
				this.velocityDirection.y = this.velocityDirection.y * -1f;
			}
			this.vibrate += Vector2.one * Time.deltaTime * this.velocity;
			this.Move(this.velocity * Time.deltaTime, false);
		}

		// Token: 0x04001D56 RID: 7510
		[Header("Move to wave")]
		[Space]
		public Transform fighterParent;

		// Token: 0x04001D57 RID: 7511
		public Transform leftObject;

		// Token: 0x04001D58 RID: 7512
		public Transform rightObject;

		// Token: 0x04001D59 RID: 7513
		private bool holdingLeft;

		// Token: 0x04001D5A RID: 7514
		private Vector2 holdingLeftPosition;

		// Token: 0x04001D5B RID: 7515
		public Transform container;

		// Token: 0x04001D5C RID: 7516
		public float moveStep = 5f;

		// Token: 0x04001D5D RID: 7517
		public float duration = 1f;

		// Token: 0x04001D5E RID: 7518
		public Ease ease = Ease.OutSine;

		// Token: 0x04001D5F RID: 7519
		private bool firstMove = true;

		// Token: 0x04001D60 RID: 7520
		private bool isMoving;

		// Token: 0x04001D61 RID: 7521
		private float moveStepReal = 5f;

		// Token: 0x04001D62 RID: 7522
		[Space]
		[Header("Vibrating circle")]
		public bool vibrateInCircle = true;

		// Token: 0x04001D63 RID: 7523
		public float rotateScale = 2f;

		// Token: 0x04001D64 RID: 7524
		public float radius = 10f;

		// Token: 0x04001D65 RID: 7525
		[Space]
		[Header("Vibrating strainght")]
		public bool vibrateStraight = true;

		// Token: 0x04001D66 RID: 7526
		public Vector2 accelerate = Vector2.one * 0.01f;

		// Token: 0x04001D67 RID: 7527
		public Vector2 maxVelocity = Vector2.one * 0.5f;

		// Token: 0x04001D68 RID: 7528
		private float fi;

		// Token: 0x04001D69 RID: 7529
		private Vector2 velocity = Vector2.zero;

		// Token: 0x04001D6A RID: 7530
		private Vector2 velocityDirection = Vector2.one;

		// Token: 0x04001D6B RID: 7531
		private Vector2 vibrate = Vector2.zero;
	}
}
