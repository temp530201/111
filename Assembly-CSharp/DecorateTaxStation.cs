using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C8 RID: 200
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateTaxStation : DecorateController
{
	// Token: 0x06000F4A RID: 3914 RVA: 0x00093D2C File Offset: 0x00091F2C
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		if (a.monster_bind_guid != null)
		{
			base.Invoke(a.gnq(), 0.1f);
		}
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x00093D50 File Offset: 0x00091F50
	public virtual void kqm(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.bxt(a);
			this.bwb();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gnr(), null), a.gns(), null, -4902f);
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x00093DA4 File Offset: 0x00091FA4
	public virtual void ooh(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.bxt(a);
			this.bwb();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gnt(), null), a.gnu(), null, 8385f);
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00093DF8 File Offset: 0x00091FF8
	public void czy()
	{
		GameObject gameObject = TownMng.kli.czf(this.data.monster_bind_guid);
		if (gameObject != null)
		{
			this.theif = gameObject.GetComponent<MonsterManager>();
		}
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00093E30 File Offset: 0x00092030
	public virtual void cgk()
	{
		this.data.stealTotalCoin = 0;
		this.DestroySelf();
		base.RecycleBuilding();
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x00093E30 File Offset: 0x00092030
	public virtual void hns()
	{
		this.data.stealTotalCoin = 0;
		this.DestroySelf();
		base.RecycleBuilding();
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x00093E4C File Offset: 0x0009204C
	public virtual void kdp(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.bxt(a);
			this.bwb();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gnv(), null), a.gnw(), null, -3612f);
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x00093EA0 File Offset: 0x000920A0
	public void bxt(GameObject a)
	{
		if (this.theif != null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gnx(), null), a.es(), null, 0f);
			return;
		}
		if (!a.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gny(), null), a.es(), null, 0f);
			return;
		}
		if (a != null)
		{
			this.theif = a.GetComponent<MonsterManager>();
			if (this.theif != null)
			{
				this.theif.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 10f, this.theif.transform.position.z);
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gnz(), null), a.eu(), null, 0f);
				this.theif.GetComponent<MonsterTheif>().dfp(this);
				TownMng.kli.townData.cvn();
				SteamAchievementMng.Instance.dmv();
				this.data.monster_bind_guid = this.theif.GetComponent<MonsterManager>().monsterUnit.guid;
				Debug.Log(a.goa() + (1f + float.Parse(this.data.clw()[3]) / 100f).ToString());
				Debug.Log(a.gob());
			}
		}
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x00094050 File Offset: 0x00092250
	public void ilj()
	{
		GameObject gameObject = TownMng.kli.czf(this.data.monster_bind_guid);
		if (gameObject != null)
		{
			this.theif = gameObject.GetComponent<MonsterManager>();
		}
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x00094088 File Offset: 0x00092288
	public override void bwa(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.bxt(a);
			this.bwb();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.goc(), null), a.es(), null, 0f);
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x000940DC File Offset: 0x000922DC
	public void fcu()
	{
		GameObject gameObject = TownMng.kli.czf(this.data.monster_bind_guid);
		if (gameObject != null)
		{
			this.theif = gameObject.GetComponent<MonsterManager>();
		}
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x00093E30 File Offset: 0x00092030
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.data.stealTotalCoin = 0;
		this.DestroySelf();
		base.RecycleBuilding();
	}

	// Token: 0x06000F57 RID: 3927 RVA: 0x00094114 File Offset: 0x00092314
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void DestroySelf()
	{
		if (this.theif != null)
		{
			this.theif.DestroySelf();
		}
		base.DestroySelf();
	}

	// Token: 0x06000F58 RID: 3928 RVA: 0x00094138 File Offset: 0x00092338
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SetTheif()
	{
		GameObject gameObject = TownMng.kli.czf(this.data.monster_bind_guid);
		if (gameObject != null)
		{
			this.theif = gameObject.GetComponent<MonsterManager>();
		}
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x00094114 File Offset: 0x00092314
	public virtual void dfw()
	{
		if (this.theif != null)
		{
			this.theif.DestroySelf();
		}
		base.DestroySelf();
	}

	// Token: 0x06000F5A RID: 3930 RVA: 0x00094170 File Offset: 0x00092370
	public virtual void djm(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.bxt(a);
			this.bwb();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.god(), null), a.goe(), null, 8749f);
	}

	// Token: 0x0400044D RID: 1101
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MonsterManager theif;
}
