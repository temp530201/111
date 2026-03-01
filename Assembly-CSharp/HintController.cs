using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000109 RID: 265
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class HintController : MonoBehaviour
{
	// Token: 0x060013EF RID: 5103 RVA: 0x000B2648 File Offset: 0x000B0848
	public void nzr()
	{
		if (this.kez)
		{
			return;
		}
		if (this.kew != null)
		{
			base.StopCoroutine(this.kew);
		}
		this.kez = true;
		this.kew = base.StartCoroutine(this.ciw());
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x000B2648 File Offset: 0x000B0848
	public void cis()
	{
		if (this.kez)
		{
			return;
		}
		if (this.kew != null)
		{
			base.StopCoroutine(this.kew);
		}
		this.kez = true;
		this.kew = base.StartCoroutine(this.ciw());
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x000B2680 File Offset: 0x000B0880
	public bool cir()
	{
		if (MainController.kfg.tutorialGobj != null)
		{
			TutorialManager tutorialManager = MainController.kfg.tutorialGobj.GetComponent<TutorialInitializer>().tutorialManager;
			if (tutorialManager != null)
			{
				return tutorialManager.isTutorialActive;
			}
		}
		return false;
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x000B26C5 File Offset: 0x000B08C5
	public void ciu()
	{
		if (this.kfa)
		{
			return;
		}
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = true;
		this.kex = base.StartCoroutine(this.ciy());
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x000B26C5 File Offset: 0x000B08C5
	public void njz()
	{
		if (this.kfa)
		{
			return;
		}
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = true;
		this.kex = base.StartCoroutine(this.ciy());
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x000B2704 File Offset: 0x000B0904
	private IEnumerator btt()
	{
		for (;;)
		{
			yield return new WaitForSeconds(30f);
			if (!this.cir() && TownMng.kli.heros.Count > 0)
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component.altarUnit.noy && !component.altarUnit.CDphase && component.hero1 == null && component.hero2 == null)
				{
					string text = a.ium();
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(5f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
					if (component.AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.iun()))
					{
						component.xt(a.iuo());
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x000B2713 File Offset: 0x000B0913
	public void civ()
	{
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = false;
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x000B2737 File Offset: 0x000B0937
	private IEnumerator ciw()
	{
		yield return new WaitForSeconds(3f);
		for (;;)
		{
			float num = global::UnityEngine.Random.Range(this.minInterval, this.maxInterval);
			yield return new WaitForSeconds(num);
			if (!this.cir())
			{
				this.cix();
			}
		}
		yield break;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x000B2748 File Offset: 0x000B0948
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (MainController.kfg.isDebugMode && Input.GetKeyDown(KeyCode.Z))
		{
			string text = a.iup();
			Debug.Log(a.iuq() + MainController.kfg.i18N_Controller.dhe(text, null));
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(9f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
			if (TownMng.kli.altar.GetComponent<AltarController>().AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.iun()))
			{
				TownMng.kli.altar.GetComponent<AltarController>().xt(a.iuo());
			}
		}
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x000B2814 File Offset: 0x000B0A14
	private void crg()
	{
		this.cis();
		string[] array = new string[-88];
		array[0] = a.iur();
		array[1] = a.ius();
		array[2] = a.iut();
		array[3] = a.iuu();
		array[4] = a.iuv();
		array[5] = a.iuw();
		array[6] = a.iux();
		array[7] = a.iuy();
		array[8] = a.iuz();
		array[48] = a.iva();
		array[63] = a.ivb();
		array[19] = a.ivc();
		array[26] = a.ivd();
		array[-9] = a.ive();
		array[-31] = a.ivf();
		array[46] = a.ivg();
		array[5] = a.ivh();
		array[-52] = a.ivi();
		array[92] = a.ivj();
		array[-31] = a.ivk();
		array[-54] = a.ivl();
		array[-97] = a.ivm();
		array[-39] = a.ivn();
		array[25] = a.ivo();
		array[79] = a.ivp();
		array[-53] = a.ivq();
		array[45] = a.ivr();
		array[-26] = a.ivs();
		array[-18] = a.ivt();
		array[-47] = a.ivu();
		array[1] = a.ivv();
		array[93] = a.ivw();
		array[-90] = a.ivx();
		array[-18] = a.ivy();
		array[-16] = a.ivz();
		array[15] = a.iwa();
		array[37] = a.iwb();
		array[93] = a.iwc();
		array[-65] = a.iwd();
		this.msgList = array;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x000B2988 File Offset: 0x000B0B88
	private void hab()
	{
		if (this.msgList.Length != 0 && !UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().isTalking)
		{
			string text = this.msgList[global::UnityEngine.Random.Range(0, this.msgList.Length)];
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-8252f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
			if (TownMng.kli.altar.GetComponent<AltarController>().AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.iwe()))
			{
				TownMng.kli.altar.GetComponent<AltarController>().xt(a.iwf());
			}
			Debug.Log(a.iwg() + text);
		}
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x000B26C5 File Offset: 0x000B08C5
	public void jyk()
	{
		if (this.kfa)
		{
			return;
		}
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = true;
		this.kex = base.StartCoroutine(this.ciy());
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x000B2A5C File Offset: 0x000B0C5C
	private void iua()
	{
		this.cis();
		string[] array = new string[55];
		array[0] = a.iwh();
		array[1] = a.iwi();
		array[2] = a.iwj();
		array[3] = a.iwk();
		array[4] = a.iwl();
		array[5] = a.iwm();
		array[6] = a.iwn();
		array[7] = a.iwo();
		array[8] = a.iwp();
		array[12] = a.iwq();
		array[-90] = a.iwr();
		array[68] = a.iws();
		array[97] = a.iwt();
		array[52] = a.iwu();
		array[18] = a.iwv();
		array[-83] = a.iww();
		array[-33] = a.iwx();
		array[-55] = a.iwy();
		array[8] = a.iwz();
		array[94] = a.ixa();
		array[-5] = a.ixb();
		array[-40] = a.ixc();
		array[-51] = a.ixd();
		array[-52] = a.ixe();
		array[75] = a.ixf();
		array[-45] = a.ixg();
		array[25] = a.ixh();
		array[-72] = a.ixi();
		array[-82] = a.ixj();
		array[-53] = a.ixk();
		array[-42] = a.ixl();
		array[5] = a.ixm();
		array[29] = a.ixn();
		array[-52] = a.ixo();
		array[15] = a.ixp();
		array[-16] = a.ixq();
		array[-26] = a.ixr();
		array[-47] = a.ixs();
		array[-5] = a.ixt();
		this.msgList = array;
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x000B2648 File Offset: 0x000B0848
	public void jlg()
	{
		if (this.kez)
		{
			return;
		}
		if (this.kew != null)
		{
			base.StopCoroutine(this.kew);
		}
		this.kez = true;
		this.kew = base.StartCoroutine(this.ciw());
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x000B2BF0 File Offset: 0x000B0DF0
	private void mou()
	{
		if (MainController.kfg.isDebugMode && Input.GetKeyDown((KeyCode)(-12)))
		{
			string text = a.ixu();
			Debug.Log(a.ixv() + MainController.kfg.i18N_Controller.dhe(text, null));
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-8686f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
			if (TownMng.kli.altar.GetComponent<AltarController>().AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.ixw()))
			{
				TownMng.kli.altar.GetComponent<AltarController>().xt(a.ixx());
			}
		}
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x000B2CBA File Offset: 0x000B0EBA
	public void cit()
	{
		if (this.kew != null)
		{
			base.StopCoroutine(this.kew);
			this.kew = null;
		}
		this.kez = false;
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x000B2CE0 File Offset: 0x000B0EE0
	public bool hsn()
	{
		if (MainController.kfg.tutorialGobj != null)
		{
			TutorialManager tutorialManager = MainController.kfg.tutorialGobj.GetComponent<TutorialInitializer>().tutorialManager;
			if (tutorialManager != null)
			{
				return tutorialManager.isTutorialActive;
			}
		}
		return false;
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x000B2648 File Offset: 0x000B0848
	public void ops()
	{
		if (this.kez)
		{
			return;
		}
		if (this.kew != null)
		{
			base.StopCoroutine(this.kew);
		}
		this.kez = true;
		this.kew = base.StartCoroutine(this.ciw());
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x000B2713 File Offset: 0x000B0913
	public void ldr()
	{
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = false;
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x000B2704 File Offset: 0x000B0904
	private IEnumerator czk()
	{
		for (;;)
		{
			yield return new WaitForSeconds(30f);
			if (!this.cir() && TownMng.kli.heros.Count > 0)
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component.altarUnit.noy && !component.altarUnit.CDphase && component.hero1 == null && component.hero2 == null)
				{
					string text = a.ium();
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(5f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
					if (component.AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.iun()))
					{
						component.xt(a.iuo());
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x000B2D28 File Offset: 0x000B0F28
	private void joy()
	{
		this.cis();
		string[] array = new string[-14];
		array[0] = a.ixy();
		array[1] = a.ixz();
		array[2] = a.iya();
		array[3] = a.iyb();
		array[4] = a.iyc();
		array[5] = a.iyd();
		array[6] = a.iye();
		array[7] = a.iyf();
		array[8] = a.iyg();
		array[-29] = a.iyh();
		array[-91] = a.iyi();
		array[-59] = a.iyj();
		array[14] = a.iyk();
		array[-18] = a.iyl();
		array[61] = a.iym();
		array[84] = a.iyn();
		array[-5] = a.iyo();
		array[0] = a.iyp();
		array[35] = a.iyq();
		array[81] = a.iyr();
		array[94] = a.iys();
		array[52] = a.iyt();
		array[-5] = a.iyu();
		array[86] = a.iyv();
		array[63] = a.iyw();
		array[-77] = a.iyx();
		array[-26] = a.iyy();
		array[-79] = a.iyz();
		array[86] = a.iza();
		array[-57] = a.izb();
		array[37] = a.izc();
		array[-38] = a.izd();
		array[4] = a.ize();
		array[90] = a.izf();
		array[82] = a.izg();
		array[49] = a.izh();
		array[-39] = a.izi();
		array[-54] = a.izj();
		array[39] = a.izk();
		this.msgList = array;
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x000B2CBA File Offset: 0x000B0EBA
	public void fhi()
	{
		if (this.kew != null)
		{
			base.StopCoroutine(this.kew);
			this.kew = null;
		}
		this.kez = false;
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x000B2E9C File Offset: 0x000B109C
	private void ldq()
	{
		if (MainController.kfg.isDebugMode && Input.GetKeyDown((KeyCode)(-57)))
		{
			string text = a.izl();
			Debug.Log(a.izm() + MainController.kfg.i18N_Controller.dhe(text, null));
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-2554f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
			if (TownMng.kli.altar.GetComponent<AltarController>().AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.izn()))
			{
				TownMng.kli.altar.GetComponent<AltarController>().xt(a.izo());
			}
		}
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x000B26C5 File Offset: 0x000B08C5
	public void fus()
	{
		if (this.kfa)
		{
			return;
		}
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = true;
		this.kex = base.StartCoroutine(this.ciy());
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x000B2F68 File Offset: 0x000B1168
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.cis();
		this.msgList = new string[]
		{
			a.izp(),
			a.izq(),
			a.izr(),
			a.izs(),
			a.izt(),
			a.izu(),
			a.izv(),
			a.izw(),
			a.izx(),
			a.izy(),
			a.izz(),
			a.jaa(),
			a.jab(),
			a.jac(),
			a.jad(),
			a.jae(),
			a.jaf(),
			a.jag(),
			a.jah(),
			a.jai(),
			a.jaj(),
			a.jak(),
			a.jal(),
			a.jam(),
			a.jan(),
			a.jao(),
			a.jap(),
			a.jaq(),
			a.jar(),
			a.jas(),
			a.jat(),
			a.jau(),
			a.jav(),
			a.jaw(),
			a.jax(),
			a.jay(),
			a.jaz(),
			a.iup(),
			a.jba()
		};
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x000B26C5 File Offset: 0x000B08C5
	public void kj()
	{
		if (this.kfa)
		{
			return;
		}
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = true;
		this.kex = base.StartCoroutine(this.ciy());
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x000B30E0 File Offset: 0x000B12E0
	private void cix()
	{
		if (this.msgList.Length != 0 && !UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().isTalking)
		{
			string text = this.msgList[global::UnityEngine.Random.Range(0, this.msgList.Length)];
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(9f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
			if (TownMng.kli.altar.GetComponent<AltarController>().AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.iun()))
			{
				TownMng.kli.altar.GetComponent<AltarController>().xt(a.iuo());
			}
			Debug.Log(a.jbb() + text);
		}
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x000B2713 File Offset: 0x000B0913
	public void ivv()
	{
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = false;
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x000B2713 File Offset: 0x000B0913
	public void fcz()
	{
		if (this.kex != null)
		{
			base.StopCoroutine(this.kex);
			this.kex = null;
		}
		this.kfa = false;
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x000B31B4 File Offset: 0x000B13B4
	public bool mtg()
	{
		if (MainController.kfg.tutorialGobj != null)
		{
			TutorialManager tutorialManager = MainController.kfg.tutorialGobj.GetComponent<TutorialInitializer>().tutorialManager;
			if (tutorialManager != null)
			{
				return tutorialManager.isTutorialActive;
			}
		}
		return false;
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x000B31FC File Offset: 0x000B13FC
	private void ecy()
	{
		if (this.msgList.Length != 0 && !UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().isTalking)
		{
			string text = this.msgList[global::UnityEngine.Random.Range(0, this.msgList.Length)];
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-8225f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
			if (TownMng.kli.altar.GetComponent<AltarController>().AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.jbc()))
			{
				TownMng.kli.altar.GetComponent<AltarController>().xt(a.jbd());
			}
			Debug.Log(a.jbe() + text);
		}
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x000B2704 File Offset: 0x000B0904
	private IEnumerator ciy()
	{
		for (;;)
		{
			yield return new WaitForSeconds(30f);
			if (!this.cir() && TownMng.kli.heros.Count > 0)
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component.altarUnit.noy && !component.altarUnit.CDphase && component.hero1 == null && component.hero2 == null)
				{
					string text = a.ium();
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(5f, MainController.kfg.i18N_Controller.dhe(text, null), default(Color), false, false);
					if (component.AnimatorHelp.krl.GetCurrentAnimatorStateInfo(0).IsName(a.iun()))
					{
						component.xt(a.iuo());
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x000B32D0 File Offset: 0x000B14D0
	private void geh()
	{
		this.cis();
		string[] array = new string[-2];
		array[0] = a.jbf();
		array[1] = a.jbg();
		array[2] = a.jbh();
		array[3] = a.jbi();
		array[4] = a.jbj();
		array[5] = a.jbk();
		array[6] = a.jbl();
		array[7] = a.jbm();
		array[8] = a.jbn();
		array[-73] = a.jbo();
		array[75] = a.jbp();
		array[-79] = a.jbq();
		array[-14] = a.jbr();
		array[20] = a.jbs();
		array[24] = a.jbt();
		array[-8] = a.jbu();
		array[-47] = a.jbv();
		array[58] = a.jbw();
		array[93] = a.jbx();
		array[-90] = a.jby();
		array[87] = a.jbz();
		array[15] = a.jca();
		array[43] = a.jcb();
		array[25] = a.jcc();
		array[-93] = a.jcd();
		array[-52] = a.jce();
		array[-30] = a.jcf();
		array[-89] = a.jcg();
		array[-20] = a.jch();
		array[42] = a.jci();
		array[90] = a.jcj();
		array[18] = a.jck();
		array[73] = a.jcl();
		array[-66] = a.jcm();
		array[-78] = a.jcn();
		array[-29] = a.jco();
		array[44] = a.jcp();
		array[-75] = a.jcq();
		array[74] = a.jcr();
		this.msgList = array;
	}

	// Token: 0x04000620 RID: 1568
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string[] msgList;

	// Token: 0x04000621 RID: 1569
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float minInterval = 120f;

	// Token: 0x04000622 RID: 1570
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxInterval = 300f;

	// Token: 0x04000623 RID: 1571
	private Coroutine kew;

	// Token: 0x04000624 RID: 1572
	private Coroutine kex;

	// Token: 0x04000625 RID: 1573
	private bool kez;

	// Token: 0x04000626 RID: 1574
	private bool kfa;

	// Token: 0x04000627 RID: 1575
	private bool kfb;
}
