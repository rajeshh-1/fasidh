using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001095 RID: 4245
	public class RoninAxieRenderHandler : ISpineRenderHandler
	{
		// Token: 0x0600828A RID: 33418 RVA: 0x0012AB16 File Offset: 0x00128D16
		public RoninAxieRenderHandler()
		{
			Runner.ScheduleUpdate(new Action(this.ProcessLoadingQueue));
		}

		// Token: 0x0600828B RID: 33419 RVA: 0x0012AB45 File Offset: 0x00128D45
		public bool CanHandle(SpineRenderer renderer)
		{
			return this.GetRoninAxieData(renderer.Data) != null;
		}

		// Token: 0x0600828C RID: 33420 RVA: 0x0012AB58 File Offset: 0x00128D58
		public Task Prepare(SpineRenderer renderer)
		{
			RoninAxieRenderHandler.<Prepare>d__4 <Prepare>d__;
			<Prepare>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<Prepare>d__.<>4__this = this;
			<Prepare>d__.renderer = renderer;
			<Prepare>d__.<>1__state = -1;
			<Prepare>d__.<>t__builder.Start<RoninAxieRenderHandler.<Prepare>d__4>(ref <Prepare>d__);
			return <Prepare>d__.<>t__builder.Task;
		}

		// Token: 0x0600828D RID: 33421 RVA: 0x0012ABA4 File Offset: 0x00128DA4
		private void ProcessLoadingQueue()
		{
			AxieData axieData;
			if (!this._loadingQueue.TryDequeue(out axieData))
			{
				return;
			}
			AxieAccessory accessory = axieData.GetAccessory();
			Axie2dBuilderResult value = Mixer.Builder.BuildSpineFromGene(axieData.id.ToString(), axieData.genes, (accessory != null) ? accessory.Meta : null, 1f, false);
			this._cacheMixerResult[new ValueTuple<string, AxieAccessory>(axieData.genes, accessory)] = value;
		}

		// Token: 0x0600828E RID: 33422 RVA: 0x0012AC10 File Offset: 0x00128E10
		public void Render(SpineRenderer renderer)
		{
			AxieData roninAxieData = this.GetRoninAxieData(renderer.Data);
			AxieAccessory accessory = roninAxieData.GetAccessory();
			Axie2dBuilderResult axie2dBuilderResult;
			if (roninAxieData == null || !this._cacheMixerResult.TryGetValue(new ValueTuple<string, AxieAccessory>(roninAxieData.genes, accessory), out axie2dBuilderResult))
			{
				return;
			}
			SkeletonGraphic spine = renderer.Spine;
			spine.skeletonDataAsset = axie2dBuilderResult.skeletonDataAsset;
			spine.Initialize(true);
			spine.Skeleton.SetSkin("default");
			spine.Skeleton.SetSlotsToSetupPose();
			spine.AnimationState.SetAnimation(0, "action/idle/normal", true);
			spine.material = axie2dBuilderResult.sharedGraphicMaterial;
			spine.gameObject.GetOrAddComponent<AutoBlendAnimGraphicController>();
			string bodyClass;
			string bodyId;
			if (axie2dBuilderResult.adultCombo.ContainsKey("body") && axie2dBuilderResult.adultCombo["body"].Contains("mystic") && axie2dBuilderResult.adultCombo.TryGetValue("body-class", out bodyClass) && axie2dBuilderResult.adultCombo.TryGetValue("body-id", out bodyId))
			{
				spine.gameObject.GetOrAddComponent<MysticIdGraphicController>().Init(bodyClass, bodyId);
			}
			float scale = 100f;
			AxieCustomRenderData axieCustomRenderData = roninAxieData as AxieCustomRenderData;
			if (axieCustomRenderData != null)
			{
				scale = axieCustomRenderData.accessoryScale;
			}
			AccessoryGraphicController accessoryGraphicController = spine.GetComponentInChildren<AccessoryGraphicController>(true);
			if (accessoryGraphicController == null)
			{
				GameObject gameObject = new GameObject("AccessoryController");
				gameObject.transform.SetParent(spine.transform, false);
				accessoryGraphicController = gameObject.AddComponent<AccessoryGraphicController>();
			}
			accessoryGraphicController.Init(scale);
			accessoryGraphicController.gameObject.SetActive(true);
			foreach (string accessoryName in accessory.Meta.Values)
			{
				accessoryGraphicController.Equip(accessoryName);
			}
		}

		// Token: 0x0600828F RID: 33423 RVA: 0x0012ADD4 File Offset: 0x00128FD4
		private AxieData GetRoninAxieData(object data)
		{
			AxieData axieData = data as AxieData;
			if (axieData != null && axieData.IsRonin() && axieData.genes.IsOk())
			{
				return axieData;
			}
			return null;
		}

		// Token: 0x06008290 RID: 33424 RVA: 0x0012AE04 File Offset: 0x00129004
		public void Cleanup(SpineRenderer renderer)
		{
			AccessoryGraphicController componentInChildren = renderer.Spine.GetComponentInChildren<AccessoryGraphicController>();
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.SetActive(false);
			}
		}

		// Token: 0x04003BEB RID: 15339
		private Queue<AxieData> _loadingQueue = new Queue<AxieData>();

		// Token: 0x04003BEC RID: 15340
		private Dictionary<ValueTuple<string, AxieAccessory>, Axie2dBuilderResult> _cacheMixerResult = new Dictionary<ValueTuple<string, AxieAccessory>, Axie2dBuilderResult>();
	}
}
