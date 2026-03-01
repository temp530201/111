using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Demo
{
	// Token: 0x0200026F RID: 623
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class LoopListBank : LoopListBankBase
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060033E2 RID: 13282 RVA: 0x00190C9F File Offset: 0x0018EE9F
		// (set) Token: 0x060033E9 RID: 13289 RVA: 0x00190CD6 File Offset: 0x0018EED6
		private List<io> oag
		{
			get
			{
				if (this.lmm == null)
				{
					this.lmm = new List<io>();
					this.lmm = this.fgj();
				}
				return this.lmm;
			}
			set
			{
				this.lmm = value;
			}
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x00190CC6 File Offset: 0x0018EEC6
		public void bhr(List<int> a)
		{
			this.lml = a;
			this.fgj();
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x00190CC6 File Offset: 0x0018EEC6
		public void hvc(List<int> a)
		{
			this.lml = a;
			this.fgj();
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x00190CD6 File Offset: 0x0018EED6
		private void eng(List<io> a)
		{
			this.lmm = a;
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x00190CDF File Offset: 0x0018EEDF
		public virtual List<io> kz()
		{
			return this.oag;
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x00190CE8 File Offset: 0x0018EEE8
		public override Vector2 fgt(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x00190D09 File Offset: 0x0018EF09
		public override int fgk()
		{
			return this.oag.Count;
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x00190D16 File Offset: 0x0018EF16
		public virtual void kla(List<io> a)
		{
			this.oag = a;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x00190D1F File Offset: 0x0018EF1F
		public override io fgl(int a)
		{
			if (this.oag.Count <= a)
			{
				return new io();
			}
			return this.oag[a];
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x00109AAD File Offset: 0x00107CAD
		public virtual int fz(int a)
		{
			return 0;
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x00109AAD File Offset: 0x00107CAD
		public override int fgs(int a)
		{
			return 0;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x00190D44 File Offset: 0x0018EF44
		public void fhc(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oag.Add(io);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x00190D84 File Offset: 0x0018EF84
		public virtual Vector2 jcn(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x00190CDF File Offset: 0x0018EEDF
		public override List<io> fgm()
		{
			return this.oag;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x00190C9F File Offset: 0x0018EE9F
		private List<io> grv()
		{
			if (this.lmm == null)
			{
				this.lmm = new List<io>();
				this.lmm = this.fgj();
			}
			return this.lmm;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x00190D09 File Offset: 0x0018EF09
		public virtual int lvr()
		{
			return this.oag.Count;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x00190DA8 File Offset: 0x0018EFA8
		public virtual Vector2 ejt(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x00190CD6 File Offset: 0x0018EED6
		private void oar(List<io> a)
		{
			this.lmm = a;
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x00190D09 File Offset: 0x0018EF09
		public virtual int ext()
		{
			return this.oag.Count;
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x00190D09 File Offset: 0x0018EF09
		public virtual int brk()
		{
			return this.oag.Count;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x00190DC9 File Offset: 0x0018EFC9
		public void hyz(int a)
		{
			if (this.oag.Count <= a)
			{
				return;
			}
			this.oag.RemoveAt(a);
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x00190DC9 File Offset: 0x0018EFC9
		public void fhd(int a)
		{
			if (this.oag.Count <= a)
			{
				return;
			}
			this.oag.RemoveAt(a);
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x00190DE8 File Offset: 0x0018EFE8
		public void dlp(object a)
		{
			io io = new io();
			io.lmj = a;
			io.lmk = Guid.NewGuid().ToString();
			this.oag.Add(io);
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x00190CDF File Offset: 0x0018EEDF
		public virtual List<io> kxd()
		{
			return this.oag;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x00190D1F File Offset: 0x0018EF1F
		public virtual io @in(int a)
		{
			if (this.oag.Count <= a)
			{
				return new io();
			}
			return this.oag[a];
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x00190DC9 File Offset: 0x0018EFC9
		public void ldr(int a)
		{
			if (this.oag.Count <= a)
			{
				return;
			}
			this.oag.RemoveAt(a);
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x00190E28 File Offset: 0x0018F028
		public virtual Vector2 fqe(int a)
		{
			int num = this.fgs(a);
			return this.m_CellSizes[num];
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x00190D16 File Offset: 0x0018EF16
		public override void fgn(List<io> a)
		{
			this.oag = a;
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x00109AAD File Offset: 0x00107CAD
		public virtual int naw(int a)
		{
			return 0;
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x00190E4C File Offset: 0x0018F04C
		public override List<io> fgj()
		{
			this.oag.Clear();
			for (int i = 0; i < this.lml.Count; i++)
			{
				io io = new io();
				io.lmj = this.lml[i];
				io.lmk = Guid.NewGuid().ToString();
				this.oag.Add(io);
			}
			return this.oag;
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x00190C9F File Offset: 0x0018EE9F
		private List<io> jrz()
		{
			if (this.lmm == null)
			{
				this.lmm = new List<io>();
				this.lmm = this.fgj();
			}
			return this.lmm;
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x00190EC4 File Offset: 0x0018F0C4
		public int fhb(string a)
		{
			if (string.IsNullOrEmpty(a))
			{
				return -1;
			}
			for (int i = 0; i < this.oag.Count; i++)
			{
				if (this.oag[i].lmk == a)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x00109AAD File Offset: 0x00107CAD
		public virtual int blw(int a)
		{
			return 0;
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x00190CC6 File Offset: 0x0018EEC6
		public void fhe(List<int> a)
		{
			this.lml = a;
			this.fgj();
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x00190CD6 File Offset: 0x0018EED6
		private void byw(List<io> a)
		{
			this.lmm = a;
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x00190D16 File Offset: 0x0018EF16
		public virtual void fpx(List<io> a)
		{
			this.oag = a;
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x00190D1F File Offset: 0x0018EF1F
		public virtual io sm(int a)
		{
			if (this.oag.Count <= a)
			{
				return new io();
			}
			return this.oag[a];
		}

		// Token: 0x04000F2F RID: 3887
		private List<int> lml = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

		// Token: 0x04000F30 RID: 3888
		private List<io> lmm;

		// Token: 0x04000F31 RID: 3889
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public List<Vector2> m_CellSizes = new List<Vector2>
		{
			new Vector2(120f, 120f),
			new Vector2(170f, 120f),
			new Vector2(220f, 120f)
		};
	}
}
