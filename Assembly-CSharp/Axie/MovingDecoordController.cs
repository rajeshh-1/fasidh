using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000904 RID: 2308
	public class MovingDecoordController : MonoBehaviour
	{
		// Token: 0x0600611F RID: 24863 RVA: 0x000BD1BC File Offset: 0x000BB3BC
		private void Awake()
		{
			this.dir = new Vector2(1f, 3f);
			this.dir.Normalize();
			this.modular = this.rootRT.sizeDelta - new Vector2(1495f, 841f);
		}

		// Token: 0x06006120 RID: 24864 RVA: 0x000BD210 File Offset: 0x000BB410
		private void Update()
		{
			Vector2 vector = this.rootRT.anchoredPosition + this.dir * Time.deltaTime * 30f;
			if (vector.x >= this.modular.x)
			{
				vector.x -= this.modular.x;
			}
			else if (vector.x < 0f)
			{
				vector.x += this.modular.x;
			}
			if (vector.y >= this.modular.y)
			{
				vector.y -= this.modular.y;
			}
			else if (vector.y < 0f)
			{
				vector.y += this.modular.y;
			}
			this.rootRT.anchoredPosition = vector;
		}

		// Token: 0x040021F7 RID: 8695
		[SerializeField]
		protected RectTransform rootRT;

		// Token: 0x040021F8 RID: 8696
		private Vector2 dir = Vector2.zero;

		// Token: 0x040021F9 RID: 8697
		private Vector2 modular = Vector2.zero;
	}
}
