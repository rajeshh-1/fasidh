using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B2C RID: 2860
	public class HomeDojoReceiver : MonoBehaviour
	{
		// Token: 0x06006A09 RID: 27145 RVA: 0x000DCAD0 File Offset: 0x000DACD0
		private void Awake()
		{
			this.spawner = base.gameObject.GetComponentInChildren<SkeletonSpawner>(true);
			this.fighterFigureHolder = base.transform.Find("Fighters");
			this.battleSpawnPoints = UIHelper.SafeFindComponent<BattleSpawnPoints>(base.transform, "SpawnPoints");
			this.RegisterHomeListener(HomeEventID.OnDojoSetPosition, delegate(object param)
			{
				this.OnLiveBattleLobbySetPositionEvent((AxiePositionParam)param);
			});
			this.RegisterHomeListener(HomeEventID.OnDojoRemovePosition, delegate(object param)
			{
				this.OnLiveBattleLobbyRemovePositionEvent((AxiePositionParam)param);
			});
			this.RegisterHomeListener(HomeEventID.OnDojoSelectAxie, delegate(object param)
			{
				this.OnHighlightAxieEvent((string)param);
			});
		}

		// Token: 0x06006A0A RID: 27146 RVA: 0x000DCB54 File Offset: 0x000DAD54
		private void OnEnable()
		{
			this.CleanFigures();
		}

		// Token: 0x06006A0B RID: 27147 RVA: 0x000DCB54 File Offset: 0x000DAD54
		private void OnDisable()
		{
			this.CleanFigures();
		}

		// Token: 0x06006A0C RID: 27148 RVA: 0x000DCB5C File Offset: 0x000DAD5C
		private void CleanFigures()
		{
			DynamicAxieFigure[] componentsInChildren = this.fighterFigureHolder.GetComponentsInChildren<DynamicAxieFigure>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				HomeAxieFigureCache.RestockFigure(componentsInChildren[i], false);
			}
		}

		// Token: 0x06006A0D RID: 27149 RVA: 0x000DCB8C File Offset: 0x000DAD8C
		private void OnHighlightAxieEvent(string id)
		{
			foreach (object obj in this.fighterFigureHolder)
			{
				Transform transform = (Transform)obj;
				if (transform.gameObject.activeSelf)
				{
					if (transform.gameObject.name == id)
					{
						this.SafeSetOutline(transform, true);
					}
					else
					{
						this.SafeSetOutline(transform, false);
					}
				}
			}
		}

		// Token: 0x06006A0E RID: 27150 RVA: 0x000DCC10 File Offset: 0x000DAE10
		private void SafeSetOutline(Transform figure, bool b)
		{
			figure.gameObject.GetComponentInChildren<SkeletonAnimation>() != null;
		}

		// Token: 0x06006A0F RID: 27151 RVA: 0x000DCC24 File Offset: 0x000DAE24
		private void OnDojoEndChangePositionEvent()
		{
			foreach (object obj in this.fighterFigureHolder)
			{
				Transform figure = (Transform)obj;
				this.SafeSetOutline(figure, false);
			}
		}

		// Token: 0x06006A10 RID: 27152 RVA: 0x000DCC80 File Offset: 0x000DAE80
		private void OnLiveBattleLobbySetPositionEvent(AxiePositionParam param)
		{
			SpawnPoint spawnPoint = this.battleSpawnPoints.FindSpawnPoint(0, param.position);
			foreach (object obj in this.fighterFigureHolder)
			{
				Transform transform = (Transform)obj;
				if (transform.gameObject.name == param.axieId)
				{
					transform.gameObject.SetActive(true);
					transform.position = spawnPoint.transform.position;
					this.ReorderMember();
					return;
				}
			}
			DynamicAxieFigure dynamicAxieFigure = UnitySingleton<HomeAxieFigureCache>.instance.LoadFigure(param.axieId, 1f);
			dynamicAxieFigure.transform.SetParent(this.fighterFigureHolder, false);
			dynamicAxieFigure.transform.position = spawnPoint.transform.position;
			this.PostHomeEvent(HomeEventID.OnDojoSpawnedAxie, dynamicAxieFigure);
			this.ReorderMember();
		}

		// Token: 0x06006A11 RID: 27153 RVA: 0x000DCD74 File Offset: 0x000DAF74
		private void OnLiveBattleLobbyRemovePositionEvent(AxiePositionParam param)
		{
			foreach (object obj in this.fighterFigureHolder)
			{
				Transform transform = (Transform)obj;
				if (param.axieId == "all" || transform.gameObject.name == param.axieId)
				{
					transform.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06006A12 RID: 27154 RVA: 0x000DCDFC File Offset: 0x000DAFFC
		private void ReorderMember()
		{
			Dictionary<Transform, int> dictionary = new Dictionary<Transform, int>();
			int num = 0;
			foreach (object obj in this.fighterFigureHolder)
			{
				Transform transform = (Transform)obj;
				int num2 = (int)(transform.position.y * (float)Screen.width + transform.position.x);
				dictionary.Add(transform, num2);
				if (num == 0 || num > num2)
				{
					num = num2;
				}
			}
			foreach (KeyValuePair<Transform, int> keyValuePair in dictionary)
			{
				if (keyValuePair.Value >= num)
				{
					keyValuePair.Key.SetAsFirstSibling();
					num = keyValuePair.Value;
				}
			}
		}

		// Token: 0x04002A44 RID: 10820
		private BattleSpawnPoints battleSpawnPoints;

		// Token: 0x04002A45 RID: 10821
		private Transform fighterFigureHolder;

		// Token: 0x04002A46 RID: 10822
		private SkeletonSpawner spawner;
	}
}
