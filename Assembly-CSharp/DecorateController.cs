using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B9 RID: 185
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateController : MonoBehaviour, cu
{
	// Token: 0x06000DBD RID: 3517 RVA: 0x0008D458 File Offset: 0x0008B658
	public virtual void bvo()
	{
		AudioManager.nou.vh(a.bkm(), 1f, null);
		this.bwb();
		this.bwd();
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x0008D48E File Offset: 0x0008B68E
	public void dvi()
	{
		this.jyl.SetFloat(a.gey(), -4458f);
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x0008D4A8 File Offset: 0x0008B6A8
	public virtual void bux(DecorateData a, bool b = true)
	{
		this.data = a;
		this.jyl = this.sprite.GetComponent<SpriteRenderer>().material;
		this.animatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.animatorHelp.krl = base.GetComponent<Animator>();
		if (a.is_build && b)
		{
			this.bvd();
			Debug.Log(a.gez() + MainController.kfg.i18N_Controller.dhe(a.nuf, null) + a.gfa());
		}
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x0008D52E File Offset: 0x0008B72E
	public void lzg()
	{
		this.ya();
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x000899FA File Offset: 0x00087BFA
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public virtual void RecycleBuilding()
	{
		this.bve();
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x0008D536 File Offset: 0x0008B736
	public dk xy()
	{
		return dk.Decorate;
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void hyk(GameObject a)
	{
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x0008D539 File Offset: 0x0008B739
	public void ixp()
	{
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().epa(this);
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x0008D550 File Offset: 0x0008B750
	public void jrc()
	{
		this.jyl.SetFloat(a.gfb(), 1875f);
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void cgq()
	{
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void myd()
	{
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void lqj()
	{
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void fhi()
	{
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0008D536 File Offset: 0x0008B736
	public dk jew()
	{
		return dk.Decorate;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0008D567 File Offset: 0x0008B767
	public void yb()
	{
		this.jyl.SetFloat(a.mr(), 0f);
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void beb()
	{
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void obi()
	{
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x0008D580 File Offset: 0x0008B780
	public virtual void gfe(Vector3 position)
	{
		base.transform.position = position;
		this.data.is_build = true;
		this.data.build_pos = position;
		TownMng.kli.decorates.Add(base.gameObject);
		TownMng.kli.daj(base.gameObject);
		this.bvd();
		SteamAchievementMng.Instance.dms(this.data.id.ToString());
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0008D5F6 File Offset: 0x0008B7F6
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public virtual void DestroySelf()
	{
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.decorates.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x0008D52E File Offset: 0x0008B72E
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		this.ya();
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x0008D52E File Offset: 0x0008B72E
	public void esk()
	{
		this.ya();
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x0008D62C File Offset: 0x0008B82C
	public virtual void bla(Vector3 position)
	{
		base.transform.position = position;
		this.data.is_build = true;
		this.data.build_pos = position;
		TownMng.kli.decorates.Add(base.gameObject);
		TownMng.kli.daj(base.gameObject);
		this.bvd();
		SteamAchievementMng.Instance.dms(this.data.id.ToString());
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x000899FA File Offset: 0x00087BFA
	public virtual void duj()
	{
		this.bve();
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x0008D539 File Offset: 0x0008B739
	public void bwd()
	{
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().epa(this);
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x0008D6A2 File Offset: 0x0008B8A2
	public virtual void xx(Vector3 a)
	{
		base.transform.position = a;
		this.data.build_pos = a;
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x0008D6BC File Offset: 0x0008B8BC
	public void joq()
	{
		this.jyl.SetFloat(a.gfc(), 6915f);
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void dfl()
	{
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0008D6A2 File Offset: 0x0008B8A2
	public virtual void gqm(Vector3 a)
	{
		base.transform.position = a;
		this.data.build_pos = a;
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0008D6D3 File Offset: 0x0008B8D3
	public virtual void bwb()
	{
		gi.dtl(base.gameObject, a.bcb());
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void glg(GameObject a)
	{
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void iik()
	{
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void mly()
	{
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x0008D6E5 File Offset: 0x0008B8E5
	public void mek()
	{
		this.jyl.SetFloat(a.gfd(), -9232f);
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x0008D6FC File Offset: 0x0008B8FC
	public string bwc(int a)
	{
		string[] array = this.data.clw();
		if (a == 0)
		{
			return array[0];
		}
		if (a == 1)
		{
			return array[1];
		}
		if (a == 2)
		{
			return array[2];
		}
		if (a == 3)
		{
			return array[3];
		}
		return a.gfe();
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x0008D739 File Offset: 0x0008B939
	public virtual void jvl()
	{
		gi.dtl(base.gameObject, a.gff());
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x0008D74C File Offset: 0x0008B94C
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public virtual void PlaceBuilding(Vector3 position)
	{
		base.transform.position = position;
		this.data.is_build = true;
		this.data.build_pos = position;
		TownMng.kli.decorates.Add(base.gameObject);
		TownMng.kli.daj(base.gameObject);
		this.bvd();
		SteamAchievementMng.Instance.dms(this.data.id.ToString());
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void jnd()
	{
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0008D7C2 File Offset: 0x0008B9C2
	public void ya()
	{
		this.jyl.SetFloat(a.mr(), 1f);
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x0008D6A2 File Offset: 0x0008B8A2
	public virtual void ikt(Vector3 a)
	{
		base.transform.position = a;
		this.data.build_pos = a;
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x0008D7D9 File Offset: 0x0008B9D9
	public void xw(float a)
	{
		this.sprite.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, a);
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x0008D800 File Offset: 0x0008BA00
	public virtual void nfe(DecorateData a, bool b = true)
	{
		this.data = a;
		this.jyl = this.sprite.GetComponent<SpriteRenderer>().material;
		this.animatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.animatorHelp.krl = base.GetComponent<Animator>();
		if (a.is_build && b)
		{
			this.bvd();
			Debug.Log(a.gfg() + MainController.kfg.i18N_Controller.dhe(a.nuf, null) + a.gfh());
		}
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void xz()
	{
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void jog(GameObject a)
	{
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void bwa(GameObject a)
	{
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void bvd()
	{
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x0008D888 File Offset: 0x0008BA88
	public virtual void ggh(DecorateData a, bool b = true)
	{
		this.data = a;
		this.jyl = this.sprite.GetComponent<SpriteRenderer>().material;
		this.animatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.animatorHelp.krl = base.GetComponent<Animator>();
		if (a.is_build && b)
		{
			this.bvd();
			Debug.Log(a.gfi() + MainController.kfg.i18N_Controller.dhe(a.nuf, null) + a.gfj());
		}
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x0008D90E File Offset: 0x0008BB0E
	public void dih()
	{
		this.yb();
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0008D6A2 File Offset: 0x0008B8A2
	public virtual void oen(Vector3 a)
	{
		base.transform.position = a;
		this.data.build_pos = a;
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0008D918 File Offset: 0x0008BB18
	public virtual void kqy(Vector3 position)
	{
		base.transform.position = position;
		this.data.is_build = true;
		this.data.build_pos = position;
		TownMng.kli.decorates.Add(base.gameObject);
		TownMng.kli.daj(base.gameObject);
		this.bvd();
		SteamAchievementMng.Instance.dms(this.data.id.ToString());
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public virtual void Update()
	{
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0008D52E File Offset: 0x0008B72E
	public void jlm()
	{
		this.ya();
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0008D5F6 File Offset: 0x0008B7F6
	public virtual void fei()
	{
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.decorates.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0008D539 File Offset: 0x0008B739
	public void gza()
	{
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().epa(this);
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0008D990 File Offset: 0x0008BB90
	public virtual void nld(DecorateData a, bool b = true)
	{
		this.data = a;
		this.jyl = this.sprite.GetComponent<SpriteRenderer>().material;
		this.animatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.animatorHelp.krl = base.GetComponent<Animator>();
		if (a.is_build && b)
		{
			this.bvd();
			Debug.Log(a.gfk() + MainController.kfg.i18N_Controller.dhe(a.nuf, null) + a.gfl());
		}
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0008D5F6 File Offset: 0x0008B7F6
	public virtual void bpb()
	{
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.decorates.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0008D90E File Offset: 0x0008BB0E
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		this.yb();
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0008DA16 File Offset: 0x0008BC16
	public virtual void mem()
	{
		gi.dtl(base.gameObject, a.gfm());
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0008DA28 File Offset: 0x0008BC28
	public virtual void mwe(DecorateData a, bool b = true)
	{
		this.data = a;
		this.jyl = this.sprite.GetComponent<SpriteRenderer>().material;
		this.animatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.animatorHelp.krl = base.GetComponent<Animator>();
		if (a.is_build && b)
		{
			this.bvd();
			Debug.Log(a.gfn() + MainController.kfg.i18N_Controller.dhe(a.nuf, null) + a.gfo());
		}
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0008DAB0 File Offset: 0x0008BCB0
	public virtual void dei()
	{
		AudioManager.nou.vh(a.gfp(), 9518f, null);
		this.bwb();
		this.bwd();
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void nxw()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x0008D5F6 File Offset: 0x0008B7F6
	public virtual void cyg()
	{
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.decorates.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0008D536 File Offset: 0x0008B736
	public dk cg()
	{
		return dk.Decorate;
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0008D90E File Offset: 0x0008BB0E
	public void kgz()
	{
		this.yb();
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void bve()
	{
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x0008DAE6 File Offset: 0x0008BCE6
	public void gsw()
	{
		this.jyl.SetFloat(a.gfq(), 9063f);
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0008D5F6 File Offset: 0x0008B7F6
	public virtual void bhm()
	{
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.decorates.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0400042C RID: 1068
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateData data;

	// Token: 0x0400042D RID: 1069
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject sprite;

	// Token: 0x0400042E RID: 1070
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil animatorHelp;

	// Token: 0x0400042F RID: 1071
	private Material jyl;
}
