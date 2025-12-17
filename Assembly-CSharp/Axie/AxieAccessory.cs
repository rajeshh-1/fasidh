using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010E9 RID: 4329
	public class AxieAccessory : IIdentifiable
	{
		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x060083FA RID: 33786 RVA: 0x00130DCC File Offset: 0x0012EFCC
		[JsonIgnore]
		public Dictionary<string, string> Meta
		{
			get
			{
				if (this._meta == null)
				{
					this._meta = new Dictionary<string, string>();
					if (GlobalFlags.RandomAccessories)
					{
						this.Cheat();
					}
					if (this.accessories != null)
					{
						foreach (AxieAccessory.Equipment equipment in this.accessories)
						{
							this._meta[equipment.attributes.placement.ToLower()] = equipment.attributes.key.ToLower();
						}
					}
				}
				return this._meta;
			}
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x060083FB RID: 33787 RVA: 0x00130E74 File Offset: 0x0012F074
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.axieId.ToString();
			}
		}

		// Token: 0x060083FC RID: 33788 RVA: 0x00130E84 File Offset: 0x0012F084
		public override bool Equals(object obj)
		{
			AxieAccessory axieAccessory = obj as AxieAccessory;
			if (axieAccessory == null)
			{
				return false;
			}
			if (this.axieId != axieAccessory.axieId)
			{
				return false;
			}
			Dictionary<string, string> meta = axieAccessory.Meta;
			foreach (KeyValuePair<string, string> keyValuePair in this.Meta)
			{
				string b;
				if (!meta.TryGetValue(keyValuePair.Key, out b) || keyValuePair.Value != b)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060083FD RID: 33789 RVA: 0x00130F20 File Offset: 0x0012F120
		public override int GetHashCode()
		{
			return HashCode.Combine<long, Dictionary<string, string>>(this.axieId, this.Meta);
		}

		// Token: 0x060083FE RID: 33790 RVA: 0x00130F34 File Offset: 0x0012F134
		private void Cheat()
		{
			List<string> list = new List<string>();
			list.Add("ground");
			list.Add("air");
			list.Add("neck");
			list.Add("hip");
			list.Add("cheek");
			this.accessories = new List<AxieAccessory.Equipment>
			{
				new AxieAccessory.Equipment
				{
					attributes = new AxieAccessory.Equipment.Attribute
					{
						placement = "ground",
						key = "ground2a"
					}
				},
				new AxieAccessory.Equipment
				{
					attributes = new AxieAccessory.Equipment.Attribute
					{
						placement = "air",
						key = "air2a"
					}
				},
				new AxieAccessory.Equipment
				{
					attributes = new AxieAccessory.Equipment.Attribute
					{
						placement = "cheek",
						key = "cheek2a"
					}
				}
			};
		}

		// Token: 0x04003DAD RID: 15789
		public static AxieAccessory kEmpty = new AxieAccessory();

		// Token: 0x04003DAE RID: 15790
		public long axieId;

		// Token: 0x04003DAF RID: 15791
		public List<AxieAccessory.Equipment> accessories;

		// Token: 0x04003DB0 RID: 15792
		private Dictionary<string, string> _meta;

		// Token: 0x020010EA RID: 4330
		public class Equipment
		{
			// Token: 0x04003DB1 RID: 15793
			public AxieAccessory.Equipment.Attribute attributes;

			// Token: 0x020010EB RID: 4331
			public class Attribute
			{
				// Token: 0x04003DB2 RID: 15794
				public string key;

				// Token: 0x04003DB3 RID: 15795
				public string placement;
			}
		}
	}
}
