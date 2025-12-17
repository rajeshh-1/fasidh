using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AxieCore.Singleton;
using Core;
using SkyMavis.AxieMixer;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A0C RID: 2572
	public class AxieDebugPopup : BaseUIView
	{
		// Token: 0x060063E7 RID: 25575 RVA: 0x000C7264 File Offset: 0x000C5464
		protected override void OnBeforeShow(object initData)
		{
			this.InitUI();
			this.InitData();
			this.OnRandomClicked();
			this._view.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this._view.BtnRandom.AddClickListener(new UnityAction(this.OnRandomClicked));
			this._view.BtnCreateAxie.AddClickListener(new UnityAction(this.OnCreateAxieClicked));
			this._view.BtnViewAxieInfo.AddClickListener(new UnityAction(this.OnViewAxieInfoClicked));
			this._view.InputGenes.onSubmit.AddListener(new UnityAction<string>(this.OnGenesChanged));
			this._view.InputAxieId.onSubmit.AddListener(new UnityAction<string>(this.OnAxieIdChanged));
		}

		// Token: 0x060063E8 RID: 25576 RVA: 0x000C7338 File Offset: 0x000C5538
		private void OnGenesChanged(string value)
		{
			try
			{
				this._geneInfos.SetGenes(value);
				this.UpdateBodyInfos();
				this.UpdatePartInfos();
				this.ReloadSpine();
				this._view.InputGenes.targetGraphic.color = Color.white;
			}
			catch (Exception)
			{
				this._view.InputGenes.targetGraphic.color = Color.red;
			}
		}

		// Token: 0x060063E9 RID: 25577 RVA: 0x000C73AC File Offset: 0x000C55AC
		private void OnAxieIdChanged(string value)
		{
			AxieDebugPopup.<OnAxieIdChanged>d__8 <OnAxieIdChanged>d__;
			<OnAxieIdChanged>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnAxieIdChanged>d__.<>4__this = this;
			<OnAxieIdChanged>d__.value = value;
			<OnAxieIdChanged>d__.<>1__state = -1;
			<OnAxieIdChanged>d__.<>t__builder.Start<AxieDebugPopup.<OnAxieIdChanged>d__8>(ref <OnAxieIdChanged>d__);
		}

		// Token: 0x060063EA RID: 25578 RVA: 0x000C73EC File Offset: 0x000C55EC
		private void OnPartSkinClicked(PartType type)
		{
			AxieDebugPopup.<OnPartSkinClicked>d__9 <OnPartSkinClicked>d__;
			<OnPartSkinClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnPartSkinClicked>d__.<>4__this = this;
			<OnPartSkinClicked>d__.type = type;
			<OnPartSkinClicked>d__.<>1__state = -1;
			<OnPartSkinClicked>d__.<>t__builder.Start<AxieDebugPopup.<OnPartSkinClicked>d__9>(ref <OnPartSkinClicked>d__);
		}

		// Token: 0x060063EB RID: 25579 RVA: 0x000C742C File Offset: 0x000C562C
		private void OnPartClicked(PartType type)
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/PartFilter", LayerType.Popup, ViewTransitionType.Active, null, new PartFilterView.ViewData
			{
				allowPartType = type,
				isStarter = false,
				onSelected = delegate(CardInfo cardInfo)
				{
					this._partViews[type].TextPart.text = this.GetPartStr(cardInfo.Id);
					this._geneInfos.partIds[(int)type] = cardInfo.Id;
					this._geneInfos.UpdateGene();
					this.UpdateGeneText();
					this.ReloadSpine();
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060063EC RID: 25580 RVA: 0x000C7496 File Offset: 0x000C5696
		private void OnBodyInfoClicked(AxieDebugPopup.BodyInfoType type)
		{
			if (type == AxieDebugPopup.BodyInfoType.Class)
			{
				this.OnBodyClassClicked();
			}
			if (type == AxieDebugPopup.BodyInfoType.Contribution)
			{
				this.OnBodyContributionClicked();
			}
			if (type == AxieDebugPopup.BodyInfoType.Shape)
			{
				this.OnBodyShapeClicked();
			}
			if (type == AxieDebugPopup.BodyInfoType.Skin)
			{
				this.OnBodySkinClicked();
			}
		}

		// Token: 0x060063ED RID: 25581 RVA: 0x000C74C0 File Offset: 0x000C56C0
		private void OnBodyClassClicked()
		{
			AxieDebugPopup.<OnBodyClassClicked>d__12 <OnBodyClassClicked>d__;
			<OnBodyClassClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBodyClassClicked>d__.<>4__this = this;
			<OnBodyClassClicked>d__.<>1__state = -1;
			<OnBodyClassClicked>d__.<>t__builder.Start<AxieDebugPopup.<OnBodyClassClicked>d__12>(ref <OnBodyClassClicked>d__);
		}

		// Token: 0x060063EE RID: 25582 RVA: 0x000C74F8 File Offset: 0x000C56F8
		private void OnBodyContributionClicked()
		{
			AxieDebugPopup.<OnBodyContributionClicked>d__13 <OnBodyContributionClicked>d__;
			<OnBodyContributionClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBodyContributionClicked>d__.<>4__this = this;
			<OnBodyContributionClicked>d__.<>1__state = -1;
			<OnBodyContributionClicked>d__.<>t__builder.Start<AxieDebugPopup.<OnBodyContributionClicked>d__13>(ref <OnBodyContributionClicked>d__);
		}

		// Token: 0x060063EF RID: 25583 RVA: 0x000C7530 File Offset: 0x000C5730
		private void OnBodyShapeClicked()
		{
			AxieDebugPopup.<OnBodyShapeClicked>d__14 <OnBodyShapeClicked>d__;
			<OnBodyShapeClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBodyShapeClicked>d__.<>4__this = this;
			<OnBodyShapeClicked>d__.<>1__state = -1;
			<OnBodyShapeClicked>d__.<>t__builder.Start<AxieDebugPopup.<OnBodyShapeClicked>d__14>(ref <OnBodyShapeClicked>d__);
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x000C7568 File Offset: 0x000C5768
		private void OnCreateAxieClicked()
		{
			AxieDebugPopup.<OnCreateAxieClicked>d__15 <OnCreateAxieClicked>d__;
			<OnCreateAxieClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnCreateAxieClicked>d__.<>4__this = this;
			<OnCreateAxieClicked>d__.<>1__state = -1;
			<OnCreateAxieClicked>d__.<>t__builder.Start<AxieDebugPopup.<OnCreateAxieClicked>d__15>(ref <OnCreateAxieClicked>d__);
		}

		// Token: 0x060063F1 RID: 25585 RVA: 0x000C75A0 File Offset: 0x000C57A0
		private void OnViewAxieInfoClicked()
		{
			AxieData axieData = this._geneInfos.ToAxieData();
			if (axieData != null)
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/AxieParts", LayerType.Popup, ViewTransitionType.Active, null, axieData, LayerQueueType.Normal, "", 0.8f, false, null);
			}
		}

		// Token: 0x060063F2 RID: 25586 RVA: 0x000C75DC File Offset: 0x000C57DC
		private void OnRandomClicked()
		{
			this.RandomGeneInfos();
			this.UpdateBodyInfos();
			this.UpdatePartInfos();
			this.UpdateGeneText();
			this.ReloadSpine();
		}

		// Token: 0x060063F3 RID: 25587 RVA: 0x000C75FC File Offset: 0x000C57FC
		private void OnBodySkinClicked()
		{
			AxieDebugPopup.<OnBodySkinClicked>d__18 <OnBodySkinClicked>d__;
			<OnBodySkinClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBodySkinClicked>d__.<>4__this = this;
			<OnBodySkinClicked>d__.<>1__state = -1;
			<OnBodySkinClicked>d__.<>t__builder.Start<AxieDebugPopup.<OnBodySkinClicked>d__18>(ref <OnBodySkinClicked>d__);
		}

		// Token: 0x060063F4 RID: 25588 RVA: 0x000C7634 File Offset: 0x000C5834
		private void UpdateBodyInfos()
		{
			this._bodieViews[AxieDebugPopup.BodyInfoType.Class].TextValue.text = this.GetBodyClassStr(this._geneInfos.bodyClass);
			this._bodieViews[AxieDebugPopup.BodyInfoType.Shape].TextValue.text = this.GetBodyShapeStr(this._geneInfos.bodyShape);
			this._bodieViews[AxieDebugPopup.BodyInfoType.Contribution].TextValue.text = this.GetBodyContributionStr(this._geneInfos.bodyContribution);
			this._bodieViews[AxieDebugPopup.BodyInfoType.Skin].TextValue.text = this.GetBodySkinStr(this._geneInfos.bodySkin);
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x000C76E0 File Offset: 0x000C58E0
		private void UpdatePartInfos()
		{
			foreach (KeyValuePair<PartType, AxieDebugPopup.PartView> keyValuePair in this._partViews)
			{
				PartType partType;
				AxieDebugPopup.PartView partView;
				keyValuePair.Deconstruct(out partType, out partView);
				int num = (int)partType;
				AxieDebugPopup.PartView partView2 = partView;
				int index = num;
				partView2.TextPart.text = this.GetPartStr(this._geneInfos.partIds[index]);
				partView2.TextSkin.text = this.GetPartSkinStr(this._geneInfos.partSkins[index]);
			}
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x000C7784 File Offset: 0x000C5984
		private void UpdateGeneText()
		{
			this._view.InputGenes.SetTextWithoutNotify(this._geneInfos.genes);
		}

		// Token: 0x060063F7 RID: 25591 RVA: 0x000C77A4 File Offset: 0x000C59A4
		private void ReloadSpine()
		{
			AxieData axieData = this._geneInfos.ToAxieData();
			if (axieData != null)
			{
				this._view.Spine.RenderAsync(axieData);
			}
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x000C77D4 File Offset: 0x000C59D4
		private void InitData()
		{
			new List<int>
			{
				0,
				1,
				2,
				3,
				4,
				5,
				16,
				17,
				18
			}.ForEach(delegate(int id)
			{
				this._bodyClasses[id] = this.GetBodyClassStr(id);
			});
			new List<int>
			{
				0,
				1,
				2,
				3
			}.ForEach(delegate(int id)
			{
				this._bodyContributions[id] = this.GetBodyContributionStr(id);
			});
			new List<int>
			{
				0,
				1,
				2,
				3
			}.ForEach(delegate(int id)
			{
				this._bodySkins[id] = this.GetBodySkinStr(id);
			});
			new List<int>
			{
				0,
				1,
				2,
				3,
				4,
				5,
				6,
				7,
				8,
				9,
				10,
				11,
				12,
				13
			}.ForEach(delegate(int id)
			{
				this._partSkins[id] = this.GetPartSkinStr(id);
			});
			new List<int>
			{
				0,
				1,
				2,
				3,
				256,
				257,
				384
			}.ForEach(delegate(int id)
			{
				this._bodyShapes[id] = this.GetBodyShapeStr(id);
			});
		}

		// Token: 0x060063F9 RID: 25593 RVA: 0x000C7970 File Offset: 0x000C5B70
		private string GetBodyClassStr(int value)
		{
			string text;
			switch (value)
			{
			case 0:
				text = "beast";
				break;
			case 1:
				text = "bug";
				break;
			case 2:
				text = "bird";
				break;
			case 3:
				text = "plant";
				break;
			case 4:
				text = "aquatic";
				break;
			case 5:
				text = "reptile";
				break;
			default:
				switch (value)
				{
				case 16:
					text = "mech";
					break;
				case 17:
					text = "dawn";
					break;
				case 18:
					text = "dusk";
					break;
				default:
					text = "unknown";
					break;
				}
				break;
			}
			string arg = text;
			return string.Format("{0}:{1}", value, arg);
		}

		// Token: 0x060063FA RID: 25594 RVA: 0x000C7A14 File Offset: 0x000C5C14
		private string GetBodySkinStr(int value)
		{
			string bodySkin = HttpConstants.Current.axieGeneMap.GetBodySkin(value);
			return string.Format("{0}:{1}", value, bodySkin.IsOk() ? bodySkin : "Normal");
		}

		// Token: 0x060063FB RID: 25595 RVA: 0x000C7A54 File Offset: 0x000C5C54
		private string GetBodyContributionStr(int value)
		{
			string bodyContribution = HttpConstants.Current.axieGeneMap.GetBodyContribution(value);
			return string.Format("{0}:{1}", value, bodyContribution.IsOk() ? bodyContribution : "Normal");
		}

		// Token: 0x060063FC RID: 25596 RVA: 0x000C7A94 File Offset: 0x000C5C94
		private string GetBodyShapeStr(int value)
		{
			string bodyShape = HttpConstants.Current.axieGeneMap.GetBodyShape(value);
			return string.Format("{0}:{1}", value, bodyShape.IsOk() ? bodyShape : "Normal");
		}

		// Token: 0x060063FD RID: 25597 RVA: 0x000C7AD4 File Offset: 0x000C5CD4
		private string GetPartStr(string partStageId)
		{
			CardInfo cardInfo = Locators.DataSystem.Get<CardInfos>(null).Get(partStageId);
			if (cardInfo == null)
			{
				return "error";
			}
			return partStageId + ":" + cardInfo.EngName();
		}

		// Token: 0x060063FE RID: 25598 RVA: 0x000C7B10 File Offset: 0x000C5D10
		private string GetPartSkinStr(int value)
		{
			string partSkin = HttpConstants.Current.axieGeneMap.GetPartSkin(value);
			return string.Format("{0}:{1}", value, partSkin.IsOk() ? partSkin : "Normal");
		}

		// Token: 0x060063FF RID: 25599 RVA: 0x000C7B50 File Offset: 0x000C5D50
		private void RandomGeneInfos()
		{
			this._geneInfos.bodyClass = this.RandomIn<int>(this._bodyClasses.Keys);
			this._geneInfos.bodyContribution = this.RandomIn<int>(this._bodyContributions.Keys);
			this._geneInfos.bodyShape = this.RandomIn<int>(this._bodyShapes.Keys);
			this._geneInfos.bodySkin = this.RandomIn<int>(this._bodySkins.Keys);
			this._geneInfos.partIds.Clear();
			this._geneInfos.partSkins.Clear();
			DataFilter<CardInfo> dataFilter = new DataFilter<CardInfo>();
			dataFilter.EnsureRule<CardFilterByType>().isStarter = false;
			dataFilter.SetItems(Locators.DataSystem.Get<CardInfos>(null).Items, true);
			for (int i = 0; i < 6; i++)
			{
				dataFilter.GetRuleAndModify<CardFilterByPartType>().partType = (PartType)i;
				dataFilter.Apply();
				this._geneInfos.partIds.Add(this.RandomIn<CardInfo>(dataFilter.FilteredItems).Id);
				this._geneInfos.partSkins.Add(this.RandomIn<int>(this._partSkins.Keys));
			}
			this._geneInfos.UpdateGene();
		}

		// Token: 0x06006400 RID: 25600 RVA: 0x000C7C82 File Offset: 0x000C5E82
		private T RandomIn<T>(IEnumerable<T> list)
		{
			return list.ElementAt(UnityEngine.Random.Range(0, list.Count<T>()));
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06006401 RID: 25601 RVA: 0x000C7C98 File Offset: 0x000C5E98
		public AxieDebugPopup.LinkerView View
		{
			get
			{
				AxieDebugPopup.LinkerView result;
				if ((result = this._view) == null)
				{
					result = (this._view = new AxieDebugPopup.LinkerView(this._linker));
				}
				return result;
			}
		}

		// Token: 0x06006402 RID: 25602 RVA: 0x000C7CC4 File Offset: 0x000C5EC4
		private void InitUI()
		{
			this._view = new AxieDebugPopup.LinkerView(this._linker);
			this._picker = new AxieDebugPopup.SimplePicker(this._view.Picker);
			this._bodieViews = new Dictionary<AxieDebugPopup.BodyInfoType, AxieDebugPopup.BodyView>();
			using (IEnumerator enumerator = Enum.GetValues(typeof(AxieDebugPopup.BodyInfoType)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AxieDebugPopup.BodyInfoType infoType = (AxieDebugPopup.BodyInfoType)enumerator.Current;
					AxieDebugPopup.BodyView bodyView = new AxieDebugPopup.BodyView(this._view.CompBody);
					bodyView.TextTitle.text = infoType.ToString();
					bodyView.Button.AddClickListener(delegate
					{
						this.OnBodyInfoClicked(infoType);
					});
					this._bodieViews[infoType] = bodyView;
				}
			}
			this._partViews = new Dictionary<PartType, AxieDebugPopup.PartView>();
			using (IEnumerator enumerator = Enum.GetValues(typeof(PartType)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PartType partType = (PartType)enumerator.Current;
					if (partType != PartType.None)
					{
						AxieDebugPopup.PartView partView = new AxieDebugPopup.PartView(this._view.CompPart);
						partView.TextTitle.text = partType.ToString();
						partView.ButtonPart.AddClickListener(delegate
						{
							this.OnPartClicked(partType);
						});
						partView.ButtonSkin.AddClickListener(delegate
						{
							this.OnPartSkinClicked(partType);
						});
						this._partViews[partType] = partView;
					}
				}
			}
			this._view.CompBody.gameObject.SetActive(false);
			this._view.CompPart.gameObject.SetActive(false);
		}

		// Token: 0x040025EB RID: 9707
		private const string kBodyClassKey = "body-class";

		// Token: 0x040025EC RID: 9708
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040025ED RID: 9709
		private Dictionary<AxieDebugPopup.BodyInfoType, AxieDebugPopup.BodyView> _bodieViews;

		// Token: 0x040025EE RID: 9710
		private Dictionary<PartType, AxieDebugPopup.PartView> _partViews;

		// Token: 0x040025EF RID: 9711
		private AxieDebugPopup.SimplePicker _picker;

		// Token: 0x040025F0 RID: 9712
		private Dictionary<int, string> _bodyClasses = new Dictionary<int, string>();

		// Token: 0x040025F1 RID: 9713
		private Dictionary<int, string> _bodyContributions = new Dictionary<int, string>();

		// Token: 0x040025F2 RID: 9714
		private Dictionary<int, string> _bodySkins = new Dictionary<int, string>();

		// Token: 0x040025F3 RID: 9715
		private Dictionary<int, string> _bodyShapes = new Dictionary<int, string>();

		// Token: 0x040025F4 RID: 9716
		private Dictionary<int, string> _partSkins = new Dictionary<int, string>();

		// Token: 0x040025F5 RID: 9717
		private AxieDebugPopup.AxieGeneInfo _geneInfos = new AxieDebugPopup.AxieGeneInfo();

		// Token: 0x040025F6 RID: 9718
		private AxieDebugPopup.LinkerView _view;

		// Token: 0x02000A0D RID: 2573
		private enum BodyInfoType
		{
			// Token: 0x040025F8 RID: 9720
			Class,
			// Token: 0x040025F9 RID: 9721
			Shape,
			// Token: 0x040025FA RID: 9722
			Skin,
			// Token: 0x040025FB RID: 9723
			Contribution
		}

		// Token: 0x02000A0E RID: 2574
		public class AxieGeneInfo
		{
			// Token: 0x06006409 RID: 25609 RVA: 0x000C7F98 File Offset: 0x000C6198
			public void SetGenes(string g)
			{
				BigInteger bigInteger;
				if (!BigInteger.TryParse(g.Replace("0x", string.Empty), NumberStyles.HexNumber, null, out bigInteger))
				{
					throw new Exception();
				}
				ValueTuple<AxieBodyStructure, List<Part>> valueTuple = BaseAxieData.ParseGenes(AxieType.ronin, g);
				AxieBodyStructure item = valueTuple.Item1;
				List<Part> item2 = valueTuple.Item2;
				if (item2.Any((Part part) => part.value % 2 == 1))
				{
					throw new Exception();
				}
				this.genes = g;
				this.bodyClass = this.CharacterClassToValue(item.@class.ToString().ToLower());
				this.bodyContribution = item.contribution;
				this.bodyShape = item.body[0];
				this.bodySkin = item.bodySkin;
				this.partIds.Clear();
				this.partSkins.Clear();
				foreach (Part part2 in item2)
				{
					this.partIds.Add(part2.abilityStageId);
					this.partSkins.Add(part2.skin);
				}
			}

			// Token: 0x0600640A RID: 25610 RVA: 0x000C80D4 File Offset: 0x000C62D4
			public AxieData ToAxieData()
			{
				return new AxieData
				{
					axieType = AxieType.ronin,
					genes = this.genes
				};
			}

			// Token: 0x0600640B RID: 25611 RVA: 0x000C80F0 File Offset: 0x000C62F0
			public void UpdateGene()
			{
				this.genes = string.Empty;
				this.genes += Convert.ToString(this.bodyClass, 2).PadLeft(5, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(42, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(3, '0');
				this.genes += Convert.ToString(this.bodyContribution, 2).PadLeft(5, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(1, '0');
				this.genes += Convert.ToString(this.bodySkin, 2).PadLeft(9, '0');
				this.genes += Convert.ToString(this.bodyShape, 2).PadLeft(9, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(9, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(9, '0');
				this.genes += Convert.ToString(3, 2).PadLeft(6, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(6, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(6, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(6, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(6, '0');
				this.genes += Convert.ToString(0, 2).PadLeft(6, '0');
				for (int j = 0; j < 6; j++)
				{
					string[] array = this.partIds[j].Split('-', StringSplitOptions.None);
					string className = array[0];
					int value;
					int.TryParse(array[2], out value);
					int num;
					int.TryParse(array[3], out num);
					this.genes += Convert.ToString(0, 2).PadLeft(12, '0');
					this.genes += Convert.ToString(num - 1, 2).PadLeft(3, '0');
					this.genes += Convert.ToString(0, 2).PadLeft(1, '0');
					this.genes += Convert.ToString(this.partSkins[j], 2).PadLeft(9, '0');
					this.genes += Convert.ToString(this.CharacterClassToValue(className), 2).PadLeft(5, '0');
					this.genes += Convert.ToString(value, 2).PadLeft(8, '0');
					this.genes += Convert.ToString(this.CharacterClassToValue(className), 2).PadLeft(5, '0');
					this.genes += Convert.ToString(value, 2).PadLeft(8, '0');
					this.genes += Convert.ToString(this.CharacterClassToValue(className), 2).PadLeft(5, '0');
					this.genes += Convert.ToString(value, 2).PadLeft(8, '0');
				}
				this.genes = "0x" + string.Join("", from i in Enumerable.Range(0, this.genes.Length / 8)
				select Convert.ToByte(this.genes.Substring(i * 8, 8), 2).ToString("X2"));
			}

			// Token: 0x0600640C RID: 25612 RVA: 0x000C84E0 File Offset: 0x000C66E0
			private int CharacterClassToValue(string className)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(className);
				if (num <= 2161736940U)
				{
					if (num <= 1049989303U)
					{
						if (num != 478951412U)
						{
							if (num == 1049989303U)
							{
								if (className == "aquatic")
								{
									return 4;
								}
							}
						}
						else if (className == "reptile")
						{
							return 5;
						}
					}
					else if (num != 1943375221U)
					{
						if (num == 2161736940U)
						{
							if (className == "mech")
							{
								return 16;
							}
						}
					}
					else if (className == "bug")
					{
						return 1;
					}
				}
				else if (num <= 3150636434U)
				{
					if (num != 2540775602U)
					{
						if (num == 3150636434U)
						{
							if (className == "plant")
							{
								return 3;
							}
						}
					}
					else if (className == "bird")
					{
						return 2;
					}
				}
				else if (num != 3674953320U)
				{
					if (num != 3767245148U)
					{
						if (num == 4218374183U)
						{
							if (className == "dawn")
							{
								return 17;
							}
						}
					}
					else if (className == "beast")
					{
						return 0;
					}
				}
				else if (className == "dusk")
				{
					return 18;
				}
				return 0;
			}

			// Token: 0x040025FC RID: 9724
			public string genes;

			// Token: 0x040025FD RID: 9725
			public int bodyClass;

			// Token: 0x040025FE RID: 9726
			public int bodyContribution;

			// Token: 0x040025FF RID: 9727
			public int bodyShape;

			// Token: 0x04002600 RID: 9728
			public int bodySkin;

			// Token: 0x04002601 RID: 9729
			public List<string> partIds = new List<string>();

			// Token: 0x04002602 RID: 9730
			public List<int> partSkins = new List<int>();
		}

		// Token: 0x02000A10 RID: 2576
		public class CheatAxieResponse
		{
			// Token: 0x04002605 RID: 9733
			public List<AxieData> axies;
		}

		// Token: 0x02000A11 RID: 2577
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06006413 RID: 25619 RVA: 0x000C8698 File Offset: 0x000C6898
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700113D RID: 4413
			// (get) Token: 0x06006414 RID: 25620 RVA: 0x000C86A7 File Offset: 0x000C68A7
			public Button BtnClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x1700113E RID: 4414
			// (get) Token: 0x06006415 RID: 25621 RVA: 0x000C86B5 File Offset: 0x000C68B5
			public SpineRenderer Spine
			{
				get
				{
					return this._linker.UnsafeGet<SpineRenderer>(1);
				}
			}

			// Token: 0x1700113F RID: 4415
			// (get) Token: 0x06006416 RID: 25622 RVA: 0x000C86C3 File Offset: 0x000C68C3
			public TMP_InputField InputGenes
			{
				get
				{
					return this._linker.UnsafeGet<TMP_InputField>(2);
				}
			}

			// Token: 0x17001140 RID: 4416
			// (get) Token: 0x06006417 RID: 25623 RVA: 0x000C86D1 File Offset: 0x000C68D1
			public TMP_InputField InputAxieId
			{
				get
				{
					return this._linker.UnsafeGet<TMP_InputField>(3);
				}
			}

			// Token: 0x17001141 RID: 4417
			// (get) Token: 0x06006418 RID: 25624 RVA: 0x000C86DF File Offset: 0x000C68DF
			public ComponentLinker CompBody
			{
				get
				{
					return this._linker.UnsafeGet<ComponentLinker>(4);
				}
			}

			// Token: 0x17001142 RID: 4418
			// (get) Token: 0x06006419 RID: 25625 RVA: 0x000C86ED File Offset: 0x000C68ED
			public ComponentLinker CompPart
			{
				get
				{
					return this._linker.UnsafeGet<ComponentLinker>(5);
				}
			}

			// Token: 0x17001143 RID: 4419
			// (get) Token: 0x0600641A RID: 25626 RVA: 0x000C86FB File Offset: 0x000C68FB
			public Button BtnCreateAxie
			{
				get
				{
					return this._linker.UnsafeGet<Button>(6);
				}
			}

			// Token: 0x17001144 RID: 4420
			// (get) Token: 0x0600641B RID: 25627 RVA: 0x000C8709 File Offset: 0x000C6909
			public Button BtnRandom
			{
				get
				{
					return this._linker.UnsafeGet<Button>(7);
				}
			}

			// Token: 0x17001145 RID: 4421
			// (get) Token: 0x0600641C RID: 25628 RVA: 0x000C8717 File Offset: 0x000C6917
			public ComponentLinker Picker
			{
				get
				{
					return this._linker.UnsafeGet<ComponentLinker>(8);
				}
			}

			// Token: 0x17001146 RID: 4422
			// (get) Token: 0x0600641D RID: 25629 RVA: 0x000C8725 File Offset: 0x000C6925
			public Button BtnViewAxieInfo
			{
				get
				{
					return this._linker.UnsafeGet<Button>(9);
				}
			}

			// Token: 0x04002606 RID: 9734
			private ComponentLinker _linker;
		}

		// Token: 0x02000A12 RID: 2578
		private class PartView
		{
			// Token: 0x0600641E RID: 25630 RVA: 0x000C8734 File Offset: 0x000C6934
			public PartView(ComponentLinker linker)
			{
				this._linker = UnityEngine.Object.Instantiate<ComponentLinker>(linker, linker.transform.parent);
			}

			// Token: 0x17001147 RID: 4423
			// (get) Token: 0x0600641F RID: 25631 RVA: 0x000C8753 File Offset: 0x000C6953
			public TextMeshProUGUI TextTitle
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x17001148 RID: 4424
			// (get) Token: 0x06006420 RID: 25632 RVA: 0x000C8761 File Offset: 0x000C6961
			public Button ButtonPart
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x17001149 RID: 4425
			// (get) Token: 0x06006421 RID: 25633 RVA: 0x000C876F File Offset: 0x000C696F
			public TextMeshProUGUI TextPart
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x1700114A RID: 4426
			// (get) Token: 0x06006422 RID: 25634 RVA: 0x000C877D File Offset: 0x000C697D
			public Button ButtonSkin
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x1700114B RID: 4427
			// (get) Token: 0x06006423 RID: 25635 RVA: 0x000C878B File Offset: 0x000C698B
			public TextMeshProUGUI TextSkin
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(4);
				}
			}

			// Token: 0x04002607 RID: 9735
			private ComponentLinker _linker;
		}

		// Token: 0x02000A13 RID: 2579
		private class BodyView
		{
			// Token: 0x06006424 RID: 25636 RVA: 0x000C8799 File Offset: 0x000C6999
			public BodyView(ComponentLinker linker)
			{
				this._linker = UnityEngine.Object.Instantiate<ComponentLinker>(linker, linker.transform.parent);
			}

			// Token: 0x1700114C RID: 4428
			// (get) Token: 0x06006425 RID: 25637 RVA: 0x000C87B8 File Offset: 0x000C69B8
			public TextMeshProUGUI TextTitle
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x1700114D RID: 4429
			// (get) Token: 0x06006426 RID: 25638 RVA: 0x000C87C6 File Offset: 0x000C69C6
			public Button Button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x1700114E RID: 4430
			// (get) Token: 0x06006427 RID: 25639 RVA: 0x000C87D4 File Offset: 0x000C69D4
			public TextMeshProUGUI TextValue
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x04002608 RID: 9736
			private ComponentLinker _linker;
		}

		// Token: 0x02000A14 RID: 2580
		private class SimplePicker
		{
			// Token: 0x1700114F RID: 4431
			// (get) Token: 0x06006428 RID: 25640 RVA: 0x000C87E2 File Offset: 0x000C69E2
			public RectTransform TfRoot
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x17001150 RID: 4432
			// (get) Token: 0x06006429 RID: 25641 RVA: 0x000C87F0 File Offset: 0x000C69F0
			public ScrollView ScrollView
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(1);
				}
			}

			// Token: 0x0600642A RID: 25642 RVA: 0x000C8800 File Offset: 0x000C6A00
			public SimplePicker(ComponentLinker linker)
			{
				this._linker = linker;
				this.TfRoot.gameObject.SetActive(false);
				this.ScrollView.FuncItemType = ((int _) => "cell");
				this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
				this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			}

			// Token: 0x0600642B RID: 25643 RVA: 0x000C8884 File Offset: 0x000C6A84
			public Task<int> Show(Dictionary<int, string> items)
			{
				AxieDebugPopup.SimplePicker.<Show>d__7 <Show>d__;
				<Show>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
				<Show>d__.<>4__this = this;
				<Show>d__.items = items;
				<Show>d__.<>1__state = -1;
				<Show>d__.<>t__builder.Start<AxieDebugPopup.SimplePicker.<Show>d__7>(ref <Show>d__);
				return <Show>d__.<>t__builder.Task;
			}

			// Token: 0x0600642C RID: 25644 RVA: 0x000C88D0 File Offset: 0x000C6AD0
			private void OnItemDisplayed(ScrollViewItem viewItem)
			{
				TMP_Text componentInChildren = viewItem.GetComponentInChildren<TMP_Text>();
				IList<ValueTuple<int, string>> list = (IList<ValueTuple<int, string>>)this.ScrollView.DataSource;
				componentInChildren.text = list[viewItem.Index].Item2;
			}

			// Token: 0x0600642D RID: 25645 RVA: 0x000C890C File Offset: 0x000C6B0C
			private void OnItemSelected(ScrollViewItem viewItem)
			{
				IList<ValueTuple<int, string>> list = (IList<ValueTuple<int, string>>)this.ScrollView.DataSource;
				this._selectedIndex = list[viewItem.Index].Item1;
			}

			// Token: 0x04002609 RID: 9737
			private ComponentLinker _linker;

			// Token: 0x0400260A RID: 9738
			private int _selectedIndex;
		}
	}
}
