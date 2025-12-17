using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000907 RID: 2311
	public class TransformRotater : MonoBehaviour
	{
		// Token: 0x06006129 RID: 24873 RVA: 0x000BD4F0 File Offset: 0x000BB6F0
		private void Update()
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			eulerAngles.z += this._speed * Time.deltaTime;
			base.transform.eulerAngles = eulerAngles;
		}

		// Token: 0x040021FF RID: 8703
		[SerializeField]
		private float _speed;
	}
}
