using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using SkyMavis.AxieMixer.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B3C RID: 2876
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, true, "", false, new string[]
	{

	})]
	public class HomeAxieFigureCache : UnitySingleton<HomeAxieFigureCache>
	{
		// Token: 0x06006A88 RID: 27272 RVA: 0x000DF444 File Offset: 0x000DD644
		private void UpdateDestroyTick()
		{
			foreach (DynamicAxieFigure dynamicAxieFigure in this.cachingAxieFigures)
			{
				if (dynamicAxieFigure.spine != null && !dynamicAxieFigure.spine.gameObject.activeSelf)
				{
					dynamicAxieFigure.destroyTick++;
				}
			}
			this.cachingAxieFigures = (from fighter in this.cachingAxieFigures
			orderby fighter.destroyTick
			select fighter).ToList<DynamicAxieFigure>();
		}

		// Token: 0x06006A89 RID: 27273 RVA: 0x000DF4F4 File Offset: 0x000DD6F4
		public static void DisableAllFigures(bool force = false)
		{
			if (!Main.IsInHome && !force)
			{
				return;
			}
			List<DynamicAxieFigure> list = new List<DynamicAxieFigure>();
			foreach (DynamicAxieFigure dynamicAxieFigure in UnitySingleton<HomeAxieFigureCache>.instance.cachingAxieFigures)
			{
				if (dynamicAxieFigure == null || dynamicAxieFigure.gameObject == null)
				{
					list.Add(dynamicAxieFigure);
				}
				else
				{
					dynamicAxieFigure.gameObject.SetActive(false);
					dynamicAxieFigure.transform.SetParent(UnitySingleton<HomeAxieFigureCache>.instance.transform, false);
				}
			}
			list.ForEach(delegate(DynamicAxieFigure x)
			{
				UnitySingleton<HomeAxieFigureCache>.instance.cachingAxieFigures.Remove(x);
			});
		}

		// Token: 0x06006A8A RID: 27274 RVA: 0x000DF5BC File Offset: 0x000DD7BC
		public static void RestockFigure(DynamicAxieFigure figure, bool force = false)
		{
			if (!Main.IsInHome && !force)
			{
				return;
			}
			if (UnitySingleton<HomeAxieFigureCache>.instance.cachingAxieFigures.Contains(figure))
			{
				figure.gameObject.SetActive(false);
				figure.transform.SetParent(UnitySingleton<HomeAxieFigureCache>.instance.transform, false);
			}
		}

		// Token: 0x06006A8B RID: 27275 RVA: 0x000DF608 File Offset: 0x000DD808
		public DynamicAxieFigure LoadFigure(string axiePackedId, float scale = 2f)
		{
			foreach (DynamicAxieFigure dynamicAxieFigure in this.cachingAxieFigures)
			{
				if (dynamicAxieFigure.fighterId == axiePackedId)
				{
					dynamicAxieFigure.gameObject.SetActive(true);
					if (dynamicAxieFigure.spine != null)
					{
						Vector3 localScale = new Vector3((float)((scale > 0f) ? -1 : 1), 1f, 1f) * (Mathf.Abs(scale) * 64f);
						dynamicAxieFigure.spine.transform.localScale = localScale;
					}
					dynamicAxieFigure.destroyTick = 0;
					this.UpdateDestroyTick();
					return this.ResetFigure(dynamicAxieFigure);
				}
			}
			int num = 0;
			int num2 = -1;
			for (int i = 0; i < this.cachingAxieFigures.Count; i++)
			{
				DynamicAxieFigure dynamicAxieFigure2 = this.cachingAxieFigures[i];
				if (dynamicAxieFigure2.spine != null && !dynamicAxieFigure2.spine.gameObject.activeSelf)
				{
					if (num < 6)
					{
						num++;
					}
					else
					{
						UnityEngine.Object.Destroy(dynamicAxieFigure2.spine);
						dynamicAxieFigure2.spine = null;
					}
				}
				else if (dynamicAxieFigure2.spine == null && !dynamicAxieFigure2.loadingCircle.gameObject.activeSelf)
				{
					num2 = i;
				}
			}
			DynamicAxieFigure dynamicAxieFigure3;
			if (num2 != -1)
			{
				dynamicAxieFigure3 = this.cachingAxieFigures[num2];
				dynamicAxieFigure3.name = axiePackedId;
			}
			else
			{
				dynamicAxieFigure3 = UIHelper.New<DynamicAxieFigure>("Home/DynamicAxieFigure", base.transform);
				dynamicAxieFigure3.name = axiePackedId;
				this.cachingAxieFigures.Add(dynamicAxieFigure3);
			}
			if (!axiePackedId.IsAxieId())
			{
				dynamicAxieFigure3 = this.LoadChimeraFigure(dynamicAxieFigure3, axiePackedId, scale * 64f);
			}
			else
			{
				dynamicAxieFigure3 = this.LoadAxieFigure(dynamicAxieFigure3, axiePackedId, scale * 64f);
			}
			return this.ResetFigure(dynamicAxieFigure3);
		}

		// Token: 0x06006A8C RID: 27276 RVA: 0x000DF7F0 File Offset: 0x000DD9F0
		private DynamicAxieFigure LoadChimeraFigure(DynamicAxieFigure dynamicAxie, string axieId, float scale)
		{
			dynamicAxie.fighterId = axieId;
			dynamicAxie.destroyTick = 0;
			this.UpdateDestroyTick();
			dynamicAxie.spine.transform.localScale = new Vector3((float)((scale > 0f) ? -1 : 1), 1f, 1f) * Mathf.Abs(scale);
			Chimera2dSpineFetcher.RenderAsync(dynamicAxie.spine, axieId, delegate(string id, SkeletonAsset asset)
			{
				if (this != null && this.gameObject != null && dynamicAxie != null && dynamicAxie.spine != null)
				{
					dynamicAxie.loadingCircle.SafeActive(false);
				}
			});
			return dynamicAxie;
		}

		// Token: 0x06006A8D RID: 27277 RVA: 0x000DF890 File Offset: 0x000DDA90
		private DynamicAxieFigure LoadAxieFigure(DynamicAxieFigure dynamicAxie, string axiePackedId, float scale)
		{
			dynamicAxie.fighterId = axiePackedId;
			dynamicAxie.loadingCircle.SafeActive(true);
			dynamicAxie.destroyTick = 0;
			this.UpdateDestroyTick();
			dynamicAxie.spine.transform.localScale = new Vector3((float)((scale > 0f) ? -1 : 1), 1f, 1f) * Mathf.Abs(scale);
			Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(dynamicAxie.spine, axiePackedId, 0, null, delegate(string id, Axie2dBuilderResult result)
			{
				if (this != null && this.gameObject != null && dynamicAxie != null && dynamicAxie.spine != null)
				{
					dynamicAxie.loadingCircle.SafeActive(false);
				}
			}, false, "", false);
			return dynamicAxie;
		}

		// Token: 0x06006A8E RID: 27278 RVA: 0x000DF954 File Offset: 0x000DDB54
		private DynamicAxieFigure ResetFigure(DynamicAxieFigure figure)
		{
			figure.interactable = false;
			if (figure.spine != null && figure.spine.AnimationState != null)
			{
				figure.spine.AnimationState.ClearListenerNotifications();
				figure.spine.AnimationState.SetAnimation(0, "action/idle/normal", true);
			}
			return figure;
		}

		// Token: 0x06006A8F RID: 27279 RVA: 0x000DF9AC File Offset: 0x000DDBAC
		public void UnCache(string figureName)
		{
			this.cachingAxieFigures.RemoveAll((DynamicAxieFigure x) => x.fighterId == figureName);
		}

		// Token: 0x04002AC1 RID: 10945
		private List<DynamicAxieFigure> cachingAxieFigures = new List<DynamicAxieFigure>();
	}
}
