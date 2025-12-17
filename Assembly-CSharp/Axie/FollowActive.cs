using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011D3 RID: 4563
	public class FollowActive : MonoBehaviour
	{
		// Token: 0x060087B7 RID: 34743 RVA: 0x0013BFA9 File Offset: 0x0013A1A9
		[Button]
		public void PrintValue()
		{
			Debug.Log(this.source.isActive);
		}

		// Token: 0x060087B8 RID: 34744 RVA: 0x0013BFC0 File Offset: 0x0013A1C0
		[Button]
		private void OnValidate()
		{
			if (this.source == null)
			{
				return;
			}
			this.targets.ForEach(delegate(GameObject x)
			{
				if (!x)
				{
					return;
				}
				x.SetActive(this.source.isActive);
			});
			this.reverseTargets.ForEach(delegate(GameObject x)
			{
				if (!x)
				{
					return;
				}
				x.SetActive(!this.source.isActive);
			});
		}

		// Token: 0x060087B9 RID: 34745 RVA: 0x0013BFF9 File Offset: 0x0013A1F9
		private void Start()
		{
			this.OnValidate();
		}

		// Token: 0x060087BA RID: 34746 RVA: 0x0013BFF9 File Offset: 0x0013A1F9
		private void Update()
		{
			this.OnValidate();
		}

		// Token: 0x04004041 RID: 16449
		public FollowActive.SourceGroup source;

		// Token: 0x04004042 RID: 16450
		public List<GameObject> targets = new List<GameObject>();

		// Token: 0x04004043 RID: 16451
		public List<GameObject> reverseTargets = new List<GameObject>();

		// Token: 0x020011D4 RID: 4564
		public enum Operation
		{
			// Token: 0x04004045 RID: 16453
			And,
			// Token: 0x04004046 RID: 16454
			Or
		}

		// Token: 0x020011D5 RID: 4565
		[Serializable]
		public class SourceGroupChild : FollowActive.SourceGroup
		{
		}

		// Token: 0x020011D6 RID: 4566
		[Serializable]
		public class SourceGroup
		{
			// Token: 0x17001762 RID: 5986
			// (get) Token: 0x060087BF RID: 34751 RVA: 0x0013C064 File Offset: 0x0013A264
			public bool isActive
			{
				get
				{
					if (this.sourceObjects.Count == 0 || this.sourceObjects[0] == null)
					{
						if (!Application.isEditor)
						{
							throw new Exception("FollowActive.firstSource must have value");
						}
						return true;
					}
					else
					{
						bool flag = this.sourceObjects[0].activeInHierarchy;
						foreach (GameObject gameObject in this.sourceObjects)
						{
							if (this.operation == FollowActive.Operation.And)
							{
								flag = (flag && gameObject.activeInHierarchy);
							}
							else if (this.operation == FollowActive.Operation.Or)
							{
								flag = (flag || gameObject.activeInHierarchy);
							}
						}
						foreach (FollowActive.SourceGroupChild sourceGroupChild in this.sourceGroups)
						{
							if (this.operation == FollowActive.Operation.And)
							{
								flag = (flag && sourceGroupChild.isActive);
							}
							else if (this.operation == FollowActive.Operation.Or)
							{
								flag = (flag || sourceGroupChild.isActive);
							}
						}
						if (this.reverse)
						{
							return !flag;
						}
						return flag;
					}
				}
			}

			// Token: 0x04004047 RID: 16455
			public bool reverse;

			// Token: 0x04004048 RID: 16456
			public FollowActive.Operation operation;

			// Token: 0x04004049 RID: 16457
			public List<GameObject> sourceObjects = new List<GameObject>();

			// Token: 0x0400404A RID: 16458
			public List<FollowActive.SourceGroupChild> sourceGroups = new List<FollowActive.SourceGroupChild>();
		}
	}
}
