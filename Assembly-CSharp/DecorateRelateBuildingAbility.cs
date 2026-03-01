using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C2 RID: 194
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateRelateBuildingAbility : DecorateController
{
	// Token: 0x06000EAC RID: 3756 RVA: 0x0008FBC9 File Offset: 0x0008DDC9
	public virtual void btr()
	{
		this.bvd();
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0008FBD1 File Offset: 0x0008DDD1
	public virtual void iyn(Vector3 position)
	{
		base.PlaceBuilding(position);
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0008FBDC File Offset: 0x0008DDDC
	public void bxb()
	{
		if (string.IsNullOrEmpty(this.nsm) || string.IsNullOrEmpty(this.nsn))
		{
			Debug.LogError(a.gjc() + this.nsm + a.gek() + this.nsn);
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			if (!(gameObject == null))
			{
				BuildingController component = gameObject.GetComponent<BuildingController>();
				if (!(component == null) && component.buildingUnit != null && (this.nsl == a.gjd() || (!string.IsNullOrEmpty(this.nsl) && component.buildingUnit.id == int.Parse(this.nsl))))
				{
					foreach (string text in component.buildingUnit.residents)
					{
						DecorateRelateBuildingAbility.cw cw = new DecorateRelateBuildingAbility.cw();
						cw.jys = this;
						if (!(TownMng.kli.czl(text) != null))
						{
							HeroManager heroManager = TownMng.kli.czk(text);
							if (!(heroManager == null) && heroManager.heroUnit != null)
							{
								cw.jyr = this.data.id.ToString();
								if (heroManager.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(cw.bww)) != null)
								{
									heroManager.blz(new SpecialAbility(this.nsm, float.Parse(this.nsn), int.Parse(this.data.lv.ToString()), this.nso, cw.jyr));
								}
							}
						}
					}
				}
			}
		}
		this.jyt.Clear();
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component2 = gameObject2.GetComponent<BuildingController>();
			if (component2 != null && component2.buildingUnit != null)
			{
				float num = Vector3.Distance(base.transform.position, component2.transform.position);
				string text2 = this.data.clw()[0];
				if (string.IsNullOrEmpty(text2))
				{
					Debug.LogError(a.gje());
				}
				else
				{
					bool flag = num <= float.Parse(text2);
					bool flag2 = this.nsl == a.gjd() || (!string.IsNullOrEmpty(this.nsl) && component2.buildingUnit.id == int.Parse(this.nsl));
					if (flag && flag2)
					{
						this.jyt.Add(component2);
					}
				}
			}
		}
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0008991A File Offset: 0x00087B1A
	private string oll()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x0008FF18 File Offset: 0x0008E118
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
		this.bve();
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0008FF28 File Offset: 0x0008E128
	public override void bve()
	{
		if (string.IsNullOrEmpty(this.nsm) || string.IsNullOrEmpty(this.nsn))
		{
			return;
		}
		foreach (BuildingController buildingController in this.jyt)
		{
			if (!(buildingController == null) && buildingController.buildingUnit != null)
			{
				foreach (string text in buildingController.buildingUnit.residents)
				{
					HeroManager heroManager = TownMng.kli.czk(text);
					if (!(heroManager == null))
					{
						string text2 = this.data.id.ToString();
						heroManager.blz(new SpecialAbility(this.nsm, float.Parse(this.nsn), int.Parse(this.data.lv.ToString()), this.nso, text2));
					}
				}
			}
		}
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0008FBC9 File Offset: 0x0008DDC9
	public virtual void dvh()
	{
		this.bvd();
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0008FBD1 File Offset: 0x0008DDD1
	public virtual void lqm(Vector3 position)
	{
		base.PlaceBuilding(position);
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00090050 File Offset: 0x0008E250
	public virtual void jag()
	{
		this.bve();
		this.bxb();
		if (string.IsNullOrEmpty(this.nsm) || string.IsNullOrEmpty(this.nsn))
		{
			Debug.LogError(a.gjf() + this.nsm + a.gjg() + this.nsn);
			return;
		}
		foreach (BuildingController buildingController in this.jyt)
		{
			if (!(buildingController == null) && buildingController.buildingUnit != null)
			{
				foreach (string text in buildingController.buildingUnit.residents)
				{
					HeroManager heroManager = TownMng.kli.czk(text);
					if (!(heroManager == null))
					{
						string text2 = this.data.id.ToString();
						heroManager.bly(new SpecialAbility(this.nsm, float.Parse(this.nsn), int.Parse(this.data.lv.ToString()), this.nso, text2));
					}
				}
			}
		}
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x000901A4 File Offset: 0x0008E3A4
	public override void xx(Vector3 a)
	{
		base.xx(a);
		this.bvf();
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0008FBD1 File Offset: 0x0008DDD1
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void PlaceBuilding(Vector3 position)
	{
		base.PlaceBuilding(position);
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void bvi()
	{
		base.Update();
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0008B74B File Offset: 0x0008994B
	private string nsm
	{
		get
		{
			return this.data.clw()[2];
		}
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x0008FF18 File Offset: 0x0008E118
	public virtual void icb()
	{
		base.RecycleBuilding();
		this.bve();
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0008FBC9 File Offset: 0x0008DDC9
	public virtual void lyt()
	{
		this.bvd();
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void dr()
	{
		base.Update();
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x0008FBD1 File Offset: 0x0008DDD1
	public virtual void dft(Vector3 position)
	{
		base.PlaceBuilding(position);
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0008B74B File Offset: 0x0008994B
	private string hoq()
	{
		return this.data.clw()[2];
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string nsn
	{
		get
		{
			return this.data.clw()[3];
		}
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0008B74B File Offset: 0x0008994B
	private string jps()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0008FBD1 File Offset: 0x0008DDD1
	public virtual void kbf(Vector3 position)
	{
		base.PlaceBuilding(position);
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0008FBC9 File Offset: 0x0008DDC9
	public override void bvf()
	{
		this.bvd();
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void jnn()
	{
		base.Update();
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x000901C8 File Offset: 0x0008E3C8
	public override void bvd()
	{
		this.bve();
		this.bxb();
		if (string.IsNullOrEmpty(this.nsm) || string.IsNullOrEmpty(this.nsn))
		{
			Debug.LogError(a.gjh() + this.nsm + a.gek() + this.nsn);
			return;
		}
		foreach (BuildingController buildingController in this.jyt)
		{
			if (!(buildingController == null) && buildingController.buildingUnit != null)
			{
				foreach (string text in buildingController.buildingUnit.residents)
				{
					HeroManager heroManager = TownMng.kli.czk(text);
					if (!(heroManager == null))
					{
						string text2 = this.data.id.ToString();
						heroManager.bly(new SpecialAbility(this.nsm, float.Parse(this.nsn), int.Parse(this.data.lv.ToString()), this.nso, text2));
					}
				}
			}
		}
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void lyh()
	{
		base.Update();
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0008B74B File Offset: 0x0008994B
	private string deu()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0008FBC9 File Offset: 0x0008DDC9
	public virtual void eyd()
	{
		this.bvd();
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x000901A4 File Offset: 0x0008E3A4
	public virtual void dqb(Vector3 a)
	{
		base.xx(a);
		this.bvf();
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0009031C File Offset: 0x0008E51C
	public override void ya()
	{
		if (string.IsNullOrEmpty(this.nsm) || string.IsNullOrEmpty(this.nsn))
		{
			return;
		}
		foreach (BuildingController buildingController in this.jyt)
		{
			if (!(buildingController == null) && buildingController.buildingUnit != null)
			{
				foreach (string text in buildingController.buildingUnit.residents)
				{
					HeroManager heroManager = TownMng.kli.czk(text);
					if (!(heroManager == null))
					{
						string text2 = this.data.id.ToString();
						heroManager.blz(new SpecialAbility(this.nsm, float.Parse(this.nsn), int.Parse(this.data.lv.ToString()), this.nso, text2));
					}
				}
			}
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0008E838 File Offset: 0x0008CA38
	private string nso
	{
		get
		{
			return this.data.clw()[4];
		}
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x0008F550 File Offset: 0x0008D750
	public virtual void fjv(DecorateData a, bool b = true)
	{
		base.bux(a, b);
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0008991A File Offset: 0x00087B1A
	private string nsl
	{
		get
		{
			return this.data.clw()[1];
		}
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x0008F550 File Offset: 0x0008D750
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
	}

	// Token: 0x0400043C RID: 1084
	private List<BuildingController> jyt = new List<BuildingController>();

	// Token: 0x020000C3 RID: 195
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cw
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x00090444 File Offset: 0x0008E644
		internal bool lul(SpecialAbility a)
		{
			return this.jys.nsm == a.id && a.sourceId == this.jyr;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00090444 File Offset: 0x0008E644
		internal bool nso(SpecialAbility a)
		{
			return this.jys.nsm == a.id && a.sourceId == this.jyr;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00090444 File Offset: 0x0008E644
		internal bool bww(SpecialAbility a)
		{
			return this.jys.nsm == a.id && a.sourceId == this.jyr;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00090444 File Offset: 0x0008E644
		internal bool fkf(SpecialAbility a)
		{
			return this.jys.nsm == a.id && a.sourceId == this.jyr;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00090444 File Offset: 0x0008E644
		internal bool lrx(SpecialAbility a)
		{
			return this.jys.nsm == a.id && a.sourceId == this.jyr;
		}

		// Token: 0x0400043D RID: 1085
		public string jyr;

		// Token: 0x0400043E RID: 1086
		public DecorateRelateBuildingAbility jys;
	}
}
