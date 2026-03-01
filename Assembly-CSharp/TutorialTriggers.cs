using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001D6 RID: 470
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TutorialTriggers : MonoBehaviour
{
	// Token: 0x060025EB RID: 9707 RVA: 0x0012B934 File Offset: 0x00129B34
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (TutorialTriggers.Instance == null)
		{
			TutorialTriggers.Instance = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060025EC RID: 9708 RVA: 0x0012B955 File Offset: 0x00129B55
	private IEnumerator ecr(GameObject a)
	{
		AltarController component = a.GetComponent<AltarController>();
		if (component == null)
		{
			Debug.LogError(a.tdd());
			yield break;
		}
		bool flag = false;
		for (;;)
		{
			yield return new WaitForSeconds(1f);
			TutorialManager.kvu != null;
			if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialCompleted && !flag && !MainController.kfg.saveManager.dln() && TutorialManager.kvu.currentStep != go.ExtraTutorialCompleted && TutorialManager.kvu.currentStep != go.SacrificeStart && TutorialManager.kvu.currentStep != go.GetEgg && TutorialManager.kvu.currentStep != go.Hatch && TutorialManager.kvu.currentStep != go.HatchEnd && component.altarUnit.level >= 1)
			{
				flag = true;
				Debug.Log(a.tde());
				TutorialManager.kvu.isTutorialActive = true;
				TutorialManager.kvu.dzi(go.SacrificeStart);
				TutorialManager.kvu.eah(a.ssq());
			}
		}
		yield break;
	}

	// Token: 0x060025ED RID: 9709 RVA: 0x0012B964 File Offset: 0x00129B64
	public void exk()
	{
		if (this.kwl)
		{
			return;
		}
		BuildingController.OnBuildingUpgraded += TutorialTriggers.<>c.<>9.eby;
		this.kwl = true;
	}

	// Token: 0x060025EE RID: 9710 RVA: 0x0012B99A File Offset: 0x00129B9A
	public void eci()
	{
		if (this.kwh)
		{
			return;
		}
		BuildingController.OnBuildingCompleted += TutorialTriggers.<>c.<>9.ebv;
		this.kwh = true;
		Debug.Log(a.tdf());
	}

	// Token: 0x060025EF RID: 9711 RVA: 0x0012B9DC File Offset: 0x00129BDC
	public void ibm()
	{
		GameObject gameObject = null;
		if (TownMng.kli != null)
		{
			gameObject = TownMng.kli.altar;
		}
		if (gameObject != null)
		{
			this.ech(gameObject);
			this.ecm(gameObject);
			this.ecq(gameObject);
			this.ecn(gameObject);
		}
		else
		{
			Debug.LogError(a.tdg());
		}
		this.eci();
		this.ecj();
		this.eck();
		this.ecl();
		this.ecp();
		this.eco();
		Debug.Log(a.tdh());
	}

	// Token: 0x060025F0 RID: 9712 RVA: 0x0012B964 File Offset: 0x00129B64
	public void ecl()
	{
		if (this.kwl)
		{
			return;
		}
		BuildingController.OnBuildingUpgraded += TutorialTriggers.<>c.<>9.eby;
		this.kwl = true;
	}

	// Token: 0x060025F1 RID: 9713 RVA: 0x0012BA64 File Offset: 0x00129C64
	public void ecm(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tdi());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnHeroRecruited += TutorialTriggers.<>c.<>9.ebz;
		}
	}

	// Token: 0x060025F2 RID: 9714 RVA: 0x0012BABC File Offset: 0x00129CBC
	public void htw(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tdj());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnEggCreated += TutorialTriggers.<>c.<>9.eca;
			Debug.Log(a.tdk());
		}
	}

	// Token: 0x060025F3 RID: 9715 RVA: 0x0012BB1C File Offset: 0x00129D1C
	public void eco()
	{
		EggManager.OnEggPlacedInBuilding += TutorialTriggers.<>c.<>9.ecb;
		Debug.Log(a.tdl());
	}

	// Token: 0x060025F4 RID: 9716 RVA: 0x0012BB4C File Offset: 0x00129D4C
	public void jnj(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tdm());
			return;
		}
		if (this.kwm)
		{
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnAltarAnimComplete += TutorialTriggers.<>c.<>9.ebu;
			this.kwm = true;
			Debug.Log(a.tdn());
		}
	}

	// Token: 0x060025F5 RID: 9717 RVA: 0x0012B964 File Offset: 0x00129B64
	public void bqw()
	{
		if (this.kwl)
		{
			return;
		}
		BuildingController.OnBuildingUpgraded += TutorialTriggers.<>c.<>9.eby;
		this.kwl = true;
	}

	// Token: 0x060025F6 RID: 9718 RVA: 0x0012BBBC File Offset: 0x00129DBC
	public void mdx(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tdo());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnHeroRecruited += TutorialTriggers.<>c.<>9.ebz;
		}
	}

	// Token: 0x060025F7 RID: 9719 RVA: 0x0012BC12 File Offset: 0x00129E12
	public void fae()
	{
		EggManager.OnEggHatched += TutorialTriggers.<>c.<>9.ecc;
		Debug.Log(a.tdp());
	}

	// Token: 0x060025F8 RID: 9720 RVA: 0x0012BC42 File Offset: 0x00129E42
	public void kcc()
	{
		EggManager.OnEggHatched += TutorialTriggers.<>c.<>9.ecc;
		Debug.Log(a.tdq());
	}

	// Token: 0x060025F9 RID: 9721 RVA: 0x0012BC72 File Offset: 0x00129E72
	public void ecp()
	{
		EggManager.OnEggHatched += TutorialTriggers.<>c.<>9.ecc;
		Debug.Log(a.tdr());
	}

	// Token: 0x060025FA RID: 9722 RVA: 0x0012B955 File Offset: 0x00129B55
	private IEnumerator gha(GameObject a)
	{
		component = a.GetComponent<AltarController>();
		if (component == null)
		{
			Debug.LogError(a.tdd());
			yield break;
		}
		flag = false;
		for (;;)
		{
			yield return new WaitForSeconds(1f);
			TutorialManager.kvu != null;
			if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialCompleted && !flag && !MainController.kfg.saveManager.dln() && TutorialManager.kvu.currentStep != go.ExtraTutorialCompleted && TutorialManager.kvu.currentStep != go.SacrificeStart && TutorialManager.kvu.currentStep != go.GetEgg && TutorialManager.kvu.currentStep != go.Hatch && TutorialManager.kvu.currentStep != go.HatchEnd && component.altarUnit.level >= 1)
			{
				flag = true;
				Debug.Log(a.tde());
				TutorialManager.kvu.isTutorialActive = true;
				TutorialManager.kvu.dzi(go.SacrificeStart);
				TutorialManager.kvu.eah(a.ssq());
			}
		}
		yield break;
	}

	// Token: 0x060025FB RID: 9723 RVA: 0x0012BCA4 File Offset: 0x00129EA4
	public void map(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tds());
			return;
		}
		if (this.kwm)
		{
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnAltarAnimComplete += TutorialTriggers.<>c.<>9.ebu;
			this.kwm = true;
			Debug.Log(a.tdt());
		}
	}

	// Token: 0x060025FC RID: 9724 RVA: 0x0012BD14 File Offset: 0x00129F14
	public void mby()
	{
		if (this.kwh)
		{
			return;
		}
		BuildingController.OnBuildingCompleted += TutorialTriggers.<>c.<>9.ebv;
		this.kwh = true;
		Debug.Log(a.tdu());
	}

	// Token: 0x060025FD RID: 9725 RVA: 0x0012BD54 File Offset: 0x00129F54
	public void jte(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tdv());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnHeroRecruited += TutorialTriggers.<>c.<>9.ebz;
		}
	}

	// Token: 0x060025FE RID: 9726 RVA: 0x0012BDAA File Offset: 0x00129FAA
	public void ecq(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tdw());
			return;
		}
		if (this.kwn)
		{
			return;
		}
		base.StartCoroutine(this.ecr(a));
		this.kwn = true;
		Debug.Log(a.tdx());
	}

	// Token: 0x06002600 RID: 9728 RVA: 0x0012BDF7 File Offset: 0x00129FF7
	public void ecs()
	{
		this.kwo = 0;
		Debug.Log(a.tdy());
	}

	// Token: 0x06002601 RID: 9729 RVA: 0x0012BE0A File Offset: 0x0012A00A
	public void htt()
	{
		if (this.kwh)
		{
			return;
		}
		BuildingController.OnBuildingCompleted += TutorialTriggers.<>c.<>9.ebv;
		this.kwh = true;
		Debug.Log(a.tdz());
	}

	// Token: 0x06002602 RID: 9730 RVA: 0x0012BE4C File Offset: 0x0012A04C
	public void kho(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tea());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnHeroRecruited += TutorialTriggers.<>c.<>9.ebz;
		}
	}

	// Token: 0x06002603 RID: 9731 RVA: 0x0012BEA4 File Offset: 0x0012A0A4
	public void hxv()
	{
		GameObject gameObject = null;
		if (TownMng.kli != null)
		{
			gameObject = TownMng.kli.altar;
		}
		if (gameObject != null)
		{
			this.ech(gameObject);
			this.ecm(gameObject);
			this.ecq(gameObject);
			this.ecn(gameObject);
		}
		else
		{
			Debug.LogError(a.teb());
		}
		this.eci();
		this.ecj();
		this.eck();
		this.ecl();
		this.ecp();
		this.eco();
		Debug.Log(a.tec());
	}

	// Token: 0x06002604 RID: 9732 RVA: 0x0012B955 File Offset: 0x00129B55
	private IEnumerator jrv(GameObject a)
	{
		component = a.GetComponent<AltarController>();
		if (component == null)
		{
			Debug.LogError(a.tdd());
			yield break;
		}
		flag = false;
		for (;;)
		{
			yield return new WaitForSeconds(1f);
			TutorialManager.kvu != null;
			if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialCompleted && !flag && !MainController.kfg.saveManager.dln() && TutorialManager.kvu.currentStep != go.ExtraTutorialCompleted && TutorialManager.kvu.currentStep != go.SacrificeStart && TutorialManager.kvu.currentStep != go.GetEgg && TutorialManager.kvu.currentStep != go.Hatch && TutorialManager.kvu.currentStep != go.HatchEnd && component.altarUnit.level >= 1)
			{
				flag = true;
				Debug.Log(a.tde());
				TutorialManager.kvu.isTutorialActive = true;
				TutorialManager.kvu.dzi(go.SacrificeStart);
				TutorialManager.kvu.eah(a.ssq());
			}
		}
		yield break;
	}

	// Token: 0x06002605 RID: 9733 RVA: 0x0012BF2A File Offset: 0x0012A12A
	public void dtm()
	{
		if (this.kwh)
		{
			return;
		}
		BuildingController.OnBuildingCompleted += TutorialTriggers.<>c.<>9.ebv;
		this.kwh = true;
		Debug.Log(a.ted());
	}

	// Token: 0x06002606 RID: 9734 RVA: 0x0012B934 File Offset: 0x00129B34
	private void ihs()
	{
		if (TutorialTriggers.Instance == null)
		{
			TutorialTriggers.Instance = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002607 RID: 9735 RVA: 0x0012B955 File Offset: 0x00129B55
	private IEnumerator hhf(GameObject a)
	{
		component = a.GetComponent<AltarController>();
		if (component == null)
		{
			Debug.LogError(a.tdd());
			yield break;
		}
		flag = false;
		for (;;)
		{
			yield return new WaitForSeconds(1f);
			TutorialManager.kvu != null;
			if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialCompleted && !flag && !MainController.kfg.saveManager.dln() && TutorialManager.kvu.currentStep != go.ExtraTutorialCompleted && TutorialManager.kvu.currentStep != go.SacrificeStart && TutorialManager.kvu.currentStep != go.GetEgg && TutorialManager.kvu.currentStep != go.Hatch && TutorialManager.kvu.currentStep != go.HatchEnd && component.altarUnit.level >= 1)
			{
				flag = true;
				Debug.Log(a.tde());
				TutorialManager.kvu.isTutorialActive = true;
				TutorialManager.kvu.dzi(go.SacrificeStart);
				TutorialManager.kvu.eah(a.ssq());
			}
		}
		yield break;
	}

	// Token: 0x06002608 RID: 9736 RVA: 0x0012BF6A File Offset: 0x0012A16A
	public void yg()
	{
		this.kwo = 0;
		Debug.Log(a.tee());
	}

	// Token: 0x06002609 RID: 9737 RVA: 0x0012BF80 File Offset: 0x0012A180
	public void gea(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tef());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnEggCreated += TutorialTriggers.<>c.<>9.eca;
			Debug.Log(a.teg());
		}
	}

	// Token: 0x0600260A RID: 9738 RVA: 0x0012BFE0 File Offset: 0x0012A1E0
	public void jlr(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.teh());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnEggCreated += TutorialTriggers.<>c.<>9.eca;
			Debug.Log(a.tei());
		}
	}

	// Token: 0x0600260B RID: 9739 RVA: 0x0012C040 File Offset: 0x0012A240
	public void eck()
	{
		if (this.kwk)
		{
			return;
		}
		PlayerController.OnMonsterSummoned += TutorialTriggers.<>c.<>9.ebx;
		this.kwk = true;
	}

	// Token: 0x0600260C RID: 9740 RVA: 0x0012C078 File Offset: 0x0012A278
	public void ech(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tej());
			return;
		}
		if (this.kwm)
		{
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnAltarAnimComplete += TutorialTriggers.<>c.<>9.ebu;
			this.kwm = true;
			Debug.Log(a.tek());
		}
	}

	// Token: 0x0600260D RID: 9741 RVA: 0x0012C0E8 File Offset: 0x0012A2E8
	public void imh(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tel());
			return;
		}
		if (this.kwm)
		{
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnAltarAnimComplete += TutorialTriggers.<>c.<>9.ebu;
			this.kwm = true;
			Debug.Log(a.tem());
		}
	}

	// Token: 0x0600260E RID: 9742 RVA: 0x0012C158 File Offset: 0x0012A358
	public void jsj(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.ten());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnHeroRecruited += TutorialTriggers.<>c.<>9.ebz;
		}
	}

	// Token: 0x0600260F RID: 9743 RVA: 0x0012C1B0 File Offset: 0x0012A3B0
	public void ecn(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.teo());
			return;
		}
		AltarController component = a.GetComponent<AltarController>();
		if (component != null)
		{
			component.OnEggCreated += TutorialTriggers.<>c.<>9.eca;
			Debug.Log(a.tep());
		}
	}

	// Token: 0x06002610 RID: 9744 RVA: 0x0012C210 File Offset: 0x0012A410
	public void ect()
	{
		GameObject gameObject = null;
		if (TownMng.kli != null)
		{
			gameObject = TownMng.kli.altar;
		}
		if (gameObject != null)
		{
			this.ech(gameObject);
			this.ecm(gameObject);
			this.ecq(gameObject);
			this.ecn(gameObject);
		}
		else
		{
			Debug.LogError(a.teq());
		}
		this.eci();
		this.ecj();
		this.eck();
		this.ecl();
		this.ecp();
		this.eco();
		Debug.Log(a.ter());
	}

	// Token: 0x06002611 RID: 9745 RVA: 0x0012C296 File Offset: 0x0012A496
	public void ecj()
	{
		if (this.kwj)
		{
			return;
		}
		BuildingController.OnTaxCollected += TutorialTriggers.<>c.<>9.ebw;
		this.kwj = true;
	}

	// Token: 0x06002612 RID: 9746 RVA: 0x0012C2CC File Offset: 0x0012A4CC
	public void mes(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.tes());
			return;
		}
		if (this.kwn)
		{
			return;
		}
		base.StartCoroutine(this.ecr(a));
		this.kwn = true;
		Debug.Log(a.tet());
	}

	// Token: 0x06002613 RID: 9747 RVA: 0x0012C30A File Offset: 0x0012A50A
	public void mxe()
	{
		this.kwo = 0;
		Debug.Log(a.teu());
	}

	// Token: 0x06002614 RID: 9748 RVA: 0x0012C31D File Offset: 0x0012A51D
	public void iwu()
	{
		if (this.kwh)
		{
			return;
		}
		BuildingController.OnBuildingCompleted += TutorialTriggers.<>c.<>9.ebv;
		this.kwh = true;
		Debug.Log(a.tev());
	}

	// Token: 0x04000A8A RID: 2698
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static TutorialTriggers Instance;

	// Token: 0x04000A8B RID: 2699
	private bool kwh;

	// Token: 0x04000A8C RID: 2700
	private bool kwi;

	// Token: 0x04000A8D RID: 2701
	private bool kwj;

	// Token: 0x04000A8E RID: 2702
	private bool kwk;

	// Token: 0x04000A8F RID: 2703
	private bool kwl;

	// Token: 0x04000A90 RID: 2704
	private bool kwm;

	// Token: 0x04000A91 RID: 2705
	private bool kwn;

	// Token: 0x04000A92 RID: 2706
	private int kwo = 1;

	// Token: 0x04000A93 RID: 2707
	private const int kwp = 4;
}
