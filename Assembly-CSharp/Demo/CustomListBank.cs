using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Demo
{
	// Token: 0x02000269 RID: 617
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class CustomListBank : LoopListBankBase
	{
		// Token: 0x06003385 RID: 13189 RVA: 0x0018F5AA File Offset: 0x0018D7AA
		public virtual int gij()
		{
			return this.oaf.Count;
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x0018F5B8 File Offset: 0x0018D7B8
		public override Vector2 fgt(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x0018F5DC File Offset: 0x0018D7DC
		public override List<io> fgj()
		{
			this.oaf.Clear();
			for (int i = 0; i < this.lmb.Count; i++)
			{
				io io = new io();
				io.lmj = this.lmb[i];
				io.lmk = Guid.NewGuid().ToString();
				this.oaf.Add(io);
			}
			return this.oaf;
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x0018F654 File Offset: 0x0018D854
		public void hsx(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oaf.Add(io);
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x0018F693 File Offset: 0x0018D893
		public override void fgn(List<io> a)
		{
			this.oaf = a;
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x0018F69C File Offset: 0x0018D89C
		public void fgp(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oaf.Add(io);
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x0018F5AA File Offset: 0x0018D7AA
		public virtual int fcn()
		{
			return this.oaf.Count;
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x0018F6DB File Offset: 0x0018D8DB
		public void cyi(List<int> a)
		{
			this.lmb = a;
			this.fgj();
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x0018F6EC File Offset: 0x0018D8EC
		public virtual Vector2 fow(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x0018F710 File Offset: 0x0018D910
		public virtual io fff(int a)
		{
			if (this.oaf.Count == 0)
			{
				return new io();
			}
			a %= this.oaf.Count;
			if (a < 0)
			{
				a += this.oaf.Count;
			}
			return this.oaf[a];
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x0018F6DB File Offset: 0x0018D8DB
		public void fgr(List<int> a)
		{
			this.lmb = a;
			this.fgj();
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x0018F693 File Offset: 0x0018D893
		public virtual void gbx(List<io> a)
		{
			this.oaf = a;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x0018F762 File Offset: 0x0018D962
		public virtual List<io> nes()
		{
			return this.oaf;
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x0018F693 File Offset: 0x0018D893
		public virtual void omt(List<io> a)
		{
			this.oaf = a;
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x0018F76C File Offset: 0x0018D96C
		public virtual Vector2 gjs(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x0018F790 File Offset: 0x0018D990
		public virtual List<io> ehz()
		{
			this.oaf.Clear();
			for (int i = 0; i < this.lmb.Count; i++)
			{
				io io = new io();
				io.lmj = this.lmb[i];
				io.lmk = Guid.NewGuid().ToString();
				this.oaf.Add(io);
			}
			return this.oaf;
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x0018F6DB File Offset: 0x0018D8DB
		public void kyz(List<int> a)
		{
			this.lmb = a;
			this.fgj();
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x0018F693 File Offset: 0x0018D893
		public virtual void leg(List<io> a)
		{
			this.oaf = a;
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x0018F5AA File Offset: 0x0018D7AA
		public override int fgk()
		{
			return this.oaf.Count;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x0018F762 File Offset: 0x0018D962
		public override List<io> fgm()
		{
			return this.oaf;
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x0018F808 File Offset: 0x0018DA08
		public int gqh(string a)
		{
			if (string.IsNullOrEmpty(a))
			{
				return -1;
			}
			for (int i = 0; i < this.oaf.Count; i++)
			{
				if (this.oaf[i].lmk == a)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x0018F851 File Offset: 0x0018DA51
		public virtual int dhj(int a)
		{
			return Mathf.Abs((int)this.fgl(a).lmj) % 3;
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x0018F86B File Offset: 0x0018DA6B
		public void gwm(int a)
		{
			if (this.oaf.Count <= a)
			{
				return;
			}
			this.oaf.RemoveAt(a);
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x0018F888 File Offset: 0x0018DA88
		public int fgo(string a)
		{
			if (string.IsNullOrEmpty(a))
			{
				return -1;
			}
			for (int i = 0; i < this.oaf.Count; i++)
			{
				if (this.oaf[i].lmk == a)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x0018F8D4 File Offset: 0x0018DAD4
		public virtual Vector2 yh(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x0018F851 File Offset: 0x0018DA51
		public virtual int fxj(int a)
		{
			return Mathf.Abs((int)this.fgl(a).lmj) % 3;
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x0018F8F8 File Offset: 0x0018DAF8
		public void ecu(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oaf.Add(io);
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x0018F938 File Offset: 0x0018DB38
		public int ksm(string a)
		{
			if (string.IsNullOrEmpty(a))
			{
				return -1;
			}
			for (int i = 0; i < this.oaf.Count; i++)
			{
				if (this.oaf[i].lmk == a)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x0018F6DB File Offset: 0x0018D8DB
		public void hse(List<int> a)
		{
			this.lmb = a;
			this.fgj();
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x0018F86B File Offset: 0x0018DA6B
		public void nrh(int a)
		{
			if (this.oaf.Count <= a)
			{
				return;
			}
			this.oaf.RemoveAt(a);
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x0018F984 File Offset: 0x0018DB84
		public void nkw(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oaf.Add(io);
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x0018F9C4 File Offset: 0x0018DBC4
		public virtual List<io> hqv()
		{
			this.oaf.Clear();
			for (int i = 0; i < this.lmb.Count; i++)
			{
				io io = new io();
				io.lmj = this.lmb[i];
				io.lmk = Guid.NewGuid().ToString();
				this.oaf.Add(io);
			}
			return this.oaf;
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x0018FA3C File Offset: 0x0018DC3C
		public void fua(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oaf.Add(io);
		}

		// Token: 0x060033A6 RID: 13222 RVA: 0x0018F86B File Offset: 0x0018DA6B
		public void odf(int a)
		{
			if (this.oaf.Count <= a)
			{
				return;
			}
			this.oaf.RemoveAt(a);
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x0018FB21 File Offset: 0x0018DD21
		// (set) Token: 0x060033A7 RID: 13223 RVA: 0x0018FA7B File Offset: 0x0018DC7B
		private List<io> oaf
		{
			get
			{
				if (this.lmc == null)
				{
					this.lmc = new List<io>();
					this.lmc = this.fgj();
				}
				return this.lmc;
			}
			set
			{
				this.lmc = value;
			}
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x0018F851 File Offset: 0x0018DA51
		public override int fgs(int a)
		{
			return Mathf.Abs((int)this.fgl(a).lmj) % 3;
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x0018FA84 File Offset: 0x0018DC84
		public override io fgl(int a)
		{
			if (this.oaf.Count == 0)
			{
				return new io();
			}
			a %= this.oaf.Count;
			if (a < 0)
			{
				a += this.oaf.Count;
			}
			return this.oaf[a];
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x0018FAD8 File Offset: 0x0018DCD8
		public int chk(string a)
		{
			if (string.IsNullOrEmpty(a))
			{
				return -1;
			}
			for (int i = 0; i < this.oaf.Count; i++)
			{
				if (this.oaf[i].lmk == a)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x0018FA7B File Offset: 0x0018DC7B
		private void ftu(List<io> a)
		{
			this.lmc = a;
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x0018F693 File Offset: 0x0018D893
		public virtual void dvv(List<io> a)
		{
			this.oaf = a;
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x0018F851 File Offset: 0x0018DA51
		public virtual int jrn(int a)
		{
			return Mathf.Abs((int)this.fgl(a).lmj) % 3;
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x0018F86B File Offset: 0x0018DA6B
		public void fgq(int a)
		{
			if (this.oaf.Count <= a)
			{
				return;
			}
			this.oaf.RemoveAt(a);
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x0018FC48 File Offset: 0x0018DE48
		public virtual io hay(int a)
		{
			if (this.oaf.Count == 0)
			{
				return new io();
			}
			a %= this.oaf.Count;
			if (a < 0)
			{
				a += this.oaf.Count;
			}
			return this.oaf[a];
		}

		// Token: 0x04000F1B RID: 3867
		private List<int> lmb = new List<int>
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12, 13, 14, 15, 16, 17, 18, 19, 20
		};

		// Token: 0x04000F1C RID: 3868
		private List<io> lmc;

		// Token: 0x04000F1D RID: 3869
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public List<Vector2> m_CellSizes = new List<Vector2>
		{
			new Vector2(120f, 120f),
			new Vector2(170f, 120f),
			new Vector2(220f, 120f)
		};
	}
}
