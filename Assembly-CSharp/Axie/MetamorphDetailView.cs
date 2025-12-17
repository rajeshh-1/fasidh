using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CEA RID: 3306
	public class MetamorphDetailView : BaseUIView
	{
		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x0600735F RID: 29535 RVA: 0x000FE0E2 File Offset: 0x000FC2E2
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06007360 RID: 29536 RVA: 0x000FE0F0 File Offset: 0x000FC2F0
		public Button BtnGuide
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x06007361 RID: 29537 RVA: 0x000FE0FE File Offset: 0x000FC2FE
		public ComponentLinker AxieInfo
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(2);
			}
		}

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06007362 RID: 29538 RVA: 0x000FE10C File Offset: 0x000FC30C
		public ComponentLinker CardDetail
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(3);
			}
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06007363 RID: 29539 RVA: 0x000FE11A File Offset: 0x000FC31A
		public ComponentLinker ClassDetail
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(4);
			}
		}

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06007364 RID: 29540 RVA: 0x000FE128 File Offset: 0x000FC328
		public ComponentLinker MorphDetail
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(5);
			}
		}

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06007365 RID: 29541 RVA: 0x000FE136 File Offset: 0x000FC336
		public MonoBehaviourPool PoolBankroll
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(6);
			}
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06007366 RID: 29542 RVA: 0x000FE144 File Offset: 0x000FC344
		public MonoBehaviourPool PoolBankroll2
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(7);
			}
		}

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06007367 RID: 29543 RVA: 0x000FE152 File Offset: 0x000FC352
		public MonoBehaviourPool PoolPart
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(8);
			}
		}

		// Token: 0x06007368 RID: 29544 RVA: 0x000FE160 File Offset: 0x000FC360
		private void InitIfNeeded()
		{
			if (this._isInitialzied)
			{
				return;
			}
			this._isInitialzied = true;
			this._bankrollSubView = new MetamorphDetailView.BankrollSubView(this.PoolBankroll, this.PoolBankroll2, this._model);
			this._partSubView = new MetamorphDetailView.PartSubView(this.PoolPart, this._model);
			this._axieInfoSubView = new MetamorphDetailView.AxieInfoSubView(this.AxieInfo, this._model);
			this._cardSubView = new MetamorphDetailView.CardSubView(this.CardDetail, this._model);
			this._classSubView = new MetamorphDetailView.ClassSubView(this.ClassDetail, this._model);
			this._morphSubView = new MetamorphDetailView.MorphSubView(this.MorphDetail, this._model);
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnGuide.AddClickListener(new UnityAction(this.OnGuideClicked));
			MetamorphDetailView.PartSubView partSubView = this._partSubView;
			partSubView.OnPartChanged = (Action)Delegate.Combine(partSubView.OnPartChanged, new Action(this.OnPartClicked));
			MetamorphDetailView.CardSubView cardSubView = this._cardSubView;
			cardSubView.OnMagicCardChange = (Action)Delegate.Combine(cardSubView.OnMagicCardChange, new Action(this.OnMagicCardSelected));
			MetamorphDetailView.ClassSubView classSubView = this._classSubView;
			classSubView.OnMagicClassChange = (Action)Delegate.Combine(classSubView.OnMagicClassChange, new Action(this.OnMagicClassSelected));
			this._axieInfoSubView.BtnChange.AddClickListener(new UnityAction(this.OnChangeAxieClicked));
			this._axieInfoSubView.BtnClass.AddClickListener(new UnityAction(this.OnMorphClassClicked));
			this._morphSubView.BtnMorph.AddClickListener(new UnityAction(this.OnMorphClickedAsync));
			if (HttpConstants.Current.metamorph.enableHomeButton && !ClientData.CommonData.hasViewedMorphedDetail)
			{
				ClientData.CommonData.hasViewedMorphedDetail = true;
				ClientData.Save(null);
			}
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChange));
		}

		// Token: 0x06007369 RID: 29545 RVA: 0x000FE343 File Offset: 0x000FC543
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChange));
		}

		// Token: 0x0600736A RID: 29546 RVA: 0x000FE360 File Offset: 0x000FC560
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.InitIfNeeded();
			MetamorphDetailView.ViewData viewData = (MetamorphDetailView.ViewData)initData;
			this._model.Setup(viewData.axieData);
			this._model.SwitchToPartData();
			this.ReloadUI();
		}

		// Token: 0x0600736B RID: 29547 RVA: 0x000FE3A4 File Offset: 0x000FC5A4
		private void ReloadUI()
		{
			this._axieInfoSubView.Refresh();
			this._cardSubView.Refresh();
			this._classSubView.Refresh();
			this._partSubView.Refresh();
			this._morphSubView.Refresh();
			this._bankrollSubView.Refresh();
		}

		// Token: 0x0600736C RID: 29548 RVA: 0x000FE3F4 File Offset: 0x000FC5F4
		private void OnPartClicked()
		{
			this._model.SwitchToPartData();
			this._axieInfoSubView.RefreshClassSelection();
			this._partSubView.RefreshSelection();
			this._classSubView.Refresh();
			this._cardSubView.Refresh();
			this._morphSubView.Refresh();
			this._bankrollSubView.Refresh();
		}

		// Token: 0x0600736D RID: 29549 RVA: 0x000FE450 File Offset: 0x000FC650
		private void OnMorphClassClicked()
		{
			if (!this._model.BodyData.CanMorph)
			{
				return;
			}
			this._model.SwitchToBodyData();
			this._axieInfoSubView.RefreshClassSelection();
			this._partSubView.RefreshSelection();
			this._morphSubView.Refresh();
			this._classSubView.Refresh();
			this._cardSubView.Refresh();
			this._bankrollSubView.Refresh();
		}

		// Token: 0x0600736E RID: 29550 RVA: 0x000FE4BD File Offset: 0x000FC6BD
		private void OnMagicCardSelected()
		{
			this._morphSubView.Refresh();
			this._cardSubView.Refresh();
			this._classSubView.Refresh();
			this._bankrollSubView.Refresh();
		}

		// Token: 0x0600736F RID: 29551 RVA: 0x000FE4BD File Offset: 0x000FC6BD
		private void OnMagicClassSelected()
		{
			this._morphSubView.Refresh();
			this._cardSubView.Refresh();
			this._classSubView.Refresh();
			this._bankrollSubView.Refresh();
		}

		// Token: 0x06007370 RID: 29552 RVA: 0x000FE4EC File Offset: 0x000FC6EC
		private void OnMorphClickedAsync()
		{
			MetamorphDetailView.<OnMorphClickedAsync>d__40 <OnMorphClickedAsync>d__;
			<OnMorphClickedAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnMorphClickedAsync>d__.<>4__this = this;
			<OnMorphClickedAsync>d__.<>1__state = -1;
			<OnMorphClickedAsync>d__.<>t__builder.Start<MetamorphDetailView.<OnMorphClickedAsync>d__40>(ref <OnMorphClickedAsync>d__);
		}

		// Token: 0x06007371 RID: 29553 RVA: 0x000FE524 File Offset: 0x000FC724
		private bool CheckEnoughMaterials()
		{
			if (this._model.MorphData.HasEnoughMaterials)
			{
				return true;
			}
			MetamorphConfig metamorph = HttpConstants.Current.metamorph;
			List<ItemQuantity> toItems;
			if (metamorph.showMaterialConversion && this._model.MorphData.HasEnoughConvertBox(out toItems))
			{
				UnitySingleton<UIManager>.instance.Show("MaterialConversionPopup", LayerType.Popup, ViewTransitionType.Active, null, new MaterialConversionPopup.ViewData
				{
					boxId = metamorph.materialConvertBoxId,
					toItems = toItems
				}, LayerQueueType.Normal, "", 0.8f, false, null);
			}
			else
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.SafeGet("metamorph_confirmation", null, null), I2L.SafeGet("metamorph_nec_material", null, null), I2L.SafeGet("metamorph_go_to_shop", null, null), true, delegate()
				{
					Main.GoToFeaturePath(HttpConstants.Current.metamorph.openMaterialShopPath);
				}, true);
			}
			return false;
		}

		// Token: 0x06007372 RID: 29554 RVA: 0x000FE5F8 File Offset: 0x000FC7F8
		private bool CheckEnoughCurrency()
		{
			if (this._model.MorphData.HasEnoughCurrencies)
			{
				return true;
			}
			string shopPath = HttpConstants.Current.metamorph.openSLPShopPath;
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.SafeGet("metamorph_confirmation", null, null), I2L.SafeGet("metamorph_nec_slp", null, null), shopPath.IsOk() ? I2L.SafeGet("metamorph_purchase_slp", null, null) : I2L.ok, true, delegate()
			{
				if (shopPath.IsOk())
				{
					Application.OpenURL(shopPath);
				}
			}, true);
			return false;
		}

		// Token: 0x06007373 RID: 29555 RVA: 0x000FE688 File Offset: 0x000FC888
		private void RequestMorphAsync()
		{
			MetamorphDetailView.<RequestMorphAsync>d__43 <RequestMorphAsync>d__;
			<RequestMorphAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RequestMorphAsync>d__.<>4__this = this;
			<RequestMorphAsync>d__.<>1__state = -1;
			<RequestMorphAsync>d__.<>t__builder.Start<MetamorphDetailView.<RequestMorphAsync>d__43>(ref <RequestMorphAsync>d__);
		}

		// Token: 0x06007374 RID: 29556 RVA: 0x000FE6C0 File Offset: 0x000FC8C0
		private void OnChangeAxieClicked()
		{
			DataFilter<AxieData> dataFilter = new DataFilter<AxieData>();
			dataFilter.EnsureRule<AxieFilterByCollectible>();
			dataFilter.EnsureRule<AxieFilterByIgnoreList>().ignoreIds.Add(this._model.Axie.id);
			UnitySingleton<UIManager>.instance.Show("Metamorph/MetamorphAxiePicker", LayerType.Popup, ViewTransitionType.Active, null, new MetamorphAxiePickerPopup.ViewData
			{
				filter = dataFilter,
				onSelectAxie = delegate(AxieData axieData)
				{
					this._model.Setup(axieData);
					this._model.SwitchToPartData();
					this.ReloadUI();
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007375 RID: 29557 RVA: 0x000FE738 File Offset: 0x000FC938
		private void OnGuideClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Morph", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007376 RID: 29558 RVA: 0x000FE765 File Offset: 0x000FC965
		private void OnUserItemsChange(UserItemsData _, UserItemsData __)
		{
			this._morphSubView.Refresh();
			this._bankrollSubView.Refresh();
		}

		// Token: 0x04003080 RID: 12416
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003081 RID: 12417
		private bool _isInitialzied;

		// Token: 0x04003082 RID: 12418
		private MetamorphDetailView.Model _model = new MetamorphDetailView.Model();

		// Token: 0x04003083 RID: 12419
		private MetamorphDetailView.BankrollSubView _bankrollSubView;

		// Token: 0x04003084 RID: 12420
		private MetamorphDetailView.PartSubView _partSubView;

		// Token: 0x04003085 RID: 12421
		private MetamorphDetailView.AxieInfoSubView _axieInfoSubView;

		// Token: 0x04003086 RID: 12422
		private MetamorphDetailView.CardSubView _cardSubView;

		// Token: 0x04003087 RID: 12423
		private MetamorphDetailView.ClassSubView _classSubView;

		// Token: 0x04003088 RID: 12424
		private MetamorphDetailView.MorphSubView _morphSubView;

		// Token: 0x02000CEB RID: 3307
		public class Model
		{
			// Token: 0x170013AE RID: 5038
			// (get) Token: 0x06007379 RID: 29561 RVA: 0x000FE7AF File Offset: 0x000FC9AF
			public MetamorphDetailView.MorphBodyData BodyData { get; } = new MetamorphDetailView.MorphBodyData();

			// Token: 0x170013AF RID: 5039
			// (get) Token: 0x0600737A RID: 29562 RVA: 0x000FE7B7 File Offset: 0x000FC9B7
			public MetamorphDetailView.MorphPartData PartData { get; } = new MetamorphDetailView.MorphPartData();

			// Token: 0x170013B0 RID: 5040
			// (get) Token: 0x0600737B RID: 29563 RVA: 0x000FE7BF File Offset: 0x000FC9BF
			// (set) Token: 0x0600737C RID: 29564 RVA: 0x000FE7C7 File Offset: 0x000FC9C7
			public MetamorphDetailView.IMorphData MorphData { get; private set; }

			// Token: 0x170013B1 RID: 5041
			// (get) Token: 0x0600737D RID: 29565 RVA: 0x000FE7D0 File Offset: 0x000FC9D0
			public AxieData Axie
			{
				get
				{
					return this.MorphData.Axie;
				}
			}

			// Token: 0x170013B2 RID: 5042
			// (get) Token: 0x0600737E RID: 29566 RVA: 0x000FE7DD File Offset: 0x000FC9DD
			// (set) Token: 0x0600737F RID: 29567 RVA: 0x000FE7E5 File Offset: 0x000FC9E5
			public bool UseTicket { get; set; }

			// Token: 0x06007380 RID: 29568 RVA: 0x000FE7EE File Offset: 0x000FC9EE
			public void SwitchToBodyData()
			{
				this.MorphData = this.BodyData;
			}

			// Token: 0x06007381 RID: 29569 RVA: 0x000FE7FC File Offset: 0x000FC9FC
			public void SwitchToPartData()
			{
				this.MorphData = this.PartData;
			}

			// Token: 0x06007382 RID: 29570 RVA: 0x000FE80A File Offset: 0x000FCA0A
			public void Setup(AxieData axieData)
			{
				this.BodyData.Refresh(axieData);
				this.PartData.Refresh(axieData);
			}

			// Token: 0x06007383 RID: 29571 RVA: 0x000FE824 File Offset: 0x000FCA24
			public Task<ValueTuple<GameAPIService.MorphPartResponse, RequestError>> RequestMorphPartAsync()
			{
				MetamorphDetailView.Model.<RequestMorphPartAsync>d__19 <RequestMorphPartAsync>d__;
				<RequestMorphPartAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<GameAPIService.MorphPartResponse, RequestError>>.Create();
				<RequestMorphPartAsync>d__.<>4__this = this;
				<RequestMorphPartAsync>d__.<>1__state = -1;
				<RequestMorphPartAsync>d__.<>t__builder.Start<MetamorphDetailView.Model.<RequestMorphPartAsync>d__19>(ref <RequestMorphPartAsync>d__);
				return <RequestMorphPartAsync>d__.<>t__builder.Task;
			}

			// Token: 0x06007384 RID: 29572 RVA: 0x000FE868 File Offset: 0x000FCA68
			public Task<ValueTuple<GameAPIService.MorphBodyResponse, RequestError>> RequestMorhBodyAsync()
			{
				MetamorphDetailView.Model.<RequestMorhBodyAsync>d__20 <RequestMorhBodyAsync>d__;
				<RequestMorhBodyAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<GameAPIService.MorphBodyResponse, RequestError>>.Create();
				<RequestMorhBodyAsync>d__.<>4__this = this;
				<RequestMorhBodyAsync>d__.<>1__state = -1;
				<RequestMorhBodyAsync>d__.<>t__builder.Start<MetamorphDetailView.Model.<RequestMorhBodyAsync>d__20>(ref <RequestMorhBodyAsync>d__);
				return <RequestMorhBodyAsync>d__.<>t__builder.Task;
			}

			// Token: 0x06007385 RID: 29573 RVA: 0x000FE8AC File Offset: 0x000FCAAC
			public Task RequestMorphPermission()
			{
				MetamorphDetailView.Model.<RequestMorphPermission>d__21 <RequestMorphPermission>d__;
				<RequestMorphPermission>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<RequestMorphPermission>d__.<>4__this = this;
				<RequestMorphPermission>d__.<>1__state = -1;
				<RequestMorphPermission>d__.<>t__builder.Start<MetamorphDetailView.Model.<RequestMorphPermission>d__21>(ref <RequestMorphPermission>d__);
				return <RequestMorphPermission>d__.<>t__builder.Task;
			}
		}

		// Token: 0x02000CEF RID: 3311
		public interface IMorphData
		{
			// Token: 0x170013B3 RID: 5043
			// (get) Token: 0x0600738D RID: 29581
			AxieData Axie { get; }

			// Token: 0x170013B4 RID: 5044
			// (get) Token: 0x0600738E RID: 29582
			Dictionary<string, int> RequiredMaterials { get; }

			// Token: 0x170013B5 RID: 5045
			// (get) Token: 0x0600738F RID: 29583
			Dictionary<string, int> RequiredCurrencies { get; }

			// Token: 0x170013B6 RID: 5046
			// (get) Token: 0x06007390 RID: 29584
			bool IsReverting { get; }

			// Token: 0x170013B7 RID: 5047
			// (get) Token: 0x06007391 RID: 29585
			bool HasEnoughMaterials { get; }

			// Token: 0x170013B8 RID: 5048
			// (get) Token: 0x06007392 RID: 29586
			bool HasEnoughCurrencies { get; }

			// Token: 0x170013B9 RID: 5049
			// (get) Token: 0x06007393 RID: 29587
			int Rate { get; }

			// Token: 0x170013BA RID: 5050
			// (get) Token: 0x06007394 RID: 29588
			int AssuranceRate { get; }

			// Token: 0x170013BB RID: 5051
			// (get) Token: 0x06007395 RID: 29589
			int SuccessRate { get; }

			// Token: 0x170013BC RID: 5052
			// (get) Token: 0x06007396 RID: 29590
			int RevertSuccessRate { get; }

			// Token: 0x170013BD RID: 5053
			// (get) Token: 0x06007397 RID: 29591
			int MaterialFailureRefundRate { get; }

			// Token: 0x170013BE RID: 5054
			// (get) Token: 0x06007398 RID: 29592
			string MorphTicket { get; }

			// Token: 0x170013BF RID: 5055
			// (get) Token: 0x06007399 RID: 29593
			bool HasMorphObject { get; }

			// Token: 0x0600739A RID: 29594
			void Refresh(AxieData axie);

			// Token: 0x0600739B RID: 29595
			void AddRate(int value);

			// Token: 0x0600739C RID: 29596
			bool HasEnoughConvertBox(out List<ItemQuantity> requiredItems);
		}

		// Token: 0x02000CF0 RID: 3312
		public class BaseMorphData
		{
			// Token: 0x170013C0 RID: 5056
			// (get) Token: 0x0600739D RID: 29597 RVA: 0x000FEEDE File Offset: 0x000FD0DE
			// (set) Token: 0x0600739E RID: 29598 RVA: 0x000FEEE6 File Offset: 0x000FD0E6
			public AxieData Axie { get; protected set; }

			// Token: 0x170013C1 RID: 5057
			// (get) Token: 0x0600739F RID: 29599 RVA: 0x000FEEEF File Offset: 0x000FD0EF
			// (set) Token: 0x060073A0 RID: 29600 RVA: 0x000FEEF7 File Offset: 0x000FD0F7
			public int Rate { get; protected set; }

			// Token: 0x170013C2 RID: 5058
			// (get) Token: 0x060073A1 RID: 29601 RVA: 0x000FEF00 File Offset: 0x000FD100
			public Dictionary<string, int> RequiredMaterials { get; } = new Dictionary<string, int>();

			// Token: 0x170013C3 RID: 5059
			// (get) Token: 0x060073A2 RID: 29602 RVA: 0x000FEF08 File Offset: 0x000FD108
			public Dictionary<string, int> RequiredCurrencies { get; } = new Dictionary<string, int>();

			// Token: 0x170013C4 RID: 5060
			// (get) Token: 0x060073A3 RID: 29603 RVA: 0x000FEF10 File Offset: 0x000FD110
			// (set) Token: 0x060073A4 RID: 29604 RVA: 0x000FEF18 File Offset: 0x000FD118
			public string MorphTicket { get; protected set; }

			// Token: 0x170013C5 RID: 5061
			// (get) Token: 0x060073A5 RID: 29605 RVA: 0x000FEF21 File Offset: 0x000FD121
			// (set) Token: 0x060073A6 RID: 29606 RVA: 0x000FEF29 File Offset: 0x000FD129
			public bool HasMorphObject { get; private set; }

			// Token: 0x170013C6 RID: 5062
			// (get) Token: 0x060073A7 RID: 29607 RVA: 0x000FEF32 File Offset: 0x000FD132
			public bool HasEnoughMaterials
			{
				get
				{
					return this.HasEnoughItems(this.RequiredMaterials);
				}
			}

			// Token: 0x170013C7 RID: 5063
			// (get) Token: 0x060073A8 RID: 29608 RVA: 0x000FEF40 File Offset: 0x000FD140
			public bool HasEnoughCurrencies
			{
				get
				{
					return this.HasEnoughItems(this.RequiredCurrencies);
				}
			}

			// Token: 0x060073A9 RID: 29609 RVA: 0x000FEF50 File Offset: 0x000FD150
			private bool HasEnoughItems(Dictionary<string, int> requiredItems)
			{
				UserItemsData userItems = GameServerAPI.UserItems;
				foreach (KeyValuePair<string, int> keyValuePair in requiredItems)
				{
					string text;
					int num;
					keyValuePair.Deconstruct(out text, out num);
					string id = text;
					int num2 = num;
					if (userItems.GetQuantity(id) < num2)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x060073AA RID: 29610 RVA: 0x000FEFC4 File Offset: 0x000FD1C4
			public bool HasEnoughConvertBox(out List<ItemQuantity> requiredItems)
			{
				UserItemsData userItems = GameServerAPI.UserItems;
				requiredItems = new List<ItemQuantity>();
				foreach (KeyValuePair<string, int> keyValuePair in this.RequiredMaterials)
				{
					string text;
					int num;
					keyValuePair.Deconstruct(out text, out num);
					string text2 = text;
					int num2 = num;
					UserItem userItem = userItems.SafeFind(text2);
					if (userItem.quantity < num2)
					{
						requiredItems.Add(new ItemQuantity
						{
							itemId = text2,
							quantity = num2 - userItem.quantity
						});
					}
				}
				string materialConvertBoxId = HttpConstants.Current.metamorph.materialConvertBoxId;
				int num3 = requiredItems.Sum((ItemQuantity item) => item.quantity);
				return userItems.SafeFind(materialConvertBoxId).quantity >= num3;
			}

			// Token: 0x060073AB RID: 29611 RVA: 0x000FF0B4 File Offset: 0x000FD2B4
			protected void AddItemPackTo(Dictionary<string, int> dict, string packId, int multiplier = 1)
			{
				foreach (ItemPackEntry itemPackEntry in Locators.DataSystem.Get<ItemPackInfos>(null).Get(packId).entries)
				{
					if (!dict.ContainsKey(itemPackEntry.itemId))
					{
						dict[itemPackEntry.itemId] = 0;
					}
					string itemId = itemPackEntry.itemId;
					dict[itemId] += itemPackEntry.minQuantity * multiplier;
				}
			}
		}

		// Token: 0x02000CF2 RID: 3314
		public class MorphBodyData : MetamorphDetailView.BaseMorphData, MetamorphDetailView.IMorphData
		{
			// Token: 0x170013C8 RID: 5064
			// (get) Token: 0x060073B0 RID: 29616 RVA: 0x000FF176 File Offset: 0x000FD376
			// (set) Token: 0x060073B1 RID: 29617 RVA: 0x000FF17E File Offset: 0x000FD37E
			public MetamorphBodyInfo BodyInfo { get; private set; }

			// Token: 0x170013C9 RID: 5065
			// (get) Token: 0x060073B2 RID: 29618 RVA: 0x000FF187 File Offset: 0x000FD387
			// (set) Token: 0x060073B3 RID: 29619 RVA: 0x000FF18F File Offset: 0x000FD38F
			public AxieClass OriginClass { get; private set; }

			// Token: 0x170013CA RID: 5066
			// (get) Token: 0x060073B4 RID: 29620 RVA: 0x000FF198 File Offset: 0x000FD398
			// (set) Token: 0x060073B5 RID: 29621 RVA: 0x000FF1A0 File Offset: 0x000FD3A0
			public AxieClass FromClass { get; private set; }

			// Token: 0x170013CB RID: 5067
			// (get) Token: 0x060073B6 RID: 29622 RVA: 0x000FF1A9 File Offset: 0x000FD3A9
			// (set) Token: 0x060073B7 RID: 29623 RVA: 0x000FF1B1 File Offset: 0x000FD3B1
			public AxieClass ToClass { get; private set; }

			// Token: 0x170013CC RID: 5068
			// (get) Token: 0x060073B8 RID: 29624 RVA: 0x000FF1BA File Offset: 0x000FD3BA
			public new bool HasMorphObject
			{
				get
				{
					return this.ToClass != AxieClass.None;
				}
			}

			// Token: 0x170013CD RID: 5069
			// (get) Token: 0x060073B9 RID: 29625 RVA: 0x000FF1C9 File Offset: 0x000FD3C9
			public List<AxieClass> CanMorphToClasses
			{
				get
				{
					return base.Axie.GetAvailableMorphBodyClasses();
				}
			}

			// Token: 0x170013CE RID: 5070
			// (get) Token: 0x060073BA RID: 29626 RVA: 0x000FF1D6 File Offset: 0x000FD3D6
			public bool IsReverting
			{
				get
				{
					return base.Axie.IsOriginalClass(this.ToClass);
				}
			}

			// Token: 0x170013CF RID: 5071
			// (get) Token: 0x060073BB RID: 29627 RVA: 0x000FF1E9 File Offset: 0x000FD3E9
			public int MaterialFailureRefundRate
			{
				get
				{
					MetamorphBodyInfo bodyInfo = this.BodyInfo;
					if (bodyInfo == null)
					{
						return 0;
					}
					return bodyInfo.materialFailureRefundRate;
				}
			}

			// Token: 0x170013D0 RID: 5072
			// (get) Token: 0x060073BC RID: 29628 RVA: 0x000FF1FC File Offset: 0x000FD3FC
			public int AssuranceRate
			{
				get
				{
					return base.Rate - this.SuccessRate;
				}
			}

			// Token: 0x170013D1 RID: 5073
			// (get) Token: 0x060073BD RID: 29629 RVA: 0x000FF20B File Offset: 0x000FD40B
			public int SuccessRate
			{
				get
				{
					MetamorphBodyInfo bodyInfo = this.BodyInfo;
					if (bodyInfo == null)
					{
						return 0;
					}
					return bodyInfo.successRate;
				}
			}

			// Token: 0x170013D2 RID: 5074
			// (get) Token: 0x060073BE RID: 29630 RVA: 0x000FF21E File Offset: 0x000FD41E
			public int RevertSuccessRate
			{
				get
				{
					MetamorphBodyInfo bodyInfo = this.BodyInfo;
					if (bodyInfo == null)
					{
						return 0;
					}
					return bodyInfo.revertSuccessRate;
				}
			}

			// Token: 0x170013D3 RID: 5075
			// (get) Token: 0x060073BF RID: 29631 RVA: 0x000FF231 File Offset: 0x000FD431
			public bool CanMorph
			{
				get
				{
					return base.Axie.CanMorphBody();
				}
			}

			// Token: 0x060073C0 RID: 29632 RVA: 0x000FF23E File Offset: 0x000FD43E
			public void Refresh(AxieData axie)
			{
				base.Axie = axie;
				this.OriginClass = base.Axie.originClass;
				this.FromClass = base.Axie.morphOrOriginClass;
				this.ToClass = AxieClass.None;
			}

			// Token: 0x060073C1 RID: 29633 RVA: 0x000FF274 File Offset: 0x000FD474
			public void SetTo(AxieClass to)
			{
				this.ToClass = to;
				this.BodyInfo = (this.IsReverting ? base.Axie.GetRevertBodyInfo() : base.Axie.GetMorphBodyInfo(this.ToClass));
				base.Rate = this.BodyInfo.successRate;
				this.CalculateCurrencies();
				this.CalculateMaterials();
			}

			// Token: 0x060073C2 RID: 29634 RVA: 0x000FF2D4 File Offset: 0x000FD4D4
			private void CalculateMaterials()
			{
				base.RequiredMaterials.Clear();
				if (this.ToClass == AxieClass.None || this.IsReverting || !this.CanMorph)
				{
					return;
				}
				MetamorphClassMaterialInfos metamorphClassMaterialInfos = Locators.DataSystem.Get<MetamorphClassMaterialInfos>(null);
				MetamorphClassMaterialInfo metamorphClassMaterialInfo = metamorphClassMaterialInfos.Get(this.FromClass);
				MetamorphClassMaterialInfo metamorphClassMaterialInfo2 = metamorphClassMaterialInfos.Get(this.ToClass);
				base.RequiredMaterials[metamorphClassMaterialInfo.ItemId] = 0;
				base.RequiredMaterials[metamorphClassMaterialInfo2.ItemId] = 0;
				Dictionary<string, int> requiredMaterials = base.RequiredMaterials;
				string itemId = metamorphClassMaterialInfo.ItemId;
				requiredMaterials[itemId] += this.BodyInfo.requiredMaterialBaseClass;
				requiredMaterials = base.RequiredMaterials;
				itemId = metamorphClassMaterialInfo2.ItemId;
				requiredMaterials[itemId] += this.BodyInfo.requiredMaterialMagicClass;
				base.MorphTicket = "";
				foreach (string text in this.BodyInfo.morphTickets)
				{
					if (GameServerAPI.UserItems.GetQuantity(text) > 0)
					{
						base.MorphTicket = text;
						break;
					}
				}
			}

			// Token: 0x060073C3 RID: 29635 RVA: 0x000FF40C File Offset: 0x000FD60C
			private void CalculateCurrencies()
			{
				base.RequiredCurrencies.Clear();
				if (this.ToClass == AxieClass.None || !this.CanMorph)
				{
					return;
				}
				if (this.IsReverting)
				{
					base.AddItemPackTo(base.RequiredCurrencies, this.BodyInfo.revertFeeItemPack, 1);
					return;
				}
				base.AddItemPackTo(base.RequiredCurrencies, this.BodyInfo.requiredItemPack, 1);
				int assuranceRate = this.AssuranceRate;
				if (assuranceRate > 0)
				{
					base.AddItemPackTo(base.RequiredCurrencies, this.BodyInfo.assuranceItemPack, assuranceRate);
				}
			}

			// Token: 0x060073C4 RID: 29636 RVA: 0x000FF493 File Offset: 0x000FD693
			public void AddRate(int value)
			{
				base.Rate += value;
				base.Rate = Mathf.Min(base.Rate, this.BodyInfo.maxAssuranceRate);
				this.CalculateCurrencies();
			}
		}

		// Token: 0x02000CF3 RID: 3315
		public class MorphPartData : MetamorphDetailView.BaseMorphData, MetamorphDetailView.IMorphData
		{
			// Token: 0x170013D4 RID: 5076
			// (get) Token: 0x060073C6 RID: 29638 RVA: 0x000FF4CD File Offset: 0x000FD6CD
			// (set) Token: 0x060073C7 RID: 29639 RVA: 0x000FF4D5 File Offset: 0x000FD6D5
			public MetamorphPriceInfo PriceInfo { get; private set; }

			// Token: 0x170013D5 RID: 5077
			// (get) Token: 0x060073C8 RID: 29640 RVA: 0x000FF4DE File Offset: 0x000FD6DE
			// (set) Token: 0x060073C9 RID: 29641 RVA: 0x000FF4E6 File Offset: 0x000FD6E6
			public Part OriginPart { get; private set; }

			// Token: 0x170013D6 RID: 5078
			// (get) Token: 0x060073CA RID: 29642 RVA: 0x000FF4EF File Offset: 0x000FD6EF
			// (set) Token: 0x060073CB RID: 29643 RVA: 0x000FF4F7 File Offset: 0x000FD6F7
			public Part FromPart { get; private set; }

			// Token: 0x170013D7 RID: 5079
			// (get) Token: 0x060073CC RID: 29644 RVA: 0x000FF500 File Offset: 0x000FD700
			// (set) Token: 0x060073CD RID: 29645 RVA: 0x000FF508 File Offset: 0x000FD708
			public Part ToPart { get; private set; }

			// Token: 0x170013D8 RID: 5080
			// (get) Token: 0x060073CE RID: 29646 RVA: 0x000FF511 File Offset: 0x000FD711
			public new bool HasMorphObject
			{
				get
				{
					return this.ToPart != null;
				}
			}

			// Token: 0x170013D9 RID: 5081
			// (get) Token: 0x060073CF RID: 29647 RVA: 0x000FF51F File Offset: 0x000FD71F
			public bool IsReverting
			{
				get
				{
					return base.Axie.IsOriginalPart(this.ToPart);
				}
			}

			// Token: 0x170013DA RID: 5082
			// (get) Token: 0x060073D0 RID: 29648 RVA: 0x000FF532 File Offset: 0x000FD732
			public int MaterialFailureRefundRate
			{
				get
				{
					MetamorphPriceInfo priceInfo = this.PriceInfo;
					if (priceInfo == null)
					{
						return 0;
					}
					return priceInfo.materialFailureRefundRate;
				}
			}

			// Token: 0x170013DB RID: 5083
			// (get) Token: 0x060073D1 RID: 29649 RVA: 0x000FF545 File Offset: 0x000FD745
			public int SuccessRate
			{
				get
				{
					MetamorphPriceInfo priceInfo = this.PriceInfo;
					if (priceInfo == null)
					{
						return 0;
					}
					return priceInfo.successRate;
				}
			}

			// Token: 0x170013DC RID: 5084
			// (get) Token: 0x060073D2 RID: 29650 RVA: 0x000FF558 File Offset: 0x000FD758
			public int RevertSuccessRate
			{
				get
				{
					MetamorphPriceInfo priceInfo = this.PriceInfo;
					if (priceInfo == null)
					{
						return 0;
					}
					return priceInfo.revertSuccessRate;
				}
			}

			// Token: 0x170013DD RID: 5085
			// (get) Token: 0x060073D3 RID: 29651 RVA: 0x000FF56B File Offset: 0x000FD76B
			public bool IsMaxMorph
			{
				get
				{
					return this.TotalMorph >= this.MaxMagicCard;
				}
			}

			// Token: 0x170013DE RID: 5086
			// (get) Token: 0x060073D4 RID: 29652 RVA: 0x000FF57E File Offset: 0x000FD77E
			public int TotalMorph
			{
				get
				{
					return base.Axie.GetTotalMorphedPart();
				}
			}

			// Token: 0x170013DF RID: 5087
			// (get) Token: 0x060073D5 RID: 29653 RVA: 0x000FF58B File Offset: 0x000FD78B
			public int AssuranceRate
			{
				get
				{
					return base.Rate - this.SuccessRate;
				}
			}

			// Token: 0x170013E0 RID: 5088
			// (get) Token: 0x060073D6 RID: 29654 RVA: 0x000FF59A File Offset: 0x000FD79A
			public int MaxMagicCard
			{
				get
				{
					MetamorphCollectibleInfo collectibleInfo = this._collectibleInfo;
					if (collectibleInfo == null)
					{
						return 0;
					}
					return collectibleInfo.maxMagicCard;
				}
			}

			// Token: 0x060073D7 RID: 29655 RVA: 0x000FF5AD File Offset: 0x000FD7AD
			public void Refresh(AxieData axie)
			{
				base.Axie = axie;
				this._collectibleInfo = base.Axie.GetMorphCollectibleInfo();
				this.SetFromPart(base.Axie.GetParts().First<Part>());
			}

			// Token: 0x060073D8 RID: 29656 RVA: 0x000FF5E0 File Offset: 0x000FD7E0
			public void SetFromPart(Part fromPart)
			{
				this.FromPart = fromPart;
				this.OriginPart = base.Axie.parts.FirstOrDefault((Part part) => part.type == fromPart.type);
				if (this.TotalMorph > this.MaxMagicCard)
				{
					this.SetToPart(this.OriginPart);
					return;
				}
				this.SetToPart(null);
			}

			// Token: 0x060073D9 RID: 29657 RVA: 0x000FF64A File Offset: 0x000FD84A
			public void SetToPart(Part toPart)
			{
				this.ToPart = toPart;
				this.UpdatePriceInfo();
				this.CalculateMaterials();
				this.CalculateCurrencies();
			}

			// Token: 0x060073DA RID: 29658 RVA: 0x000FF668 File Offset: 0x000FD868
			public void CalculateMaterials()
			{
				base.RequiredMaterials.Clear();
				if (this.ToPart == null || this.PriceInfo == null || this.IsReverting)
				{
					return;
				}
				MetamorphClassMaterialInfos metamorphClassMaterialInfos = Locators.DataSystem.Get<MetamorphClassMaterialInfos>(null);
				MetamorphClassMaterialInfo metamorphClassMaterialInfo = metamorphClassMaterialInfos.Get(this.FromPart.@class);
				MetamorphClassMaterialInfo metamorphClassMaterialInfo2 = metamorphClassMaterialInfos.Get(this.ToPart.@class);
				base.RequiredMaterials[metamorphClassMaterialInfo.ItemId] = 0;
				base.RequiredMaterials[metamorphClassMaterialInfo2.ItemId] = 0;
				Dictionary<string, int> requiredMaterials = base.RequiredMaterials;
				string itemId = metamorphClassMaterialInfo.ItemId;
				requiredMaterials[itemId] += this.PriceInfo.requiredMaterialBaseCardClass;
				requiredMaterials = base.RequiredMaterials;
				itemId = metamorphClassMaterialInfo2.ItemId;
				requiredMaterials[itemId] += this.PriceInfo.requiredMaterialMagicCardClass;
			}

			// Token: 0x060073DB RID: 29659 RVA: 0x000FF744 File Offset: 0x000FD944
			public void CalculateCurrencies()
			{
				base.RequiredCurrencies.Clear();
				if (this.ToPart == null || this.PriceInfo == null)
				{
					return;
				}
				if (this.IsReverting)
				{
					base.AddItemPackTo(base.RequiredCurrencies, this.PriceInfo.revertFeeItemPack, 1);
					return;
				}
				base.AddItemPackTo(base.RequiredCurrencies, this.PriceInfo.requiredItemPack, 1);
				int assuranceRate = this.AssuranceRate;
				if (assuranceRate > 0)
				{
					base.AddItemPackTo(base.RequiredCurrencies, this.PriceInfo.assuranceItemPack, assuranceRate);
				}
			}

			// Token: 0x060073DC RID: 29660 RVA: 0x000FF7D0 File Offset: 0x000FD9D0
			private void UpdatePriceInfo()
			{
				int nextMagicCard = base.Axie.GetTotalMorphedPart();
				if (!this.IsReverting && !this.FromPart.isMorphed)
				{
					nextMagicCard++;
				}
				DataSystem dataSystem = Locators.DataSystem;
				this.PriceInfo = dataSystem.Get<MetamorphPriceInfos>(null).FirstOrDefault((MetamorphPriceInfo info) => info.collectionId == this._collectibleInfo.collectionId && info.nextMagicCardAmount == nextMagicCard);
				base.MorphTicket = "";
				if (this.PriceInfo != null)
				{
					base.Rate = this.SuccessRate;
					if (this.ToPart != null)
					{
						foreach (string text in this.PriceInfo.morphTickets)
						{
							if (GameServerAPI.UserItems.GetQuantity(text) > 0)
							{
								base.MorphTicket = text;
								break;
							}
						}
					}
				}
			}

			// Token: 0x060073DD RID: 29661 RVA: 0x000FF8CC File Offset: 0x000FDACC
			public void AddRate(int value)
			{
				base.Rate += value;
				base.Rate = Mathf.Min(base.Rate, this.PriceInfo.maxAssuranceRate);
				this.CalculateCurrencies();
			}

			// Token: 0x040030AB RID: 12459
			private MetamorphCollectibleInfo _collectibleInfo;
		}

		// Token: 0x02000CF6 RID: 3318
		public class ViewData
		{
			// Token: 0x040030B3 RID: 12467
			public AxieData axieData;
		}

		// Token: 0x02000CF7 RID: 3319
		private class AxieInfoSubView
		{
			// Token: 0x170013E1 RID: 5089
			// (get) Token: 0x060073E4 RID: 29668 RVA: 0x000FF93D File Offset: 0x000FDB3D
			public TextMeshProUGUI TextName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x170013E2 RID: 5090
			// (get) Token: 0x060073E5 RID: 29669 RVA: 0x000FF94B File Offset: 0x000FDB4B
			public Image ImageClass
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x170013E3 RID: 5091
			// (get) Token: 0x060073E6 RID: 29670 RVA: 0x000FF959 File Offset: 0x000FDB59
			public Button BtnChange
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x170013E4 RID: 5092
			// (get) Token: 0x060073E7 RID: 29671 RVA: 0x000FF967 File Offset: 0x000FDB67
			public Button BtnCard
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x170013E5 RID: 5093
			// (get) Token: 0x060073E8 RID: 29672 RVA: 0x000FF975 File Offset: 0x000FDB75
			public Button BtnClass
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x170013E6 RID: 5094
			// (get) Token: 0x060073E9 RID: 29673 RVA: 0x000FF983 File Offset: 0x000FDB83
			public MetamorphPetalView MorphPetal
			{
				get
				{
					return this._linker.UnsafeGet<MetamorphPetalView>(5);
				}
			}

			// Token: 0x170013E7 RID: 5095
			// (get) Token: 0x060073EA RID: 29674 RVA: 0x000FF991 File Offset: 0x000FDB91
			public MorphClassView MorphClass
			{
				get
				{
					return this._linker.UnsafeGet<MorphClassView>(6);
				}
			}

			// Token: 0x170013E8 RID: 5096
			// (get) Token: 0x060073EB RID: 29675 RVA: 0x000FF99F File Offset: 0x000FDB9F
			public SpineRenderer Renderer
			{
				get
				{
					return this._linker.UnsafeGet<SpineRenderer>(7);
				}
			}

			// Token: 0x170013E9 RID: 5097
			// (get) Token: 0x060073EC RID: 29676 RVA: 0x000FF9AD File Offset: 0x000FDBAD
			public MonoBehaviourPool PoolTag
			{
				get
				{
					return this._linker.UnsafeGet<MonoBehaviourPool>(8);
				}
			}

			// Token: 0x170013EA RID: 5098
			// (get) Token: 0x060073ED RID: 29677 RVA: 0x000FF9BB File Offset: 0x000FDBBB
			public DelegationText Delegation
			{
				get
				{
					return this._linker.UnsafeGet<DelegationText>(9);
				}
			}

			// Token: 0x170013EB RID: 5099
			// (get) Token: 0x060073EE RID: 29678 RVA: 0x000FF9CA File Offset: 0x000FDBCA
			public TextMeshProUGUI DelegationText
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(10);
				}
			}

			// Token: 0x060073EF RID: 29679 RVA: 0x000FF9D9 File Offset: 0x000FDBD9
			public AxieInfoSubView(ComponentLinker linker, MetamorphDetailView.Model model)
			{
				this._linker = linker;
				this._model = model;
				this.BtnCard.AddClickListener(new UnityAction(this.OnAxieCardClicked));
			}

			// Token: 0x060073F0 RID: 29680 RVA: 0x000FFA08 File Offset: 0x000FDC08
			public void Refresh()
			{
				this.TextName.text = this._model.Axie.Name();
				this.Renderer.RenderAsync(this._model.Axie);
				this.ImageClass.sprite = this._model.Axie.originClass.GetSprite();
				this.MorphPetal.Setup(this._model.PartData.MaxMagicCard, this._model.Axie.GetTotalMorphedPart());
				this.MorphClass.SetClass(this._model.Axie.morphOrOriginClass).ShowFrameBase(true).ShowFrameMorph(this._model.Axie.IsClassMorphed()).ShowFrameSelected(this._model.MorphData is MetamorphDetailView.MorphBodyData);
				this.MorphClass.gameObject.SetActive(this._model.BodyData.CanMorph);
				if (this._model.Axie.HasDelegation())
				{
					this.Delegation.SafeActive(true);
					if (this._model.Axie.IsDelegated())
					{
						this.Delegation.SetModeDelegated();
					}
					else if (this._model.Axie.IsDelegating())
					{
						this.Delegation.SetModeDelegating();
					}
					this.DelegationText.text = DelegationUtils.GetDelegationMessage(this._model.Axie, false);
				}
				else
				{
					this.Delegation.SafeActive(false);
				}
				this.SetupTags(this._model.Axie);
			}

			// Token: 0x060073F1 RID: 29681 RVA: 0x000FFB95 File Offset: 0x000FDD95
			public void RefreshClassSelection()
			{
				this.MorphClass.ShowFrameSelected(this._model.MorphData is MetamorphDetailView.MorphBodyData);
			}

			// Token: 0x060073F2 RID: 29682 RVA: 0x000FFBB8 File Offset: 0x000FDDB8
			private void SetupTags(AxieData axieData)
			{
				this.PoolTag.Clear();
				List<string> allTags = axieData.GetAllTags();
				bool iconOnly = allTags.Count > HttpConstants.Current.common.axieFullTagLimit;
				AssetDB instance = Locator<AssetDB>.Instance;
				foreach (string tag in allTags)
				{
					string tagSpriteName = Utils.GetTagSpriteName(tag, iconOnly);
					Sprite sprite = instance.Get<Sprite>(tagSpriteName);
					if (!(sprite == null))
					{
						Image image = this.PoolTag.Get<Image>();
						image.sprite = sprite;
						image.GetComponent<LayoutElement>().preferredWidth = sprite.bounds.size.x / sprite.bounds.size.y * 22f;
					}
				}
			}

			// Token: 0x060073F3 RID: 29683 RVA: 0x000FFC94 File Offset: 0x000FDE94
			private void OnAxieCardClicked()
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/AxieParts", LayerType.Popup, ViewTransitionType.Active, null, this._model.Axie, LayerQueueType.Normal, "", 0.8f, false, null);
			}

			// Token: 0x040030B4 RID: 12468
			private ComponentLinker _linker;

			// Token: 0x040030B5 RID: 12469
			private MetamorphDetailView.Model _model;
		}

		// Token: 0x02000CF8 RID: 3320
		private class BankrollSubView
		{
			// Token: 0x060073F4 RID: 29684 RVA: 0x000FFCCB File Offset: 0x000FDECB
			public BankrollSubView(MonoBehaviourPool pool, MonoBehaviourPool pool2, MetamorphDetailView.Model model)
			{
				this._pool = pool;
				this._pool2 = pool2;
				this._model = model;
			}

			// Token: 0x060073F5 RID: 29685 RVA: 0x000FFCF4 File Offset: 0x000FDEF4
			public void Refresh()
			{
				this._pool.Clear();
				this._pool2.Clear();
				this._views.Clear();
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				list.AddRange(this._model.MorphData.RequiredCurrencies.Keys);
				list.AddRange(this._model.MorphData.RequiredMaterials.Keys);
				if (this._model.MorphData.MorphTicket.IsOk())
				{
					list.Add(this._model.MorphData.MorphTicket);
				}
				if (list.Count > 3)
				{
					list2 = list.GetRange(3, list.Count - 3);
					list.RemoveRange(3, list2.Count);
				}
				foreach (string itemId in list)
				{
					BankrollView item = new BankrollView(this._pool.Get<ComponentLinker>(), itemId);
					this._views.Add(item);
				}
				foreach (string itemId2 in list2)
				{
					BankrollView item2 = new BankrollView(this._pool2.Get<ComponentLinker>(), itemId2);
					this._views.Add(item2);
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate(this._pool.Root as RectTransform);
				LayoutRebuilder.ForceRebuildLayoutImmediate(this._pool2.Root as RectTransform);
			}

			// Token: 0x060073F6 RID: 29686 RVA: 0x000FFE94 File Offset: 0x000FE094
			public void RefreshValueOnly()
			{
				this._views.ForEach(delegate(BankrollView view)
				{
					view.RefreshValue();
				});
				LayoutRebuilder.ForceRebuildLayoutImmediate(this._pool.Root as RectTransform);
				LayoutRebuilder.ForceRebuildLayoutImmediate(this._pool2.Root as RectTransform);
			}

			// Token: 0x040030B6 RID: 12470
			private MonoBehaviourPool _pool;

			// Token: 0x040030B7 RID: 12471
			private MonoBehaviourPool _pool2;

			// Token: 0x040030B8 RID: 12472
			private MetamorphDetailView.Model _model;

			// Token: 0x040030B9 RID: 12473
			private List<BankrollView> _views = new List<BankrollView>();
		}

		// Token: 0x02000CFA RID: 3322
		private class CardSubView
		{
			// Token: 0x170013EC RID: 5100
			// (get) Token: 0x060073FA RID: 29690 RVA: 0x000FFF09 File Offset: 0x000FE109
			public CardView CurCardView
			{
				get
				{
					return this._linker.UnsafeGet<CardView>(0);
				}
			}

			// Token: 0x170013ED RID: 5101
			// (get) Token: 0x060073FB RID: 29691 RVA: 0x000FFF17 File Offset: 0x000FE117
			public Image ImgToCard
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x170013EE RID: 5102
			// (get) Token: 0x060073FC RID: 29692 RVA: 0x000FFF25 File Offset: 0x000FE125
			public Button BtnPickMagicCard
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x170013EF RID: 5103
			// (get) Token: 0x060073FD RID: 29693 RVA: 0x000FFF33 File Offset: 0x000FE133
			public CardView ToCardView
			{
				get
				{
					return this._linker.UnsafeGet<CardView>(3);
				}
			}

			// Token: 0x170013F0 RID: 5104
			// (get) Token: 0x060073FE RID: 29694 RVA: 0x000FFF41 File Offset: 0x000FE141
			public Button ToCardViewButton
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x060073FF RID: 29695 RVA: 0x000FFF50 File Offset: 0x000FE150
			public CardSubView(ComponentLinker linker, MetamorphDetailView.Model model)
			{
				this._linker = linker;
				this._model = model;
				this._morphPartData = this._model.PartData;
				this.BtnPickMagicCard.AddClickListener(new UnityAction(this.OnPickCardClicked));
				this.ToCardViewButton.AddClickListener(new UnityAction(this.OnPickCardClicked));
			}

			// Token: 0x06007400 RID: 29696 RVA: 0x000FFFB0 File Offset: 0x000FE1B0
			public void Refresh()
			{
				if (!(this._model.MorphData is MetamorphDetailView.MorphPartData))
				{
					this.Show(false);
					return;
				}
				if (this._morphPartData.FromPart == null)
				{
					return;
				}
				this.Show(true);
				CardInfos cardInfos = Locator<DataSystem>.Instance.Get<CardInfos>(null);
				CardInfo cardInfo = cardInfos.Get(this._morphPartData.FromPart.abilityStageId);
				this.CurCardView.SetCardInfo(cardInfo, new CardViewOptions
				{
					isMorphed = this._morphPartData.FromPart.isMorphed,
					axieType = AxieType.ronin.ToString(),
					skin = this._morphPartData.FromPart.skin
				});
				if (this._morphPartData.IsMaxMorph && !this._morphPartData.FromPart.isMorphed)
				{
					this.ImgToCard.gameObject.SetActive(false);
					this.BtnPickMagicCard.gameObject.SetActive(false);
					this.ToCardView.gameObject.SetActive(false);
					return;
				}
				this.ImgToCard.gameObject.SetActive(true);
				this.BtnPickMagicCard.gameObject.SetActive(this._morphPartData.ToPart == null);
				this.ToCardView.gameObject.SetActive(this._morphPartData.ToPart != null);
				if (this._morphPartData.ToPart != null)
				{
					CardInfo cardInfo2 = cardInfos.Get(this._morphPartData.ToPart.abilityStageId);
					this.ToCardView.SetCardInfo(cardInfo2, new CardViewOptions
					{
						isMorphed = !this._morphPartData.IsReverting,
						axieType = AxieType.ronin.ToString(),
						skin = this._morphPartData.FromPart.skin
					});
				}
			}

			// Token: 0x06007401 RID: 29697 RVA: 0x00100187 File Offset: 0x000FE387
			public void Show(bool value)
			{
				this._linker.gameObject.SetActive(value);
			}

			// Token: 0x06007402 RID: 29698 RVA: 0x0010019C File Offset: 0x000FE39C
			private void OnPickCardClicked()
			{
				MetamorphDetailView.CardSubView.<OnPickCardClicked>d__17 <OnPickCardClicked>d__;
				<OnPickCardClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
				<OnPickCardClicked>d__.<>4__this = this;
				<OnPickCardClicked>d__.<>1__state = -1;
				<OnPickCardClicked>d__.<>t__builder.Start<MetamorphDetailView.CardSubView.<OnPickCardClicked>d__17>(ref <OnPickCardClicked>d__);
			}

			// Token: 0x040030BC RID: 12476
			private ComponentLinker _linker;

			// Token: 0x040030BD RID: 12477
			private MetamorphDetailView.Model _model;

			// Token: 0x040030BE RID: 12478
			private MetamorphDetailView.MorphPartData _morphPartData;

			// Token: 0x040030BF RID: 12479
			public Action OnMagicCardChange;
		}

		// Token: 0x02000CFC RID: 3324
		private class ClassSubView
		{
			// Token: 0x170013F1 RID: 5105
			// (get) Token: 0x06007405 RID: 29701 RVA: 0x0010031E File Offset: 0x000FE51E
			public MorphClassView CurClassView
			{
				get
				{
					return this._linker.UnsafeGet<MorphClassView>(0);
				}
			}

			// Token: 0x170013F2 RID: 5106
			// (get) Token: 0x06007406 RID: 29702 RVA: 0x0010032C File Offset: 0x000FE52C
			public Image ImgTo
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x170013F3 RID: 5107
			// (get) Token: 0x06007407 RID: 29703 RVA: 0x0010033A File Offset: 0x000FE53A
			public Button BtnPickMagicClass
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x170013F4 RID: 5108
			// (get) Token: 0x06007408 RID: 29704 RVA: 0x00100348 File Offset: 0x000FE548
			public MorphClassView ToClassView
			{
				get
				{
					return this._linker.UnsafeGet<MorphClassView>(3);
				}
			}

			// Token: 0x170013F5 RID: 5109
			// (get) Token: 0x06007409 RID: 29705 RVA: 0x00100356 File Offset: 0x000FE556
			public Button BtnToClassView
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x0600740A RID: 29706 RVA: 0x00100364 File Offset: 0x000FE564
			public ClassSubView(ComponentLinker linker, MetamorphDetailView.Model model)
			{
				this._linker = linker;
				this._model = model;
				this._morphBodyData = this._model.BodyData;
				this.BtnPickMagicClass.AddClickListener(new UnityAction(this.OnPickClassClicked));
				this.BtnToClassView.AddClickListener(new UnityAction(this.OnPickClassClicked));
			}

			// Token: 0x0600740B RID: 29707 RVA: 0x001003C4 File Offset: 0x000FE5C4
			public void Refresh()
			{
				if (!(this._model.MorphData is MetamorphDetailView.MorphBodyData))
				{
					this.UpdateVisibility(false);
					return;
				}
				this.UpdateVisibility(true);
				this.CurClassView.SetClass(this._morphBodyData.FromClass).ShowFrameMorph(this._model.Axie.IsClassMorphed());
				bool flag = this._morphBodyData.ToClass != AxieClass.None;
				this.ToClassView.gameObject.SetActive(flag);
				this.BtnPickMagicClass.gameObject.SetActive(!flag);
				if (flag)
				{
					this.ToClassView.SetClass(this._morphBodyData.ToClass).ShowFrameMorph(!this._model.Axie.IsOriginalClass(this._morphBodyData.ToClass));
				}
			}

			// Token: 0x0600740C RID: 29708 RVA: 0x00100493 File Offset: 0x000FE693
			public void UpdateVisibility(bool value)
			{
				this._linker.gameObject.SetActive(value);
			}

			// Token: 0x0600740D RID: 29709 RVA: 0x001004A8 File Offset: 0x000FE6A8
			private void OnPickClassClicked()
			{
				MetamorphDetailView.ClassSubView.<OnPickClassClicked>d__17 <OnPickClassClicked>d__;
				<OnPickClassClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
				<OnPickClassClicked>d__.<>4__this = this;
				<OnPickClassClicked>d__.<>1__state = -1;
				<OnPickClassClicked>d__.<>t__builder.Start<MetamorphDetailView.ClassSubView.<OnPickClassClicked>d__17>(ref <OnPickClassClicked>d__);
			}

			// Token: 0x040030C4 RID: 12484
			private ComponentLinker _linker;

			// Token: 0x040030C5 RID: 12485
			private MetamorphDetailView.Model _model;

			// Token: 0x040030C6 RID: 12486
			private MetamorphDetailView.MorphBodyData _morphBodyData;

			// Token: 0x040030C7 RID: 12487
			public Action OnMagicClassChange;
		}

		// Token: 0x02000CFE RID: 3326
		private class MorphSubView
		{
			// Token: 0x170013F6 RID: 5110
			// (get) Token: 0x06007410 RID: 29712 RVA: 0x00100602 File Offset: 0x000FE802
			public MonoBehaviourPool PoolMaterial
			{
				get
				{
					return this._linker.UnsafeGet<MonoBehaviourPool>(0);
				}
			}

			// Token: 0x170013F7 RID: 5111
			// (get) Token: 0x06007411 RID: 29713 RVA: 0x00100610 File Offset: 0x000FE810
			public MonoBehaviourPool PoolPrice
			{
				get
				{
					return this._linker.UnsafeGet<MonoBehaviourPool>(1);
				}
			}

			// Token: 0x170013F8 RID: 5112
			// (get) Token: 0x06007412 RID: 29714 RVA: 0x0010061E File Offset: 0x000FE81E
			public Button BtnDecreaseRate
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x170013F9 RID: 5113
			// (get) Token: 0x06007413 RID: 29715 RVA: 0x0010062C File Offset: 0x000FE82C
			public Button BtnIncreaseRate
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x170013FA RID: 5114
			// (get) Token: 0x06007414 RID: 29716 RVA: 0x0010063A File Offset: 0x000FE83A
			public TextMeshProUGUI TextRate
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(4);
				}
			}

			// Token: 0x170013FB RID: 5115
			// (get) Token: 0x06007415 RID: 29717 RVA: 0x00100648 File Offset: 0x000FE848
			public Button BtnMorph
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x170013FC RID: 5116
			// (get) Token: 0x06007416 RID: 29718 RVA: 0x00100656 File Offset: 0x000FE856
			public TextMeshProUGUI TextButtonMorph
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(6);
				}
			}

			// Token: 0x170013FD RID: 5117
			// (get) Token: 0x06007417 RID: 29719 RVA: 0x00100664 File Offset: 0x000FE864
			public TextMeshProUGUI TextMorphInfo
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(7);
				}
			}

			// Token: 0x170013FE RID: 5118
			// (get) Token: 0x06007418 RID: 29720 RVA: 0x00100672 File Offset: 0x000FE872
			public RectTransform MorphGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(8);
				}
			}

			// Token: 0x170013FF RID: 5119
			// (get) Token: 0x06007419 RID: 29721 RVA: 0x00100680 File Offset: 0x000FE880
			public RectTransform RateGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(9);
				}
			}

			// Token: 0x17001400 RID: 5120
			// (get) Token: 0x0600741A RID: 29722 RVA: 0x0010068F File Offset: 0x000FE88F
			public TextMeshProUGUI TextMaterialInfo
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(10);
				}
			}

			// Token: 0x17001401 RID: 5121
			// (get) Token: 0x0600741B RID: 29723 RVA: 0x0010069E File Offset: 0x000FE89E
			public Toggle TglUseTicket
			{
				get
				{
					return this._linker.UnsafeGet<Toggle>(11);
				}
			}

			// Token: 0x17001402 RID: 5122
			// (get) Token: 0x0600741C RID: 29724 RVA: 0x001006AD File Offset: 0x000FE8AD
			public TMP_Text TxtUseTicket
			{
				get
				{
					return this._linker.UnsafeGet<TMP_Text>(12);
				}
			}

			// Token: 0x0600741D RID: 29725 RVA: 0x001006BC File Offset: 0x000FE8BC
			public MorphSubView(ComponentLinker linker, MetamorphDetailView.Model model)
			{
				this._linker = linker;
				this._model = model;
				this._autoUseTicket = true;
				this.BtnIncreaseRate.AddClickListener(new UnityAction(this.OnIncRateClicked));
				this.BtnDecreaseRate.AddClickListener(new UnityAction(this.OnDecRateClicked));
				this.TglUseTicket.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggle_UseTicket));
			}

			// Token: 0x0600741E RID: 29726 RVA: 0x00100738 File Offset: 0x000FE938
			public void Refresh()
			{
				string text = I2L.SafeGet("use_morph_ticket", null, null);
				string morphTicket = this._model.MorphData.MorphTicket;
				bool flag = false;
				string newValue = "";
				if (!string.IsNullOrWhiteSpace(morphTicket))
				{
					flag = (GameServerAPI.UserItems.GetQuantity(morphTicket) > 0);
					newValue = "1 <sprite name=\"icon#" + morphTicket + "\">";
				}
				CanvasGroup canvasGroup;
				if (this.TglUseTicket.GetComponent(out canvasGroup))
				{
					canvasGroup.interactable = flag;
					canvasGroup.alpha = (flag ? 1f : 0f);
				}
				if (this._model.MorphData.HasMorphObject)
				{
					if (flag)
					{
						if (this._autoUseTicket)
						{
							this.TglUseTicket.isOn = flag;
							this._autoUseTicket = false;
						}
					}
					else
					{
						this.TglUseTicket.isOn = flag;
					}
				}
				this._model.UseTicket = (this.TglUseTicket.isOn && !this._model.MorphData.IsReverting);
				this.TxtUseTicket.SafeText(text.Replace("{number}", newValue));
				MetamorphDetailView.MorphPartData morphPartData = this._model.MorphData as MetamorphDetailView.MorphPartData;
				if (morphPartData == null)
				{
					MetamorphDetailView.MorphBodyData morphBodyData = this._model.MorphData as MetamorphDetailView.MorphBodyData;
					if (morphBodyData != null)
					{
						if (morphBodyData.ToClass == AxieClass.None)
						{
							this.Body_ShowPickMagicClassUI();
							return;
						}
						this.ShowMaterialAndPriceUI();
					}
					return;
				}
				if (morphPartData.IsMaxMorph && !morphPartData.FromPart.isMorphed)
				{
					this.Part_ShowMaxMorphUI();
					return;
				}
				if (morphPartData.ToPart == null)
				{
					this.Part_ShowPickMagicCardUI();
					return;
				}
				this.ShowMaterialAndPriceUI();
			}

			// Token: 0x0600741F RID: 29727 RVA: 0x001008C4 File Offset: 0x000FEAC4
			private void Part_ShowMaxMorphUI()
			{
				this.TextMorphInfo.text = I2L.SafeGet("metamorph_info_max_morph", null, null).Replace("{num}", this._model.Axie.GetTotalMorphedPart().ToString()).Replace("{max}", this._model.PartData.MaxMagicCard.ToString());
				this.TextMorphInfo.gameObject.SetActive(true);
				this.MorphGroup.gameObject.SetActive(false);
			}

			// Token: 0x06007420 RID: 29728 RVA: 0x0010094E File Offset: 0x000FEB4E
			private void Part_ShowPickMagicCardUI()
			{
				this.TextMorphInfo.text = I2L.SafeGet("metamorph_info_pick_card", null, null);
				this.TextMorphInfo.gameObject.SetActive(true);
				this.MorphGroup.gameObject.SetActive(false);
			}

			// Token: 0x06007421 RID: 29729 RVA: 0x00100989 File Offset: 0x000FEB89
			private void Body_ShowPickMagicClassUI()
			{
				this.TextMorphInfo.text = I2L.SafeGet("metamorph_info_pick_class", null, null);
				this.TextMorphInfo.gameObject.SetActive(true);
				this.MorphGroup.gameObject.SetActive(false);
			}

			// Token: 0x06007422 RID: 29730 RVA: 0x001009C4 File Offset: 0x000FEBC4
			private void ShowMaterialAndPriceUI()
			{
				this.UpdateMaterial();
				this.UpdatePrice();
				this.UpdateButtonState();
				this.TextMorphInfo.gameObject.SetActive(false);
				this.MorphGroup.gameObject.SetActive(true);
				this.RateGroup.gameObject.SetActive(!this._model.MorphData.IsReverting);
			}

			// Token: 0x06007423 RID: 29731 RVA: 0x00100A28 File Offset: 0x000FEC28
			private void UpdateMaterial()
			{
				this.PoolMaterial.Clear();
				foreach (string text in from id in this._model.MorphData.RequiredMaterials.Keys
				orderby id
				select id)
				{
					new MorphMaterialView(this.PoolMaterial.Get<ComponentLinker>()).Setup(new ItemQuantity
					{
						itemId = text,
						quantity = this._model.MorphData.RequiredMaterials[text]
					}, true);
				}
				bool isReverting = this._model.MorphData.IsReverting;
				this.TextMaterialInfo.gameObject.SetActive(isReverting);
				this.TglUseTicket.gameObject.SafeActive(!isReverting);
				this.PoolMaterial.gameObject.SetActive(!isReverting);
			}

			// Token: 0x06007424 RID: 29732 RVA: 0x00100B34 File Offset: 0x000FED34
			private void UpdatePrice()
			{
				this.PoolPrice.Clear();
				foreach (string text in from id in this._model.MorphData.RequiredCurrencies.Keys
				orderby id
				select id)
				{
					new MorphMaterialView(this.PoolPrice.Get<ComponentLinker>()).Setup(new ItemQuantity
					{
						itemId = text,
						quantity = (this._model.UseTicket ? 0 : this._model.MorphData.RequiredCurrencies[text])
					}, true);
				}
			}

			// Token: 0x06007425 RID: 29733 RVA: 0x00100C08 File Offset: 0x000FEE08
			private void OnIncRateClicked()
			{
				this._model.MorphData.AddRate(HttpConstants.Current.metamorph.rateStep);
				this.UpdateButtonState();
				this.UpdatePrice();
			}

			// Token: 0x06007426 RID: 29734 RVA: 0x00100C35 File Offset: 0x000FEE35
			private void OnDecRateClicked()
			{
				this._model.MorphData.AddRate(-HttpConstants.Current.metamorph.rateStep);
				this.UpdateButtonState();
				this.UpdatePrice();
			}

			// Token: 0x06007427 RID: 29735 RVA: 0x00100C64 File Offset: 0x000FEE64
			private void UpdateButtonState()
			{
				int num = this._model.UseTicket ? 100 : this._model.MorphData.Rate;
				this.TextRate.text = string.Format("{0}%", num);
				this.BtnIncreaseRate.interactable = (!this._model.UseTicket && this._model.MorphData.Rate < 100);
				this.BtnDecreaseRate.interactable = (!this._model.UseTicket && this._model.MorphData.Rate > this._model.MorphData.SuccessRate);
				this.TextButtonMorph.text = (this._model.MorphData.IsReverting ? I2L.SafeGet("metamorph_button_revert", null, null) : I2L.SafeGet("metamorph_button_morph", null, null));
			}

			// Token: 0x06007428 RID: 29736 RVA: 0x00100D51 File Offset: 0x000FEF51
			private void OnToggle_UseTicket(bool isOn)
			{
				this._model.UseTicket = isOn;
				this.UpdatePrice();
				this.UpdateButtonState();
			}

			// Token: 0x040030CC RID: 12492
			private ComponentLinker _linker;

			// Token: 0x040030CD RID: 12493
			private MetamorphDetailView.Model _model;

			// Token: 0x040030CE RID: 12494
			private bool _autoUseTicket = true;
		}

		// Token: 0x02000D00 RID: 3328
		private class PartSubView
		{
			// Token: 0x0600742D RID: 29741 RVA: 0x00100D77 File Offset: 0x000FEF77
			public PartSubView(MonoBehaviourPool pool, MetamorphDetailView.Model model)
			{
				this._pool = pool;
				this._model = model;
			}

			// Token: 0x0600742E RID: 29742 RVA: 0x00100D98 File Offset: 0x000FEF98
			public void Refresh()
			{
				this._partViews.Clear();
				this._pool.Clear();
				AxieData axie = this._model.Axie;
				axie.GetParts();
				foreach (Part part in axie.GetParts())
				{
					MetamorphDetailView.PartView partView = new MetamorphDetailView.PartView(this._pool.Get<ComponentLinker>());
					partView.SetPart(part);
					partView.Button.onClick.RemoveAllListeners();
					partView.Button.AddClickListener(delegate
					{
						this.OnPartClicked(partView);
					});
					this._partViews.Add(partView);
				}
				this.RefreshSelection();
			}

			// Token: 0x0600742F RID: 29743 RVA: 0x00100E88 File Offset: 0x000FF088
			private void OnPartClicked(MetamorphDetailView.PartView partView)
			{
				if (partView.IsSelected())
				{
					return;
				}
				this._model.PartData.SetFromPart(partView.Part);
				this.RefreshSelection();
				Action onPartChanged = this.OnPartChanged;
				if (onPartChanged == null)
				{
					return;
				}
				onPartChanged();
			}

			// Token: 0x06007430 RID: 29744 RVA: 0x00100EC0 File Offset: 0x000FF0C0
			public void RefreshSelection()
			{
				bool isSelectingPart = this._model.MorphData is MetamorphDetailView.MorphPartData;
				this._partViews.ForEach(delegate(MetamorphDetailView.PartView partView)
				{
					partView.SetSelected(isSelectingPart && partView.Part == this._model.PartData.FromPart);
				});
			}

			// Token: 0x040030D2 RID: 12498
			private MonoBehaviourPool _pool;

			// Token: 0x040030D3 RID: 12499
			private MetamorphDetailView.Model _model;

			// Token: 0x040030D4 RID: 12500
			private List<MetamorphDetailView.PartView> _partViews = new List<MetamorphDetailView.PartView>();

			// Token: 0x040030D5 RID: 12501
			public Action OnPartChanged;
		}

		// Token: 0x02000D03 RID: 3331
		private class PartView
		{
			// Token: 0x17001403 RID: 5123
			// (get) Token: 0x06007435 RID: 29749 RVA: 0x00100F50 File Offset: 0x000FF150
			public Part Part
			{
				get
				{
					return this._part;
				}
			}

			// Token: 0x17001404 RID: 5124
			// (get) Token: 0x06007436 RID: 29750 RVA: 0x00100F58 File Offset: 0x000FF158
			public Button Button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x17001405 RID: 5125
			// (get) Token: 0x06007437 RID: 29751 RVA: 0x00100F66 File Offset: 0x000FF166
			public Image ImgCard
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x17001406 RID: 5126
			// (get) Token: 0x06007438 RID: 29752 RVA: 0x00100F74 File Offset: 0x000FF174
			public Image ImgPart
			{
				get
				{
					return this._linker.UnsafeGet<Image>(2);
				}
			}

			// Token: 0x17001407 RID: 5127
			// (get) Token: 0x06007439 RID: 29753 RVA: 0x00100F82 File Offset: 0x000FF182
			public Image ImgPartFrame
			{
				get
				{
					return this._linker.UnsafeGet<Image>(3);
				}
			}

			// Token: 0x17001408 RID: 5128
			// (get) Token: 0x0600743A RID: 29754 RVA: 0x00100F90 File Offset: 0x000FF190
			public Image ImgFrameSelected
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x17001409 RID: 5129
			// (get) Token: 0x0600743B RID: 29755 RVA: 0x00100F9E File Offset: 0x000FF19E
			public Image ImgTabSelected
			{
				get
				{
					return this._linker.UnsafeGet<Image>(5);
				}
			}

			// Token: 0x1700140A RID: 5130
			// (get) Token: 0x0600743C RID: 29756 RVA: 0x00100FAC File Offset: 0x000FF1AC
			public RectTransform ImgFrameMorphed
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x1700140B RID: 5131
			// (get) Token: 0x0600743D RID: 29757 RVA: 0x00100FBA File Offset: 0x000FF1BA
			public TextMeshProUGUI TextMorhped
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(7);
				}
			}

			// Token: 0x1700140C RID: 5132
			// (get) Token: 0x0600743E RID: 29758 RVA: 0x00100FC8 File Offset: 0x000FF1C8
			public Image ImgAttribute
			{
				get
				{
					return this._linker.UnsafeGet<Image>(8);
				}
			}

			// Token: 0x1700140D RID: 5133
			// (get) Token: 0x0600743F RID: 29759 RVA: 0x00100FD6 File Offset: 0x000FF1D6
			public TextMeshProUGUI TextAttribute
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(9);
				}
			}

			// Token: 0x06007440 RID: 29760 RVA: 0x00100FE5 File Offset: 0x000FF1E5
			public PartView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x06007441 RID: 29761 RVA: 0x00100FF4 File Offset: 0x000FF1F4
			public void SetPart(Part part)
			{
				this._part = part;
				DataSystem instance = Locator<DataSystem>.Instance;
				AssetDB instance2 = Locator<AssetDB>.Instance;
				L10NSystem instance3 = Locator<L10NSystem>.Instance;
				CardInfo cardInfo = instance.Get<CardInfos>(null).Get(part.abilityStageId);
				this.ImgCard.sprite = cardInfo.GetSprite(new CardViewOptions
				{
					axieType = AxieType.ronin.ToString(),
					skin = this._part.skin
				});
				this.ImgPart.sprite = part.GetSprite();
				string text = cardInfo.attributes[0];
				string colorHexFromCardAttribute = GameDefines.GetColorHexFromCardAttribute(text);
				this.ImgAttribute.sprite = instance2.Get<Sprite>("card-tag/" + text);
				this.TextAttribute.text = "<color=" + colorHexFromCardAttribute + ">" + instance3.GetText("CardTag/card.tag." + text, LanguageCode.none);
				this.ImgPartFrame.sprite = instance2.Get<Sprite>(part.isMorphed ? "morph/part_morph" : "morph/part_bg");
				this.ImgFrameMorphed.gameObject.SetActive(part.isMorphed);
				this.TextMorhped.gameObject.SetActive(part.isMorphed);
			}

			// Token: 0x06007442 RID: 29762 RVA: 0x0010112C File Offset: 0x000FF32C
			public void SetSelected(bool isSelected)
			{
				AssetDB instance = Locator<AssetDB>.Instance;
				if (isSelected)
				{
					this.ImgPartFrame.sprite = instance.Get<Sprite>("morph/part_selected");
				}
				else if (this._part.isMorphed)
				{
					this.ImgPartFrame.sprite = instance.Get<Sprite>("morph/part_morph");
				}
				else
				{
					this.ImgPartFrame.sprite = instance.Get<Sprite>("morph/part_bg");
				}
				this.ImgFrameSelected.gameObject.SetActive(isSelected);
				this.ImgTabSelected.gameObject.SetActive(isSelected);
			}

			// Token: 0x06007443 RID: 29763 RVA: 0x001011B7 File Offset: 0x000FF3B7
			public bool IsSelected()
			{
				return this.ImgFrameSelected.gameObject.activeSelf;
			}

			// Token: 0x040030DA RID: 12506
			private ComponentLinker _linker;

			// Token: 0x040030DB RID: 12507
			private Part _part;
		}
	}
}
