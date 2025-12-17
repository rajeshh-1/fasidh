using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x0200002E RID: 46
	internal abstract class JSONNode
	{
		// Token: 0x1700000D RID: 13
		public virtual JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700000E RID: 14
		public virtual JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00005006 File Offset: 0x00003206
		public virtual string Value
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000500D File Offset: 0x0000320D
		public virtual int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00005010 File Offset: 0x00003210
		public virtual bool Inline
		{
			set
			{
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005010 File Offset: 0x00003210
		public virtual void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005012 File Offset: 0x00003212
		public virtual void Add(JSONNode aItem)
		{
			this.Add("", aItem);
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00005020 File Offset: 0x00003220
		public virtual IEnumerable<JSONNode> Children
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000500D File Offset: 0x0000320D
		public virtual bool HasKey(string aKey)
		{
			return false;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000502C File Offset: 0x0000322C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.WriteToStringBuilder(stringBuilder, 0, 0, JSONTextMode.Compact);
			return stringBuilder.ToString();
		}

		// Token: 0x0600009D RID: 157
		internal abstract void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode);

		// Token: 0x0600009E RID: 158
		public abstract JSONNode.Enumerator GetEnumerator();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00005050 File Offset: 0x00003250
		public virtual double AsDouble
		{
			get
			{
				double result = 0.0;
				if (double.TryParse(this.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					return result;
				}
				return 0.0;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000508B File Offset: 0x0000328B
		public virtual int AsInt
		{
			get
			{
				return (int)this.AsDouble;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00005094 File Offset: 0x00003294
		public virtual float AsFloat
		{
			get
			{
				return (float)this.AsDouble;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000050A0 File Offset: 0x000032A0
		public virtual bool AsBool
		{
			get
			{
				bool result = false;
				if (bool.TryParse(this.Value, out result))
				{
					return result;
				}
				return !string.IsNullOrEmpty(this.Value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000050CE File Offset: 0x000032CE
		public virtual JSONArray AsArray
		{
			get
			{
				return this as JSONArray;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000050D6 File Offset: 0x000032D6
		public virtual JSONObject AsObject
		{
			get
			{
				return this as JSONObject;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000050DE File Offset: 0x000032DE
		public static implicit operator JSONNode(string s)
		{
			if (s != null)
			{
				return new JSONString(s);
			}
			return JSONNull.CreateOrGet();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000050EF File Offset: 0x000032EF
		public static implicit operator string(JSONNode d)
		{
			if (!(d == null))
			{
				return d.Value;
			}
			return null;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005102 File Offset: 0x00003302
		public static implicit operator JSONNode(double n)
		{
			return new JSONNumber(n);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000510A File Offset: 0x0000330A
		public static implicit operator int(JSONNode d)
		{
			if (!(d == null))
			{
				return d.AsInt;
			}
			return 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000511D File Offset: 0x0000331D
		public static implicit operator JSONNode(bool b)
		{
			return new JSONBool(b);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005128 File Offset: 0x00003328
		public static bool operator ==(JSONNode a, object b)
		{
			if (a == b)
			{
				return true;
			}
			bool flag = a is JSONNull || a == null || a is JSONLazyCreator;
			bool flag2 = b is JSONNull || b == null || b is JSONLazyCreator;
			return (flag && flag2) || (!flag && a.Equals(b));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000517E File Offset: 0x0000337E
		public static bool operator !=(JSONNode a, object b)
		{
			return !(a == b);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000518A File Offset: 0x0000338A
		public override bool Equals(object obj)
		{
			return this == obj;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005190 File Offset: 0x00003390
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00005198 File Offset: 0x00003398
		internal static StringBuilder EscapeBuilder
		{
			get
			{
				if (JSONNode.m_EscapeBuilder == null)
				{
					JSONNode.m_EscapeBuilder = new StringBuilder();
				}
				return JSONNode.m_EscapeBuilder;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000051B0 File Offset: 0x000033B0
		internal static string Escape(string aText)
		{
			StringBuilder escapeBuilder = JSONNode.EscapeBuilder;
			escapeBuilder.Length = 0;
			if (escapeBuilder.Capacity < aText.Length + aText.Length / 10)
			{
				escapeBuilder.Capacity = aText.Length + aText.Length / 10;
			}
			int i = 0;
			while (i < aText.Length)
			{
				char c = aText[i];
				switch (c)
				{
				case '\b':
					escapeBuilder.Append("\\b");
					break;
				case '\t':
					escapeBuilder.Append("\\t");
					break;
				case '\n':
					escapeBuilder.Append("\\n");
					break;
				case '\v':
					goto IL_E2;
				case '\f':
					escapeBuilder.Append("\\f");
					break;
				case '\r':
					escapeBuilder.Append("\\r");
					break;
				default:
					if (c != '"')
					{
						if (c != '\\')
						{
							goto IL_E2;
						}
						escapeBuilder.Append("\\\\");
					}
					else
					{
						escapeBuilder.Append("\\\"");
					}
					break;
				}
				IL_121:
				i++;
				continue;
				IL_E2:
				if (c < ' ' || (JSONNode.forceASCII && c > '\u007f'))
				{
					ushort num = (ushort)c;
					escapeBuilder.Append("\\u").Append(num.ToString("X4"));
					goto IL_121;
				}
				escapeBuilder.Append(c);
				goto IL_121;
			}
			string result = escapeBuilder.ToString();
			escapeBuilder.Length = 0;
			return result;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005300 File Offset: 0x00003500
		private static JSONNode ParseElement(string token, bool quoted)
		{
			if (quoted)
			{
				return token;
			}
			if (token.Length <= 5)
			{
				string a = token.ToLower();
				if (a == "false" || a == "true")
				{
					return a == "true";
				}
				if (a == "null")
				{
					return JSONNull.CreateOrGet();
				}
			}
			double n;
			if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out n))
			{
				return n;
			}
			return token;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005388 File Offset: 0x00003588
		public static JSONNode Parse(string aJSON)
		{
			Stack<JSONNode> stack = new Stack<JSONNode>();
			JSONNode jsonnode = null;
			int i = 0;
			StringBuilder stringBuilder = new StringBuilder();
			string aKey = "";
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			while (i < aJSON.Length)
			{
				char c = aJSON[i];
				if (c <= '/')
				{
					if (c <= ' ')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
						case '\r':
							flag3 = true;
							goto IL_3EC;
						case '\v':
						case '\f':
							goto IL_3DE;
						default:
							if (c != ' ')
							{
								goto IL_3DE;
							}
							break;
						}
						if (flag)
						{
							stringBuilder.Append(aJSON[i]);
						}
					}
					else if (c != '"')
					{
						if (c != ',')
						{
							if (c != '/')
							{
								goto IL_3DE;
							}
							if (JSONNode.allowLineComments && !flag && i + 1 < aJSON.Length && aJSON[i + 1] == '/')
							{
								while (++i < aJSON.Length && aJSON[i] != '\n')
								{
									if (aJSON[i] == '\r')
									{
										break;
									}
								}
							}
							else
							{
								stringBuilder.Append(aJSON[i]);
							}
						}
						else if (flag)
						{
							stringBuilder.Append(aJSON[i]);
						}
						else
						{
							if (stringBuilder.Length > 0 || flag2)
							{
								jsonnode.Add(aKey, JSONNode.ParseElement(stringBuilder.ToString(), flag2));
							}
							aKey = "";
							stringBuilder.Length = 0;
							flag2 = false;
						}
					}
					else
					{
						flag = !flag;
						flag2 = (flag2 || flag);
					}
				}
				else
				{
					if (c <= ']')
					{
						if (c != ':')
						{
							switch (c)
							{
							case '[':
								if (flag)
								{
									stringBuilder.Append(aJSON[i]);
									goto IL_3EC;
								}
								stack.Push(new JSONArray());
								if (jsonnode != null)
								{
									jsonnode.Add(aKey, stack.Peek());
								}
								aKey = "";
								stringBuilder.Length = 0;
								jsonnode = stack.Peek();
								flag3 = false;
								goto IL_3EC;
							case '\\':
								i++;
								if (flag)
								{
									char c2 = aJSON[i];
									if (c2 <= 'f')
									{
										if (c2 == 'b')
										{
											stringBuilder.Append('\b');
											goto IL_3EC;
										}
										if (c2 == 'f')
										{
											stringBuilder.Append('\f');
											goto IL_3EC;
										}
									}
									else
									{
										if (c2 == 'n')
										{
											stringBuilder.Append('\n');
											goto IL_3EC;
										}
										switch (c2)
										{
										case 'r':
											stringBuilder.Append('\r');
											goto IL_3EC;
										case 't':
											stringBuilder.Append('\t');
											goto IL_3EC;
										case 'u':
										{
											string s = aJSON.Substring(i + 1, 4);
											stringBuilder.Append((char)int.Parse(s, NumberStyles.AllowHexSpecifier));
											i += 4;
											goto IL_3EC;
										}
										}
									}
									stringBuilder.Append(c2);
									goto IL_3EC;
								}
								goto IL_3EC;
							case ']':
								break;
							default:
								goto IL_3DE;
							}
						}
						else
						{
							if (flag)
							{
								stringBuilder.Append(aJSON[i]);
								goto IL_3EC;
							}
							aKey = stringBuilder.ToString();
							stringBuilder.Length = 0;
							flag2 = false;
							goto IL_3EC;
						}
					}
					else if (c != '{')
					{
						if (c != '}')
						{
							if (c != '﻿')
							{
								goto IL_3DE;
							}
							goto IL_3EC;
						}
					}
					else
					{
						if (flag)
						{
							stringBuilder.Append(aJSON[i]);
							goto IL_3EC;
						}
						stack.Push(new JSONObject());
						if (jsonnode != null)
						{
							jsonnode.Add(aKey, stack.Peek());
						}
						aKey = "";
						stringBuilder.Length = 0;
						jsonnode = stack.Peek();
						flag3 = false;
						goto IL_3EC;
					}
					if (flag)
					{
						stringBuilder.Append(aJSON[i]);
					}
					else
					{
						if (stack.Count == 0)
						{
							throw new Exception("JSON Parse: Too many closing brackets");
						}
						stack.Pop();
						if (stringBuilder.Length > 0 || flag2)
						{
							jsonnode.Add(aKey, JSONNode.ParseElement(stringBuilder.ToString(), flag2));
						}
						if (jsonnode != null)
						{
							jsonnode.Inline = !flag3;
						}
						flag2 = false;
						aKey = "";
						stringBuilder.Length = 0;
						if (stack.Count > 0)
						{
							jsonnode = stack.Peek();
						}
					}
				}
				IL_3EC:
				i++;
				continue;
				IL_3DE:
				stringBuilder.Append(aJSON[i]);
				goto IL_3EC;
			}
			if (flag)
			{
				throw new Exception("JSON Parse: Quotation marks seems to be messed up.");
			}
			if (jsonnode == null)
			{
				return JSONNode.ParseElement(stringBuilder.ToString(), flag2);
			}
			return jsonnode;
		}

		// Token: 0x040000C1 RID: 193
		public static bool forceASCII = false;

		// Token: 0x040000C2 RID: 194
		public static bool longAsString = false;

		// Token: 0x040000C3 RID: 195
		public static bool allowLineComments = true;

		// Token: 0x040000C4 RID: 196
		[ThreadStatic]
		private static StringBuilder m_EscapeBuilder;

		// Token: 0x0200002F RID: 47
		public struct Enumerator
		{
			// Token: 0x060000B4 RID: 180 RVA: 0x000057CC File Offset: 0x000039CC
			public Enumerator(List<JSONNode>.Enumerator aArrayEnum)
			{
				this.type = JSONNode.Enumerator.Type.Array;
				this.m_Object = default(Dictionary<string, JSONNode>.Enumerator);
				this.m_Array = aArrayEnum;
			}

			// Token: 0x060000B5 RID: 181 RVA: 0x000057E8 File Offset: 0x000039E8
			public Enumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
			{
				this.type = JSONNode.Enumerator.Type.Object;
				this.m_Object = aDictEnum;
				this.m_Array = default(List<JSONNode>.Enumerator);
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005804 File Offset: 0x00003A04
			public KeyValuePair<string, JSONNode> Current
			{
				get
				{
					if (this.type == JSONNode.Enumerator.Type.Array)
					{
						return new KeyValuePair<string, JSONNode>(string.Empty, this.m_Array.Current);
					}
					if (this.type == JSONNode.Enumerator.Type.Object)
					{
						return this.m_Object.Current;
					}
					return new KeyValuePair<string, JSONNode>(string.Empty, null);
				}
			}

			// Token: 0x060000B7 RID: 183 RVA: 0x00005850 File Offset: 0x00003A50
			public bool MoveNext()
			{
				if (this.type == JSONNode.Enumerator.Type.Array)
				{
					return this.m_Array.MoveNext();
				}
				return this.type == JSONNode.Enumerator.Type.Object && this.m_Object.MoveNext();
			}

			// Token: 0x040000C5 RID: 197
			private JSONNode.Enumerator.Type type;

			// Token: 0x040000C6 RID: 198
			private Dictionary<string, JSONNode>.Enumerator m_Object;

			// Token: 0x040000C7 RID: 199
			private List<JSONNode>.Enumerator m_Array;

			// Token: 0x02000030 RID: 48
			private enum Type
			{
				// Token: 0x040000C9 RID: 201
				None,
				// Token: 0x040000CA RID: 202
				Array,
				// Token: 0x040000CB RID: 203
				Object
			}
		}
	}
}
