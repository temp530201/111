using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200006A RID: 106
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DefenseEgg : HeroManager
{
	// Token: 0x0600061A RID: 1562 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void iql()
	{
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x000417D8 File Offset: 0x0003F9D8
	public virtual void ggg()
	{
		base.bev();
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bew(GameObject a)
	{
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x000417E0 File Offset: 0x0003F9E0
	public void blu(string a)
	{
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		this.heroUnit = new HeroUnit();
		this.heroUnit.id = a.cuz();
		this.heroUnit.level = 1;
		this.heroUnit.quality = a.cva();
		this.heroUnit.guid = Guid.NewGuid().ToString();
		this.heroUnit.heroName = a.cvb();
		float num = (float)TownMng.kli.defenseData.cgp(a).crystal_hp;
		this.heroUnit.hp = num;
		this.heroUnit.isCrystal = true;
		this.egg_sprite.GetComponent<SpriteRenderer>().sprite = this.egg_texture;
		this.beu();
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x000418BF File Offset: 0x0003FABF
	public void beu()
	{
		global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barCrystalHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<pnCrystalHp>().dgm(base.gameObject);
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x000417D8 File Offset: 0x0003F9D8
	public override void bev()
	{
		base.bev();
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bey()
	{
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void ghs()
	{
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x000418F4 File Offset: 0x0003FAF4
	public void ful(string a)
	{
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		this.heroUnit = new HeroUnit();
		this.heroUnit.id = a.cvc();
		this.heroUnit.level = 1;
		this.heroUnit.quality = a.cvd();
		this.heroUnit.guid = Guid.NewGuid().ToString();
		this.heroUnit.heroName = a.cve();
		float num = (float)TownMng.kli.defenseData.cgp(a).crystal_hp;
		this.heroUnit.hp = num;
		this.heroUnit.isCrystal = true;
		this.egg_sprite.GetComponent<SpriteRenderer>().sprite = this.egg_texture;
		this.beu();
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x000419D4 File Offset: 0x0003FBD4
	public void bes(string a)
	{
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		this.heroUnit = new HeroUnit();
		this.heroUnit.id = a.cvf();
		this.heroUnit.level = 1;
		this.heroUnit.quality = a.biu();
		this.heroUnit.guid = Guid.NewGuid().ToString();
		this.heroUnit.heroName = a.cvg();
		float num = (float)TownMng.kli.defenseData.cgp(a).crystal_hp;
		this.heroUnit.hp = num;
		this.heroUnit.isCrystal = true;
		this.egg_sprite.GetComponent<SpriteRenderer>().sprite = this.egg_texture;
		this.beu();
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x00041AB4 File Offset: 0x0003FCB4
	public virtual void buv(float a, float b = 0f, float c = 0f, Vector3 d = default(Vector3))
	{
		this.heroUnit.hp -= a;
		if (this.heroUnit.hp <= -3861f && !this.heroUnit.isDead)
		{
			this.heroUnit.isDead = true;
			this.AnimatorHelp.dsq(a.cvh());
			TownMng.kli.cyy();
			return;
		}
		if (this.heroUnit.hp > -7542f)
		{
			gi.dtl(base.gameObject, a.cvi());
			this.AnimatorHelp.dsq(a.cvj());
			base.Invoke(a.cvk(), 4794f);
		}
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x000418BF File Offset: 0x0003FABF
	public void lmw()
	{
		global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barCrystalHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<pnCrystalHp>().dgm(base.gameObject);
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x000418BF File Offset: 0x0003FABF
	public void lqk()
	{
		global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barCrystalHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<pnCrystalHp>().dgm(base.gameObject);
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void goc()
	{
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void dbw()
	{
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bex(int a)
	{
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x000417D8 File Offset: 0x0003F9D8
	public virtual void bv()
	{
		base.bev();
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x00041B64 File Offset: 0x0003FD64
	public override void bet(float a, float b = 0f, float c = 0f, Vector3 d = default(Vector3))
	{
		this.heroUnit.hp -= a;
		if (this.heroUnit.hp <= 0f && !this.heroUnit.isDead)
		{
			this.heroUnit.isDead = true;
			this.AnimatorHelp.dsq(a.cvl());
			TownMng.kli.cyy();
			return;
		}
		if (this.heroUnit.hp > 0f)
		{
			gi.dtl(base.gameObject, a.cvm());
			this.AnimatorHelp.dsq(a.cvn());
			base.Invoke(a.cvo(), 0.1f);
		}
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void mfl(GameObject a)
	{
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x000418BF File Offset: 0x0003FABF
	public void cdb()
	{
		global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barCrystalHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<pnCrystalHp>().dgm(base.gameObject);
	}

	// Token: 0x040001DD RID: 477
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite egg_texture;

	// Token: 0x040001DE RID: 478
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite egg_texture_damage;

	// Token: 0x040001DF RID: 479
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject egg_sprite;
}
