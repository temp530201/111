using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000172 RID: 370
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarBossHp : MonoBehaviour
{
	// Token: 0x06001DE7 RID: 7655 RVA: 0x000F4F45 File Offset: 0x000F3145
	private void lix()
	{
		this.dgl();
	}

	// Token: 0x06001DE8 RID: 7656 RVA: 0x000F4F50 File Offset: 0x000F3150
	public void ql()
	{
		this.slider.value = this.monster.GetComponent<MonsterManager>().monsterUnit.hp / this.monster.GetComponent<MonsterManager>().monsterUnit.maxHp;
		if (this.monster == null || this.monster.GetComponent<MonsterManager>().monsterUnit.hp <= 8040f)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x000F4F45 File Offset: 0x000F3145
	private void nou()
	{
		this.dgl();
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x000F4F45 File Offset: 0x000F3145
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.dgl();
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x000F4FC8 File Offset: 0x000F31C8
	public void fbe()
	{
		if (this.monster != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.monster.transform.Find(a.nay()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x000F5038 File Offset: 0x000F3238
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.monster != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.monster.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x000F4F45 File Offset: 0x000F3145
	private void ccd()
	{
		this.dgl();
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x000F50A8 File Offset: 0x000F32A8
	public void goi(GameObject a)
	{
		this.monster = a;
		this.slider.value = a.GetComponent<MonsterManager>().monsterUnit.hp / a.GetComponent<MonsterManager>().monsterUnit.maxHp;
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000F50E0 File Offset: 0x000F32E0
	public void hvx()
	{
		this.slider.value = this.monster.GetComponent<MonsterManager>().monsterUnit.hp / this.monster.GetComponent<MonsterManager>().monsterUnit.maxHp;
		if (this.monster == null || this.monster.GetComponent<MonsterManager>().monsterUnit.hp <= -2904f)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x000F5158 File Offset: 0x000F3358
	public void nfa()
	{
		if (this.monster != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.monster.transform.Find(a.naz()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x000F51C8 File Offset: 0x000F33C8
	public void dgl()
	{
		this.slider.value = this.monster.GetComponent<MonsterManager>().monsterUnit.hp / this.monster.GetComponent<MonsterManager>().monsterUnit.maxHp;
		if (this.monster == null || this.monster.GetComponent<MonsterManager>().monsterUnit.hp <= 0f)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x000F50A8 File Offset: 0x000F32A8
	public void dqz(GameObject a)
	{
		this.monster = a;
		this.slider.value = a.GetComponent<MonsterManager>().monsterUnit.hp / a.GetComponent<MonsterManager>().monsterUnit.maxHp;
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x000F5240 File Offset: 0x000F3440
	public void sw()
	{
		if (this.monster != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.monster.transform.Find(a.nba()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x000F4F45 File Offset: 0x000F3145
	private void gxz()
	{
		this.dgl();
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x000F50A8 File Offset: 0x000F32A8
	public void dgk(GameObject a)
	{
		this.monster = a;
		this.slider.value = a.GetComponent<MonsterManager>().monsterUnit.hp / a.GetComponent<MonsterManager>().monsterUnit.maxHp;
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x000F52B0 File Offset: 0x000F34B0
	public void djb()
	{
		if (this.monster != null)
		{
			base.transform.position = ZZTool.dxm(base.transform, this.monster.transform.Find(a.nbb()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040008C6 RID: 2246
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monster;

	// Token: 0x040008C7 RID: 2247
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Slider slider;
}
