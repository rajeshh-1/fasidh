using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200086A RID: 2154
	public class BattleSpawnPoints : MonoBehaviour
	{
		// Token: 0x06005DF2 RID: 24050 RVA: 0x000B2427 File Offset: 0x000B0627
		private void OnValidate()
		{
			this.InitIfNeeded();
		}

		// Token: 0x06005DF3 RID: 24051 RVA: 0x000B2427 File Offset: 0x000B0627
		private void Awake()
		{
			this.InitIfNeeded();
		}

		// Token: 0x06005DF4 RID: 24052 RVA: 0x000B242F File Offset: 0x000B062F
		public void Reverse()
		{
			this.InitIfNeeded();
			this.spawnPoints.Reverse();
		}

		// Token: 0x06005DF5 RID: 24053 RVA: 0x000B2444 File Offset: 0x000B0644
		private void InitIfNeeded()
		{
			if (this.spawnPoints == null || this.spawnPoints.Count == 0)
			{
				this.spawnPoints = new List<List<SpawnPoint>>
				{
					new List<SpawnPoint>()
				};
				if (this.leftHolder == null)
				{
					this.leftHolder = base.transform.Find("Left");
				}
				foreach (object obj in this.leftHolder)
				{
					Transform transform = (Transform)obj;
					SpawnPoint spawnPoint = transform.gameObject.GetComponent<SpawnPoint>();
					if (spawnPoint == null)
					{
						spawnPoint = transform.gameObject.AddComponent<SpawnPoint>();
					}
					spawnPoint.SetVisible(false);
					this.spawnPoints[0].Add(spawnPoint);
					SpawnPoint spawnPoint2 = spawnPoint;
					spawnPoint2.onSelect = (Action<SpawnPoint>)Delegate.Combine(spawnPoint2.onSelect, new Action<SpawnPoint>(this.OnSelectPoint));
				}
				this.spawnPoints.Add(new List<SpawnPoint>());
				if (this.rightHolder == null)
				{
					this.rightHolder = base.transform.Find("Right");
				}
				foreach (object obj2 in this.rightHolder)
				{
					Transform transform2 = (Transform)obj2;
					SpawnPoint spawnPoint3 = transform2.gameObject.GetComponent<SpawnPoint>();
					if (spawnPoint3 == null)
					{
						spawnPoint3 = transform2.gameObject.AddComponent<SpawnPoint>();
					}
					spawnPoint3.SetVisible(false);
					this.spawnPoints[1].Add(spawnPoint3);
					SpawnPoint spawnPoint4 = spawnPoint3;
					spawnPoint4.onSelect = (Action<SpawnPoint>)Delegate.Combine(spawnPoint4.onSelect, new Action<SpawnPoint>(this.OnSelectPoint));
				}
				using (List<List<SpawnPoint>>.Enumerator enumerator2 = this.spawnPoints.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						enumerator2.Current.Sort((SpawnPoint x, SpawnPoint y) => string.Compare(x.gameObject.name, y.gameObject.name, StringComparison.Ordinal));
					}
				}
			}
		}

		// Token: 0x06005DF6 RID: 24054 RVA: 0x000B2680 File Offset: 0x000B0880
		private void OnSelectPoint(SpawnPoint point)
		{
			this.InitIfNeeded();
			int item = this.GetIndexOfPoint(point).Item1;
			foreach (SpawnPoint spawnPoint in this.spawnPoints[item])
			{
				spawnPoint.SetHovering(spawnPoint == point);
			}
			Action<int, int> action = this.onSelectPoint;
			if (action == null)
			{
				return;
			}
			action(item, this.spawnPoints[item].IndexOf(point));
		}

		// Token: 0x06005DF7 RID: 24055 RVA: 0x000B2714 File Offset: 0x000B0914
		public SpawnPoint FindSpawnPoint(int teamId, int position)
		{
			this.InitIfNeeded();
			return this.spawnPoints[teamId][position];
		}

		// Token: 0x06005DF8 RID: 24056 RVA: 0x000B2730 File Offset: 0x000B0930
		public ValueTuple<int, int> GetIndexOfPoint(SpawnPoint point)
		{
			this.InitIfNeeded();
			for (int i = 0; i < this.spawnPoints.Count; i++)
			{
				int num = this.spawnPoints[i].IndexOf(point);
				if (num >= 0)
				{
					return new ValueTuple<int, int>(i, num);
				}
			}
			return new ValueTuple<int, int>(0, -1);
		}

		// Token: 0x06005DF9 RID: 24057 RVA: 0x000B2780 File Offset: 0x000B0980
		[Button]
		public void SetTeamVisible(int teamIndex, bool enable)
		{
			this.InitIfNeeded();
			foreach (SpawnPoint spawnPoint in this.spawnPoints[teamIndex])
			{
				spawnPoint.SetVisible(enable);
			}
		}

		// Token: 0x04001F60 RID: 8032
		public Transform leftHolder;

		// Token: 0x04001F61 RID: 8033
		public Transform rightHolder;

		// Token: 0x04001F62 RID: 8034
		public Action<int, int> onSelectPoint;

		// Token: 0x04001F63 RID: 8035
		public List<List<SpawnPoint>> spawnPoints;
	}
}
