using System;
using System.Collections;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000930 RID: 2352
	public class LoadingCircle : MonoBehaviour
	{
		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06006204 RID: 25092 RVA: 0x000C06C9 File Offset: 0x000BE8C9
		// (set) Token: 0x06006205 RID: 25093 RVA: 0x000C06D1 File Offset: 0x000BE8D1
		public RectTransform rectTransform { get; private set; }

		// Token: 0x06006206 RID: 25094 RVA: 0x000C06DA File Offset: 0x000BE8DA
		private void Awake()
		{
			this.rectTransform = base.GetComponent<RectTransform>();
			this.iconTF = base.transform.Find("Icon");
		}

		// Token: 0x06006207 RID: 25095 RVA: 0x000C06FE File Offset: 0x000BE8FE
		private void Start()
		{
			base.StartCoroutine(this.WaitCheckScale());
		}

		// Token: 0x06006208 RID: 25096 RVA: 0x000C0710 File Offset: 0x000BE910
		private void Update()
		{
			this.rotateAngle = (this.rotateAngle + Time.deltaTime * 360f) % 360f;
			this.iconTF.eulerAngles = new Vector3(0f, 0f, -this.rotateAngle);
		}

		// Token: 0x06006209 RID: 25097 RVA: 0x000C075C File Offset: 0x000BE95C
		private IEnumerator WaitCheckScale()
		{
			WaitForSeconds wait = new WaitForSeconds(0.2f);
			while (!this.CheckScale())
			{
				yield return wait;
			}
			yield break;
			yield break;
		}

		// Token: 0x0600620A RID: 25098 RVA: 0x000C076C File Offset: 0x000BE96C
		private bool CheckScale()
		{
			float num = 1f;
			Transform transform = base.transform;
			while (transform != null)
			{
				num *= transform.localScale.x;
				transform = transform.parent;
			}
			if (num < 0f)
			{
				base.transform.localScale = new Vector3(-base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
				return true;
			}
			return false;
		}

		// Token: 0x040022A0 RID: 8864
		private Transform iconTF;

		// Token: 0x040022A1 RID: 8865
		private float rotateAngle;
	}
}
