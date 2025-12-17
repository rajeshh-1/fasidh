using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200071E RID: 1822
	public class CardBattleBoostrap : BaseBoostrapScene
	{
		// Token: 0x060057EF RID: 22511 RVA: 0x00099344 File Offset: 0x00097544
		private void Awake()
		{
			ParticleRandomizer particleRandomizer = UnityEngine.Object.FindObjectOfType<ParticleRandomizer>();
			if (particleRandomizer != null)
			{
				List<string> particles = HttpConstants.Current.battle.particles;
				particleRandomizer.runners.RemoveAll((ParticleRandomizer.ItemRunner x) => x.particleSystem == null || !particles.Contains(x.particleSystem.name));
			}
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x00099393 File Offset: 0x00097593
		private void Start()
		{
			this.Init();
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x0009939B File Offset: 0x0009759B
		protected override IBaseLauncher[] GetLauncherGameObjects()
		{
			return this.launchers.ToArray();
		}

		// Token: 0x060057F2 RID: 22514 RVA: 0x000993A8 File Offset: 0x000975A8
		protected override void Init()
		{
			base.Init();
			UnitySingleton<BattleEnvironment>.instance.InitWorld(1f);
			Camera[] array = UnityEngine.Object.FindObjectsOfType<Camera>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].orthographicSize = UnitySingleton<BattleEnvironment>.instance.viewHeight / 2f;
			}
			this.launchers = new List<IBaseLauncher>(UnityEngine.Object.FindObjectsOfType<MonoBehaviour>().OfType<IBaseLauncher>());
			base.StartCoroutine(base.LoadProcess());
		}

		// Token: 0x040019A3 RID: 6563
		private List<IBaseLauncher> launchers;
	}
}
