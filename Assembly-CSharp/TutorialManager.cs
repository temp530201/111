using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020001CF RID: 463
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TutorialManager : MonoBehaviour
{
	// Token: 0x060024BA RID: 9402 RVA: 0x00124D48 File Offset: 0x00122F48
	private void hdq()
	{
		if (this.currentStep == go.UpgradeHouse)
		{
			this.eag();
		}
	}

	// Token: 0x060024BB RID: 9403 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cqa()
	{
	}

	// Token: 0x060024BC RID: 9404 RVA: 0x00124D5C File Offset: 0x00122F5C
	private void ona()
	{
		this.eai();
		this.kvw++;
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		Debug.Log(a.sqw() + this.kvw.ToString() + a.sqx() + ((tutorialStepData != null) ? tutorialStepData.dialogues.Length.ToString() : a.sqy()));
		if (tutorialStepData != null && this.kvw < tutorialStepData.dialogues.Length)
		{
			this.eaa();
			return;
		}
		if (tutorialStepData != null && !string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			Debug.Log(a.sqz() + tutorialStepData.waitEventName);
			return;
		}
		Debug.Log(a.sra());
		this.eag();
	}

	// Token: 0x060024BD RID: 9405 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x060024BE RID: 9406 RVA: 0x00124E14 File Offset: 0x00123014
	private void hft()
	{
		if (!MainController.kfg.saveManager.dlm())
		{
			this.dzg();
			return;
		}
		this.isTutorialCompleted = true;
		if (MainController.kfg.saveManager.dln())
		{
			Debug.Log(a.srb());
			return;
		}
		Debug.Log(a.src());
	}

	// Token: 0x060024BF RID: 9407 RVA: 0x00124E68 File Offset: 0x00123068
	private void ebm()
	{
		if (MainController.kfg == null || MainController.kfg.saveManager == null)
		{
			Debug.LogError(a.srd());
			return;
		}
		TutorialSaveData tutorialSaveData = MainController.kfg.saveManager.dli();
		if (tutorialSaveData == null)
		{
			Debug.Log(a.sre());
			this.dzf();
			return;
		}
		this.currentStep = tutorialSaveData.step;
		this.kvw = tutorialSaveData.dialogueIndex;
		this.isTutorialCompleted = tutorialSaveData.isBasicTutorialCompleted;
		this.kvv = true;
		this.isTutorialActive = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		Debug.Log(string.Format(a.srf(), new object[]
		{
			this.currentStep,
			tutorialSaveData.pointType,
			this.kvw,
			this.isTutorialActive,
			this.eaj()
		}));
		if (tutorialSaveData.pointType == gp.StepStart)
		{
			this.dzi(this.currentStep);
			return;
		}
		if (tutorialSaveData.pointType == gp.LastDialogue)
		{
			TutorialStepData tutorialStepData = this.dzj(this.currentStep);
			if (tutorialStepData != null)
			{
				this.kvw = tutorialStepData.dialogues.Length - 1;
				this.ead(tutorialStepData);
			}
		}
	}

	// Token: 0x060024C0 RID: 9408 RVA: 0x00124FCC File Offset: 0x001231CC
	private void dzf()
	{
		if (!MainController.kfg.saveManager.dlm())
		{
			this.dzg();
			return;
		}
		this.isTutorialCompleted = true;
		if (MainController.kfg.saveManager.dln())
		{
			Debug.Log(a.srg());
			return;
		}
		Debug.Log(a.srh());
	}

	// Token: 0x060024C1 RID: 9409 RVA: 0x00125020 File Offset: 0x00123220
	public void isu()
	{
		this.isTutorialActive = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		TownMng.kli.altar.GetComponent<AltarController>().xt(a.sri());
		this.dzh();
		this.dzi(go.WelcomeIntro);
	}

	// Token: 0x060024C2 RID: 9410 RVA: 0x0012508E File Offset: 0x0012328E
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (TutorialManager.kvu == null)
		{
			TutorialManager.kvu = this;
			this.dze();
			base.StartCoroutine(this.dzd());
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060024C3 RID: 9411 RVA: 0x001250C4 File Offset: 0x001232C4
	public void dzi(go a)
	{
		this.eai();
		this.currentStep = a;
		this.kvw = 0;
		Debug.Log(a.srj() + a.ToString());
		TutorialStepData tutorialStepData = this.dzj(a);
		if (tutorialStepData == null)
		{
			Debug.LogError(a.srk() + a.ToString());
			return;
		}
		UnityEvent onStepStart = tutorialStepData.onStepStart;
		if (onStepStart != null)
		{
			onStepStart.Invoke();
		}
		this.eba(a);
		if (a == go.Completed || a == go.ExtraTutorialCompleted)
		{
			this.eay();
			return;
		}
		if (tutorialStepData.dialogues != null && tutorialStepData.dialogues.Length != 0)
		{
			this.eaa();
		}
		else
		{
			Debug.LogWarning(a.srl() + a.ToString());
		}
		this.ebl(gp.StepStart);
	}

	// Token: 0x060024C4 RID: 9412 RVA: 0x00125190 File Offset: 0x00123390
	private void ggo()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x060024C5 RID: 9413 RVA: 0x001251E2 File Offset: 0x001233E2
	private void mge()
	{
		if (this.currentStep == go.SummonAndKillBoss)
		{
			Debug.Log(a.srm());
			this.dzi(go.BossFightTip);
		}
	}

	// Token: 0x060024C6 RID: 9414 RVA: 0x001251FE File Offset: 0x001233FE
	public bool iio()
	{
		return this.currentStep >= (go)69 && this.currentStep < (go)(-82);
	}

	// Token: 0x060024C7 RID: 9415 RVA: 0x00125216 File Offset: 0x00123416
	private IEnumerator nkb(TutorialStepData a)
	{
		if (a == null || a.dialogues == null || a.dialogues.Length == 0)
		{
			yield break;
		}
		if (!this.isTutorialActive)
		{
			Debug.LogWarning(a.sqo());
			yield break;
		}
		string text = a.dialogues[a.dialogues.Length - 1];
		float num = ((a.dialogueTimes != null && a.dialogueTimes.Length != 0) ? a.dialogueTimes[a.dialogueTimes.Length - 1] : this.defaultDialogueTime);
		TutorialData tutorialData = Resources.Load<TutorialData>(a.sqp());
		float delayToNextDialogue = this.repeatInterval;
		if (tutorialData != null)
		{
			TutorialData.DialogueEntry[] array = tutorialData.dxx(a.step);
			if (array != null && array.Length != 0)
			{
				delayToNextDialogue = array[array.Length - 1].delayToNextDialogue;
				Debug.Log(a.sqq() + array[array.Length - 1].delayToNextDialogue.ToString());
				if (delayToNextDialogue <= 0.1f)
				{
					delayToNextDialogue = this.repeatInterval;
				}
				Debug.Log(string.Format(a.sqr(), delayToNextDialogue));
			}
		}
		else
		{
			Debug.Log(string.Format(a.sqs(), delayToNextDialogue));
		}
		bool flag = false;
		while (this.isTutorialActive)
		{
			if (!flag)
			{
				Debug.Log(a.sqt());
				this.ebb();
				flag = true;
				this.ebl(gp.LastDialogue);
			}
			if (this.altarTalkPanel != null)
			{
				this.altarTalkPanel.elb(num, MainController.kfg.i18N_Controller.dhi(text, this.altarTalkPanel.talk_msg_text), default(Color), false, true);
				Debug.Log(string.Format(a.squ(), text, num, delayToNextDialogue));
			}
			yield return new WaitForSeconds(delayToNextDialogue);
			if (!this.isTutorialActive || this.currentStep != a.step)
			{
				Debug.Log(string.Format(a.sqv(), this.isTutorialActive, this.currentStep, a.step));
				break;
			}
		}
		yield break;
	}

	// Token: 0x060024C8 RID: 9416 RVA: 0x0012522C File Offset: 0x0012342C
	private void dzn()
	{
		if (UIController.oac.pnHeroInfo != null)
		{
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_rename.gameObject.SetActive(true);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_bury.gameObject.SetActive(true);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_kickout.gameObject.SetActive(true);
		}
	}

	// Token: 0x060024C9 RID: 9417 RVA: 0x001252A8 File Offset: 0x001234A8
	private void @if()
	{
		if (UIController.oac.pnHeroInfo != null)
		{
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_rename.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_bury.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_kickout.gameObject.SetActive(false);
		}
	}

	// Token: 0x060024CA RID: 9418 RVA: 0x00125324 File Offset: 0x00123524
	private void eke()
	{
		if (UIController.oac.pnHeroInfo != null)
		{
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_rename.gameObject.SetActive(true);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_bury.gameObject.SetActive(true);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_kickout.gameObject.SetActive(true);
		}
	}

	// Token: 0x060024CB RID: 9419 RVA: 0x001253A0 File Offset: 0x001235A0
	private IEnumerator dow(float a)
	{
		yield return new WaitForSeconds(a);
		this.eag();
		yield break;
	}

	// Token: 0x060024CC RID: 9420 RVA: 0x001253B8 File Offset: 0x001235B8
	private void dzp()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(true);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(true);
			}
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x060024CD RID: 9421 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ebh()
	{
	}

	// Token: 0x060024CE RID: 9422 RVA: 0x00125453 File Offset: 0x00123653
	private void kkk()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			this.eag();
		}
	}

	// Token: 0x060024CF RID: 9423 RVA: 0x00125464 File Offset: 0x00123664
	private void ebd(int a)
	{
		base.StartCoroutine(this.ebe(a));
	}

	// Token: 0x060024D0 RID: 9424 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jlt()
	{
	}

	// Token: 0x060024D1 RID: 9425 RVA: 0x00125474 File Offset: 0x00123674
	private void eua()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			Debug.Log(a.srn());
			this.eag();
		}
	}

	// Token: 0x060024D2 RID: 9426 RVA: 0x00125490 File Offset: 0x00123690
	public void eaz()
	{
		MainController.kfg.saveManager.dlk();
		this.isTutorialActive = false;
		this.isTutorialCompleted = false;
		this.currentStep = go.NotStarted;
		this.kvw = 0;
		this.eai();
		this.dzg();
		Debug.Log(a.sro());
	}

	// Token: 0x060024D3 RID: 9427 RVA: 0x001254E0 File Offset: 0x001236E0
	private void fir()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(true);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(true);
			}
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x0012557B File Offset: 0x0012377B
	private void mgn()
	{
		if (this.currentStep == go.WelcomeIntro)
		{
			Debug.Log(a.srp());
			this.eag();
		}
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x00125598 File Offset: 0x00123798
	public void eaa()
	{
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		if (tutorialStepData == null || tutorialStepData.dialogues == null || tutorialStepData.dialogues.Length == 0)
		{
			Debug.LogError(string.Format(a.srq(), this.currentStep));
			return;
		}
		TutorialData tutorialData = Resources.Load<TutorialData>(a.sqp());
		if (tutorialData == null)
		{
			Debug.LogError(a.srr());
		}
		string text = tutorialStepData.dialogues[this.kvw];
		float num = this.defaultDialogueTime;
		if (tutorialStepData.dialogueTimes != null && tutorialStepData.dialogueTimes.Length > this.kvw)
		{
			num = tutorialStepData.dialogueTimes[this.kvw];
		}
		float num2 = this.defaultDialogueDelay;
		if (tutorialStepData.dialogueDelays != null && tutorialStepData.dialogueDelays.Length > this.kvw)
		{
			num2 = tutorialStepData.dialogueDelays[this.kvw];
		}
		float num3 = (float)text.Length * this.altarTalkPanel.typeSpeed;
		float num4 = Mathf.Max(num - num3, 1f);
		if (this.altarTalkPanel != null)
		{
			this.altarTalkPanel.elb(num4, MainController.kfg.i18N_Controller.dhi(text, this.altarTalkPanel.talk_msg_text), default(Color), false, true);
			if (tutorialData != null && TownMng.kli != null && TownMng.kli.altar != null)
			{
				TutorialData.DialogueEntry[] array = tutorialData.dxx(this.currentStep);
				if (array != null && array.Length > this.kvw)
				{
					string altarAnimation = array[this.kvw].altarAnimation;
					if (!string.IsNullOrEmpty(altarAnimation))
					{
						TownMng.kli.altar.GetComponent<AltarController>().xt(altarAnimation);
					}
					string effectName = array[this.kvw].effectName;
					if (!string.IsNullOrEmpty(effectName))
					{
						this.ebj(effectName);
					}
				}
			}
		}
		if (this.kvw != tutorialStepData.dialogues.Length - 1)
		{
			this.kvy = base.StartCoroutine(this.eab(num + num2));
			return;
		}
		if (string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			this.ebb();
			this.kvy = base.StartCoroutine(this.eac(num + num2));
			return;
		}
		this.ead(tutorialStepData);
	}

	// Token: 0x060024D6 RID: 9430 RVA: 0x001257CB File Offset: 0x001239CB
	private IEnumerator eab(float a)
	{
		yield return new WaitForSeconds(a);
		this.eaf();
		yield break;
	}

	// Token: 0x060024D7 RID: 9431 RVA: 0x001257E4 File Offset: 0x001239E4
	public void lkh()
	{
		this.isTutorialActive = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		TownMng.kli.altar.GetComponent<AltarController>().xt(a.srs());
		this.dzh();
		this.dzi(go.WelcomeIntro);
	}

	// Token: 0x060024D8 RID: 9432 RVA: 0x0012508E File Offset: 0x0012328E
	private void huo()
	{
		if (TutorialManager.kvu == null)
		{
			TutorialManager.kvu = this;
			this.dze();
			base.StartCoroutine(this.dzd());
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060024D9 RID: 9433 RVA: 0x00125216 File Offset: 0x00123416
	private IEnumerator eae(TutorialStepData a)
	{
		if (a == null || a.dialogues == null || a.dialogues.Length == 0)
		{
			yield break;
		}
		if (!this.isTutorialActive)
		{
			Debug.LogWarning(a.sqo());
			yield break;
		}
		text = a.dialogues[a.dialogues.Length - 1];
		num = ((a.dialogueTimes != null && a.dialogueTimes.Length != 0) ? a.dialogueTimes[a.dialogueTimes.Length - 1] : this.defaultDialogueTime);
		TutorialData tutorialData = Resources.Load<TutorialData>(a.sqp());
		delayToNextDialogue = this.repeatInterval;
		if (tutorialData != null)
		{
			TutorialData.DialogueEntry[] array = tutorialData.dxx(a.step);
			if (array != null && array.Length != 0)
			{
				delayToNextDialogue = array[array.Length - 1].delayToNextDialogue;
				Debug.Log(a.sqq() + array[array.Length - 1].delayToNextDialogue.ToString());
				if (delayToNextDialogue <= 0.1f)
				{
					delayToNextDialogue = this.repeatInterval;
				}
				Debug.Log(string.Format(a.sqr(), delayToNextDialogue));
			}
		}
		else
		{
			Debug.Log(string.Format(a.sqs(), delayToNextDialogue));
		}
		flag = false;
		while (this.isTutorialActive)
		{
			if (!flag)
			{
				Debug.Log(a.sqt());
				this.ebb();
				flag = true;
				this.ebl(gp.LastDialogue);
			}
			if (this.altarTalkPanel != null)
			{
				this.altarTalkPanel.elb(num, MainController.kfg.i18N_Controller.dhi(text, this.altarTalkPanel.talk_msg_text), default(Color), false, true);
				Debug.Log(string.Format(a.squ(), text, num, delayToNextDialogue));
			}
			yield return new WaitForSeconds(delayToNextDialogue);
			if (!this.isTutorialActive || this.currentStep != a.step)
			{
				Debug.Log(string.Format(a.sqv(), this.isTutorialActive, this.currentStep, a.step));
				break;
			}
		}
		yield break;
	}

	// Token: 0x060024DA RID: 9434 RVA: 0x00125852 File Offset: 0x00123A52
	public bool dvr()
	{
		return this.currentStep >= (go)(-28) && this.currentStep < (go)(-73);
	}

	// Token: 0x060024DB RID: 9435 RVA: 0x001253A0 File Offset: 0x001235A0
	private IEnumerator cex(float a)
	{
		yield return new WaitForSeconds(a);
		this.eag();
		yield break;
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x0012586A File Offset: 0x00123A6A
	private void eam()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			Debug.Log(a.srt());
			this.eag();
		}
	}

	// Token: 0x060024DD RID: 9437 RVA: 0x00125888 File Offset: 0x00123A88
	private void eaf()
	{
		this.eai();
		this.kvw++;
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		Debug.Log(a.sru() + this.kvw.ToString() + a.srv() + ((tutorialStepData != null) ? tutorialStepData.dialogues.Length.ToString() : a.srw()));
		if (tutorialStepData != null && this.kvw < tutorialStepData.dialogues.Length)
		{
			this.eaa();
			return;
		}
		if (tutorialStepData != null && !string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			Debug.Log(a.srx() + tutorialStepData.waitEventName);
			return;
		}
		Debug.Log(a.sry());
		this.eag();
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x001253A0 File Offset: 0x001235A0
	private IEnumerator eac(float a)
	{
		yield return new WaitForSeconds(a);
		this.eag();
		yield break;
	}

	// Token: 0x060024DF RID: 9439 RVA: 0x00125940 File Offset: 0x00123B40
	private TutorialStepData dzj(go a)
	{
		foreach (TutorialStepData tutorialStepData in this.tutorialSteps)
		{
			if (tutorialStepData.step == a)
			{
				return tutorialStepData;
			}
		}
		return null;
	}

	// Token: 0x060024E0 RID: 9440 RVA: 0x00125972 File Offset: 0x00123B72
	private void bfu()
	{
		this.dzp();
		this.dzt();
		this.dzy();
		this.dzx();
		this.dzn();
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x00125994 File Offset: 0x00123B94
	private void cbg(gp a)
	{
		if (MainController.kfg == null || MainController.kfg.saveManager == null)
		{
			Debug.LogError(a.srz());
			return;
		}
		TutorialSaveData tutorialSaveData = new TutorialSaveData
		{
			step = this.currentStep,
			pointType = a,
			dialogueIndex = this.kvw,
			isBasicTutorialCompleted = this.isTutorialCompleted,
			isAdvancedTutorialCompleted = (this.currentStep >= (go)63)
		};
		MainController.kfg.saveManager.dlh(tutorialSaveData);
		Debug.Log(string.Format(a.ssa(), this.currentStep, a, this.kvw));
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x00125A4A File Offset: 0x00123C4A
	public void kmm(string a)
	{
		if (this.kvx.ContainsKey(a))
		{
			Action action = this.kvx[a];
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x00125464 File Offset: 0x00123664
	private void ncx(int a)
	{
		base.StartCoroutine(this.ebe(a));
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x00125A70 File Offset: 0x00123C70
	private void ead(TutorialStepData a)
	{
		if (this.kvz != null)
		{
			base.StopCoroutine(this.kvz);
		}
		this.kvz = base.StartCoroutine(this.eae(a));
		Debug.Log(a.ssb() + a.waitEventName);
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x00125AB0 File Offset: 0x00123CB0
	private void juv()
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.ssc(), this.currentStep));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.ssd(), this.currentStep, flag));
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(6457f, 4477f, -6791f));
				this.ebc(a.sse(), 73, new Vector3(-4046f, -4888f, -8453f));
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.CollectTax:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.SummonAndKillBoss:
			if (!flag)
			{
				TownMng.kli.AddHot(4905f);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			return;
		case go.BossFightTip:
		case go.Completed:
		case go.GetEgg:
		case go.Hatch:
		case go.HatchEnd:
		case go.ExtraTutorialCompleted:
			break;
		case go.UpgradeHouse:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			return;
		case go.RecruitHero:
			if (!flag)
			{
				this.ebd(12);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			this.dzl();
			return;
		case go.SacrificeStart:
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x00125CB9 File Offset: 0x00123EB9
	private void bnj()
	{
		if (this.currentStep == (go)(-67))
		{
			Debug.Log(a.ssf());
			this.dzi(go.GetEgg);
		}
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x00125CD7 File Offset: 0x00123ED7
	private void bhf()
	{
		if (this.currentStep == (go)(-83))
		{
			this.eag();
		}
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x00125CE9 File Offset: 0x00123EE9
	private void eat()
	{
		if (this.currentStep == go.RecruitHero)
		{
			this.eag();
		}
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x00125CFC File Offset: 0x00123EFC
	private void dzo()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(false);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(false);
			}
		}
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x0012508E File Offset: 0x0012328E
	private void ksw()
	{
		if (TutorialManager.kvu == null)
		{
			TutorialManager.kvu = this;
			this.dze();
			base.StartCoroutine(this.dzd());
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x00125D71 File Offset: 0x00123F71
	private void gzm()
	{
		if (this.currentStep == go.BossFightTip)
		{
			Debug.Log(a.ssg());
			this.eag();
		}
	}

	// Token: 0x060024EC RID: 9452 RVA: 0x00125453 File Offset: 0x00123653
	private void ean()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			this.eag();
		}
	}

	// Token: 0x060024ED RID: 9453 RVA: 0x00125D8C File Offset: 0x00123F8C
	private void dze()
	{
		this.kvx.Add(a.ssh(), new Action(this.eak));
		this.kvx.Add(a.ssi(), new Action(this.eal));
		this.kvx.Add(a.ssj(), new Action(this.eam));
		this.kvx.Add(a.ssk(), new Action(this.ean));
		this.kvx.Add(a.ssl(), new Action(this.eao));
		this.kvx.Add(a.ssm(), new Action(this.eap));
		this.kvx.Add(a.lfn(), new Action(this.eaq));
		this.kvx.Add(a.ssn(), new Action(this.ear));
		this.kvx.Add(a.sso(), new Action(this.eas));
		this.kvx.Add(a.ssp(), new Action(this.eat));
		this.kvx.Add(a.ssq(), new Action(this.eau));
		this.kvx.Add(a.ssr(), new Action(this.eav));
		this.kvx.Add(a.czb(), new Action(this.eaw));
		this.kvx.Add(a.sss(), new Action(this.eax));
	}

	// Token: 0x060024EE RID: 9454 RVA: 0x00125F21 File Offset: 0x00124121
	private IEnumerator lkz()
	{
		yield return null;
		if (this.tutorialSteps == null || this.tutorialSteps.Length == 0)
		{
			Debug.LogWarning(a.sqf());
			yield break;
		}
		this.ebm();
		yield break;
	}

	// Token: 0x060024EF RID: 9455 RVA: 0x00125F30 File Offset: 0x00124130
	private void itl()
	{
		if (this.currentStep == go.SummonAndKillBoss)
		{
			Debug.Log(a.sst());
			this.dzi(go.BossFightTip);
		}
	}

	// Token: 0x060024F0 RID: 9456 RVA: 0x00125F4C File Offset: 0x0012414C
	private void esy()
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.ssu(), this.currentStep));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.ssv(), this.currentStep, flag));
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-9241f, -7894f, 1078f));
				this.ebc(a.ssw(), -40, new Vector3(-2264f, -9169f, -9684f));
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.CollectTax:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.SummonAndKillBoss:
			if (!flag)
			{
				TownMng.kli.AddHot(3875f);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			return;
		case go.BossFightTip:
		case go.Completed:
		case go.GetEgg:
		case go.Hatch:
		case go.HatchEnd:
		case go.ExtraTutorialCompleted:
			break;
		case go.UpgradeHouse:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			return;
		case go.RecruitHero:
			if (!flag)
			{
				this.ebd(-17);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			this.dzl();
			return;
		case go.SacrificeStart:
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x060024F1 RID: 9457 RVA: 0x00126155 File Offset: 0x00124355
	private void hnt()
	{
		if (this.currentStep == go.WelcomeIntro)
		{
			Debug.Log(a.ssx());
			this.eag();
		}
	}

	// Token: 0x060024F2 RID: 9458 RVA: 0x00126170 File Offset: 0x00124370
	private void dzu()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null && component.monsterTab != null)
			{
				component.monsterTab.gameObject.SetActive(true);
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x060024F3 RID: 9459 RVA: 0x0012624C File Offset: 0x0012444C
	private void khc()
	{
		this.kvx.Add(a.ssy(), new Action(this.eak));
		this.kvx.Add(a.ssz(), new Action(this.eal));
		this.kvx.Add(a.sta(), new Action(this.eam));
		this.kvx.Add(a.stb(), new Action(this.ean));
		this.kvx.Add(a.stc(), new Action(this.eao));
		this.kvx.Add(a.std(), new Action(this.eap));
		this.kvx.Add(a.ste(), new Action(this.eaq));
		this.kvx.Add(a.stf(), new Action(this.ear));
		this.kvx.Add(a.stg(), new Action(this.eas));
		this.kvx.Add(a.sth(), new Action(this.eat));
		this.kvx.Add(a.sti(), new Action(this.eau));
		this.kvx.Add(a.stj(), new Action(this.eav));
		this.kvx.Add(a.stk(), new Action(this.eaw));
		this.kvx.Add(a.stl(), new Action(this.eax));
	}

	// Token: 0x060024F4 RID: 9460 RVA: 0x001263E4 File Offset: 0x001245E4
	private void ebf()
	{
		if (TownMng.kli != null && TownMng.kli.altar != null && FXController.ntt != null)
		{
			this.kwa = FXController.ntt.cha(FXController.ntt.fx_empty_room_arrow, TownMng.kli.altar.transform, 15f);
			Debug.Log(a.stm());
		}
	}

	// Token: 0x060024F5 RID: 9461 RVA: 0x00126455 File Offset: 0x00124655
	private void ebg()
	{
		if (this.kwa != null)
		{
			global::UnityEngine.Object.Destroy(this.kwa);
			this.kwa = null;
		}
	}

	// Token: 0x060024F6 RID: 9462 RVA: 0x00125972 File Offset: 0x00123B72
	private void geq()
	{
		this.dzp();
		this.dzt();
		this.dzy();
		this.dzx();
		this.dzn();
	}

	// Token: 0x060024F7 RID: 9463 RVA: 0x00124D48 File Offset: 0x00122F48
	private void eas()
	{
		if (this.currentStep == go.UpgradeHouse)
		{
			this.eag();
		}
	}

	// Token: 0x060024F8 RID: 9464 RVA: 0x00126477 File Offset: 0x00124677
	private void eaw()
	{
		if (this.currentStep == go.GetEgg)
		{
			Debug.Log(a.stn());
			this.dzi(go.Hatch);
		}
	}

	// Token: 0x060024F9 RID: 9465 RVA: 0x00126498 File Offset: 0x00124698
	private void ebb()
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.sto(), this.currentStep));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.stp(), this.currentStep, flag));
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-5f, 5f, -0.1f));
				this.ebc(a.elm(), 10, new Vector3(-5f, 5f, -0.1f));
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.CollectTax:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.SummonAndKillBoss:
			if (!flag)
			{
				TownMng.kli.AddHot(1000f);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			return;
		case go.BossFightTip:
		case go.Completed:
		case go.GetEgg:
		case go.Hatch:
		case go.HatchEnd:
		case go.ExtraTutorialCompleted:
			break;
		case go.UpgradeHouse:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			return;
		case go.RecruitHero:
			if (!flag)
			{
				this.ebd(1000);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			this.dzl();
			return;
		case go.SacrificeStart:
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x060024FA RID: 9466 RVA: 0x001266A4 File Offset: 0x001248A4
	private void iwo()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null && component.monsterTab != null)
			{
				component.monsterTab.gameObject.SetActive(true);
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x060024FB RID: 9467 RVA: 0x00126780 File Offset: 0x00124980
	private void bqo(go a)
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.stq(), a));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.str(), a, flag));
		switch (a)
		{
		case go.WelcomeIntro:
			Debug.Log(a.sts());
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			Debug.Log(a.stt());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.stu());
			if (!flag)
			{
				this.ebd(28);
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			return;
		case go.CollectTax:
			Debug.Log(a.stv());
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			Debug.Log(a.stw());
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonAndKillBoss:
			Debug.Log(a.stx());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.BossFightTip:
			Debug.Log(a.sty());
			return;
		case go.UpgradeHouse:
			Debug.Log(a.stz());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-7322f, 5f, -2006f));
				this.ebc(a.sua(), -96, new Vector3(4924f, 8070f, 8591f));
				return;
			}
			break;
		case go.RecruitHero:
			Debug.Log(a.sub());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			Debug.Log(a.suc());
			this.dzl();
			return;
		case go.Completed:
			break;
		case go.SacrificeStart:
			Debug.Log(a.sud());
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.sue());
			return;
		case go.GetEgg:
			Debug.Log(a.suf());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.sug());
			return;
		case go.Hatch:
			Debug.Log(a.suh());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.sui());
			return;
		case go.HatchEnd:
			Debug.Log(a.suj());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.suk());
			return;
		case go.ExtraTutorialCompleted:
			Debug.Log(a.sul());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.sum());
			this.dzl();
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x00126AB8 File Offset: 0x00124CB8
	private void lrt()
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.sun(), this.currentStep));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.suo(), this.currentStep, flag));
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(4544f, -5326f, 8396f));
				this.ebc(a.sup(), 18, new Vector3(1841f, -3902f, 2192f));
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.CollectTax:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.SummonAndKillBoss:
			if (!flag)
			{
				TownMng.kli.AddHot(-9311f);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			return;
		case go.BossFightTip:
		case go.Completed:
		case go.GetEgg:
		case go.Hatch:
		case go.HatchEnd:
		case go.ExtraTutorialCompleted:
			break;
		case go.UpgradeHouse:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			return;
		case go.RecruitHero:
			if (!flag)
			{
				this.ebd(58);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			this.dzl();
			return;
		case go.SacrificeStart:
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x060024FD RID: 9469 RVA: 0x00126CC1 File Offset: 0x00124EC1
	private void orn()
	{
		if (this.currentStep == (go)(-98))
		{
			Debug.Log(a.suq());
			this.dzi((go)(-42));
		}
	}

	// Token: 0x060024FE RID: 9470 RVA: 0x00126CDF File Offset: 0x00124EDF
	private void od()
	{
		if (this.currentStep == (go)(-3))
		{
			Debug.Log(a.sur());
		}
	}

	// Token: 0x060024FF RID: 9471 RVA: 0x00126CF5 File Offset: 0x00124EF5
	private void dzh()
	{
		this.dzk();
		MainController.kfg.hintController != null;
		this.dzv();
		Debug.Log(a.sus());
	}

	// Token: 0x06002500 RID: 9472 RVA: 0x00125216 File Offset: 0x00123416
	private IEnumerator ldv(TutorialStepData a)
	{
		if (a == null || a.dialogues == null || a.dialogues.Length == 0)
		{
			yield break;
		}
		if (!this.isTutorialActive)
		{
			Debug.LogWarning(a.sqo());
			yield break;
		}
		text = a.dialogues[a.dialogues.Length - 1];
		num = ((a.dialogueTimes != null && a.dialogueTimes.Length != 0) ? a.dialogueTimes[a.dialogueTimes.Length - 1] : this.defaultDialogueTime);
		TutorialData tutorialData = Resources.Load<TutorialData>(a.sqp());
		delayToNextDialogue = this.repeatInterval;
		if (tutorialData != null)
		{
			TutorialData.DialogueEntry[] array = tutorialData.dxx(a.step);
			if (array != null && array.Length != 0)
			{
				delayToNextDialogue = array[array.Length - 1].delayToNextDialogue;
				Debug.Log(a.sqq() + array[array.Length - 1].delayToNextDialogue.ToString());
				if (delayToNextDialogue <= 0.1f)
				{
					delayToNextDialogue = this.repeatInterval;
				}
				Debug.Log(string.Format(a.sqr(), delayToNextDialogue));
			}
		}
		else
		{
			Debug.Log(string.Format(a.sqs(), delayToNextDialogue));
		}
		flag = false;
		while (this.isTutorialActive)
		{
			if (!flag)
			{
				Debug.Log(a.sqt());
				this.ebb();
				flag = true;
				this.ebl(gp.LastDialogue);
			}
			if (this.altarTalkPanel != null)
			{
				this.altarTalkPanel.elb(num, MainController.kfg.i18N_Controller.dhi(text, this.altarTalkPanel.talk_msg_text), default(Color), false, true);
				Debug.Log(string.Format(a.squ(), text, num, delayToNextDialogue));
			}
			yield return new WaitForSeconds(delayToNextDialogue);
			if (!this.isTutorialActive || this.currentStep != a.step)
			{
				Debug.Log(string.Format(a.sqv(), this.isTutorialActive, this.currentStep, a.step));
				break;
			}
		}
		yield break;
	}

	// Token: 0x06002501 RID: 9473 RVA: 0x00126D1E File Offset: 0x00124F1E
	private void kiq()
	{
		if (this.currentStep == go.SummonAndKillBoss)
		{
			Debug.Log(a.sut());
			this.dzi(go.BossFightTip);
		}
	}

	// Token: 0x06002502 RID: 9474 RVA: 0x00126D3A File Offset: 0x00124F3A
	private void eav()
	{
		if (this.currentStep == go.SacrificeStart)
		{
			Debug.Log(a.suu());
			this.dzi(go.GetEgg);
		}
	}

	// Token: 0x06002503 RID: 9475 RVA: 0x00126D58 File Offset: 0x00124F58
	private void iex()
	{
		if (this.currentStep == (go)53)
		{
			Debug.Log(a.suv());
			this.dzi(go.MonsterIntro);
		}
	}

	// Token: 0x06002504 RID: 9476 RVA: 0x00126D75 File Offset: 0x00124F75
	private void eak()
	{
		if (this.currentStep == go.WelcomeIntro)
		{
			Debug.Log(a.suw());
			this.eag();
		}
	}

	// Token: 0x06002505 RID: 9477 RVA: 0x00126D90 File Offset: 0x00124F90
	private void kzz()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(false);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(false);
			}
		}
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x00126E05 File Offset: 0x00125005
	private void kuk()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			Debug.Log(a.sux());
			this.eag();
		}
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x00126E20 File Offset: 0x00125020
	private void emo()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monsterTab != null)
				{
					component.monsterTab.gameObject.SetActive(true);
				}
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(true);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(true);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x00126EFC File Offset: 0x001250FC
	private void gxm()
	{
		this.isTutorialActive = false;
		this.isTutorialCompleted = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = true;
		this.eai();
		if (this.altarTalkPanel != null)
		{
			this.altarTalkPanel.ClosePanel();
		}
		if (this.currentStep == (go)(-96))
		{
			MainController.kfg.saveManager.dlj(true);
			Debug.Log(a.suy());
			TownMng.kli.dbk();
			this.ebg();
		}
		else
		{
			MainController.kfg.saveManager.dlg(true);
			Debug.Log(a.suz());
		}
		MainController.kfg.saveManager.dlh(null);
		Debug.Log(a.sva());
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x00126FD6 File Offset: 0x001251D6
	private void dzy()
	{
		if (TownMng.kli != null)
		{
			TownMng.kli.dbm(true);
			Debug.Log(a.svb());
			TownMng.kli.tutorial_ban_auto_spawn = false;
		}
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x00127005 File Offset: 0x00125205
	public void ebi()
	{
		if (this.currentStep == go.SummonAndKillBoss || this.currentStep == go.BossFightTip)
		{
			Debug.Log(a.svc());
			this.eah(a.ssn());
		}
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x00127030 File Offset: 0x00125230
	private void bg()
	{
		this.kvx.Add(a.svd(), new Action(this.eak));
		this.kvx.Add(a.sve(), new Action(this.eal));
		this.kvx.Add(a.svf(), new Action(this.eam));
		this.kvx.Add(a.svg(), new Action(this.ean));
		this.kvx.Add(a.svh(), new Action(this.eao));
		this.kvx.Add(a.svi(), new Action(this.eap));
		this.kvx.Add(a.svj(), new Action(this.eaq));
		this.kvx.Add(a.svk(), new Action(this.ear));
		this.kvx.Add(a.svl(), new Action(this.eas));
		this.kvx.Add(a.svm(), new Action(this.eat));
		this.kvx.Add(a.svn(), new Action(this.eau));
		this.kvx.Add(a.svo(), new Action(this.eav));
		this.kvx.Add(a.svp(), new Action(this.eaw));
		this.kvx.Add(a.svq(), new Action(this.eax));
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x001271C8 File Offset: 0x001253C8
	private void caw()
	{
		this.kvx.Add(a.svr(), new Action(this.eak));
		this.kvx.Add(a.svs(), new Action(this.eal));
		this.kvx.Add(a.svt(), new Action(this.eam));
		this.kvx.Add(a.svu(), new Action(this.ean));
		this.kvx.Add(a.svv(), new Action(this.eao));
		this.kvx.Add(a.svw(), new Action(this.eap));
		this.kvx.Add(a.svx(), new Action(this.eaq));
		this.kvx.Add(a.svy(), new Action(this.ear));
		this.kvx.Add(a.svz(), new Action(this.eas));
		this.kvx.Add(a.swa(), new Action(this.eat));
		this.kvx.Add(a.swb(), new Action(this.eau));
		this.kvx.Add(a.swc(), new Action(this.eav));
		this.kvx.Add(a.swd(), new Action(this.eaw));
		this.kvx.Add(a.swe(), new Action(this.eax));
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x00127360 File Offset: 0x00125560
	private void gcd()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monsterTab != null)
				{
					component.monsterTab.gameObject.SetActive(false);
				}
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x0012743C File Offset: 0x0012563C
	public void dzg()
	{
		this.isTutorialActive = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		TownMng.kli.altar.GetComponent<AltarController>().xt(a.swf());
		this.dzh();
		this.dzi(go.WelcomeIntro);
	}

	// Token: 0x0600250F RID: 9487 RVA: 0x001274AA File Offset: 0x001256AA
	private void ioo()
	{
		if (this.currentStep == go.BossFightTip)
		{
			Debug.Log(a.swg());
			this.eag();
		}
	}

	// Token: 0x06002510 RID: 9488 RVA: 0x001274C5 File Offset: 0x001256C5
	private void gix()
	{
		if (this.currentStep == (go)24)
		{
			Debug.Log(a.swh());
		}
	}

	// Token: 0x06002511 RID: 9489 RVA: 0x001274DC File Offset: 0x001256DC
	private void jzm()
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.swi(), this.currentStep));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.swj(), this.currentStep, flag));
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-2438f, 9705f, 6413f));
				this.ebc(a.swk(), -4, new Vector3(9267f, 8822f, -1626f));
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.CollectTax:
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.SummonAndKillBoss:
			if (!flag)
			{
				TownMng.kli.AddHot(-4668f);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			return;
		case go.BossFightTip:
		case go.Completed:
		case go.GetEgg:
		case go.Hatch:
		case go.HatchEnd:
		case go.ExtraTutorialCompleted:
			break;
		case go.UpgradeHouse:
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			return;
		case go.RecruitHero:
			if (!flag)
			{
				this.ebd(62);
			}
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			this.dzl();
			return;
		case go.SacrificeStart:
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x06002512 RID: 9490 RVA: 0x001276E8 File Offset: 0x001258E8
	private void dzt()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monsterTab != null)
				{
					component.monsterTab.gameObject.SetActive(true);
				}
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(true);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(true);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x06002513 RID: 9491 RVA: 0x001277C4 File Offset: 0x001259C4
	private void hmo()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(true);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(true);
			}
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x06002514 RID: 9492 RVA: 0x00127860 File Offset: 0x00125A60
	private TutorialStepData gsg(go a)
	{
		foreach (TutorialStepData tutorialStepData in this.tutorialSteps)
		{
			if (tutorialStepData.step == a)
			{
				return tutorialStepData;
			}
		}
		return null;
	}

	// Token: 0x06002515 RID: 9493 RVA: 0x00127894 File Offset: 0x00125A94
	private void ccn()
	{
		this.eai();
		this.kvw++;
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		Debug.Log(a.swl() + this.kvw.ToString() + a.swm() + ((tutorialStepData != null) ? tutorialStepData.dialogues.Length.ToString() : a.swn()));
		if (tutorialStepData != null && this.kvw < tutorialStepData.dialogues.Length)
		{
			this.eaa();
			return;
		}
		if (tutorialStepData != null && !string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			Debug.Log(a.swo() + tutorialStepData.waitEventName);
			return;
		}
		Debug.Log(a.swp());
		this.eag();
	}

	// Token: 0x06002516 RID: 9494 RVA: 0x001253A0 File Offset: 0x001235A0
	private IEnumerator hvm(float a)
	{
		yield return new WaitForSeconds(a);
		this.eag();
		yield break;
	}

	// Token: 0x06002517 RID: 9495 RVA: 0x0012794B File Offset: 0x00125B4B
	[CompilerGenerated]
	public static TutorialManager irc()
	{
		return TutorialManager.<kvu>k__BackingField;
	}

	// Token: 0x06002518 RID: 9496 RVA: 0x00127952 File Offset: 0x00125B52
	private void oiq()
	{
		if (UIController.oac.uISceneTop != null)
		{
			UIController.oac.uISceneTop.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x0012797C File Offset: 0x00125B7C
	private void ebk()
	{
		if (TownMng.kli == null)
		{
			return;
		}
		GameObject gameObject = null;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component = gameObject2.GetComponent<BuildingController>();
			if (component != null && component.bbn())
			{
				gameObject = gameObject2;
				break;
			}
		}
		if (gameObject != null)
		{
			TownMng.kli.dbj();
			Debug.Log(a.swq());
			return;
		}
		Debug.LogWarning(a.swr());
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x00127A20 File Offset: 0x00125C20
	private void cah()
	{
		if (this.kvy != null)
		{
			base.StopCoroutine(this.kvy);
			this.kvy = null;
			Debug.Log(a.sws());
		}
		if (this.kvz != null)
		{
			base.StopCoroutine(this.kvz);
			this.kvz = null;
			Debug.Log(a.swt());
		}
		if (this.altarTalkPanel != null && this.altarTalkPanel.isTalking)
		{
			this.altarTalkPanel.elm();
		}
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x00127AA0 File Offset: 0x00125CA0
	private void kda()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x00127AF4 File Offset: 0x00125CF4
	private void ffw()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(false);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(false);
			}
		}
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x00127B6C File Offset: 0x00125D6C
	private void ot()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monsterTab != null)
				{
					component.monsterTab.gameObject.SetActive(false);
				}
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x00125F21 File Offset: 0x00124121
	private IEnumerator jaj()
	{
		yield return null;
		if (this.tutorialSteps == null || this.tutorialSteps.Length == 0)
		{
			Debug.LogWarning(a.sqf());
			yield break;
		}
		this.ebm();
		yield break;
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void gsq()
	{
	}

	// Token: 0x06002520 RID: 9504 RVA: 0x00127C45 File Offset: 0x00125E45
	private void dzk()
	{
		this.dzo();
		this.dzs();
		this.dzv();
		this.dzw();
		this.dzm();
	}

	// Token: 0x06002521 RID: 9505 RVA: 0x00127C68 File Offset: 0x00125E68
	private void ebc(string a, int b, Vector3 c)
	{
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			Vector3 vector = TownMng.kli.altar.transform.position + c;
			TownMng.kli.cze(a, b, vector, a.s(), a.s());
			Debug.Log(string.Format(a.swu(), a, b, vector));
			return;
		}
		Debug.LogError(a.swv());
	}

	// Token: 0x06002522 RID: 9506 RVA: 0x001253A0 File Offset: 0x001235A0
	private IEnumerator gtg(float a)
	{
		yield return new WaitForSeconds(a);
		this.eag();
		yield break;
	}

	// Token: 0x06002523 RID: 9507 RVA: 0x00127CF0 File Offset: 0x00125EF0
	private void dwm()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x06002524 RID: 9508 RVA: 0x00127D42 File Offset: 0x00125F42
	private void ear()
	{
		if (this.currentStep == go.BossFightTip)
		{
			Debug.Log(a.sww());
			this.eag();
		}
	}

	// Token: 0x06002525 RID: 9509 RVA: 0x00126455 File Offset: 0x00124655
	private void ojl()
	{
		if (this.kwa != null)
		{
			global::UnityEngine.Object.Destroy(this.kwa);
			this.kwa = null;
		}
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x00127D5D File Offset: 0x00125F5D
	private IEnumerator gda(int a)
	{
		a = Mathf.Max(1, a);
		int num = Mathf.CeilToInt((float)a / 100f);
		int num2 = a;
		int num4;
		for (int i = 0; i < num; i = num4 + 1)
		{
			int num3 = Mathf.Min(100, num2);
			num2 -= num3;
			Vector3 vector = new Vector3(global::UnityEngine.Random.Range(-100f, 100f), global::UnityEngine.Random.Range(5f, 20f), -0.1f);
			if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, vector);
				this.ebc(a.ku(), num3, vector);
			}
			if (i < num - 1)
			{
				yield return new WaitForSeconds(0.05f);
			}
			num4 = i;
		}
		Debug.Log(string.Format(a.sqj(), a, num));
		yield break;
	}

	// Token: 0x06002527 RID: 9511 RVA: 0x00127D74 File Offset: 0x00125F74
	private void nmj(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		Debug.Log(a.swx() + a);
		if (!(a == a.swy()) && !(a == a.swz()))
		{
			if (!(a == a.sxa()))
			{
				if (!(a == a.sxb()))
				{
					if (!(a == a.sxc()))
					{
						Debug.LogWarning(a.sxd() + a);
					}
					else if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
					{
						FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(6729f, 2844f, -6292f));
						return;
					}
				}
				else if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
				{
					FXController.ntt.chb(FXController.ntt.fx_smoke, TownMng.kli.altar.transform, new Vector3(-1386f, -3148f, 2671f));
					return;
				}
			}
			else if (TownMng.kli != null && TownMng.kli.altar != null)
			{
				TownMng.kli.altar.GetComponent<AltarController>().yr();
				return;
			}
		}
	}

	// Token: 0x06002528 RID: 9512 RVA: 0x00127F08 File Offset: 0x00126108
	public void lqx()
	{
		go go;
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			go = go.OnBuildingCompleted;
			goto IL_008C;
		case go.OnBuildingCompleted:
			go = go.MonsterIntro;
			goto IL_008C;
		case go.MonsterIntro:
			go = go.CollectTax;
			goto IL_008C;
		case go.CollectTax:
			go = go.SummonMonster;
			goto IL_008C;
		case go.SummonMonster:
			go = go.SummonAndKillBoss;
			goto IL_008C;
		case go.SummonAndKillBoss:
			go = go.BossFightTip;
			goto IL_008C;
		case go.BossFightTip:
			go = go.UpgradeHouse;
			goto IL_008C;
		case go.UpgradeHouse:
			go = (go)92;
			goto IL_008C;
		case go.RecruitHero:
			go = (go)34;
			goto IL_008C;
		case go.FinalWords:
			go = (go)92;
			goto IL_008C;
		case go.SacrificeStart:
			return;
		case go.GetEgg:
			return;
		case go.Hatch:
			return;
		case go.HatchEnd:
			go = (go)70;
			goto IL_008C;
		case go.ExtraTutorialCompleted:
			go = (go)90;
			goto IL_008C;
		}
		go = (go)74;
		IL_008C:
		this.dzi(go);
	}

	// Token: 0x06002529 RID: 9513 RVA: 0x00127FA8 File Offset: 0x001261A8
	public void fce()
	{
		go go;
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			go = go.OnBuildingCompleted;
			goto IL_008C;
		case go.OnBuildingCompleted:
			go = go.MonsterIntro;
			goto IL_008C;
		case go.MonsterIntro:
			go = go.CollectTax;
			goto IL_008C;
		case go.CollectTax:
			go = go.SummonMonster;
			goto IL_008C;
		case go.SummonMonster:
			go = go.SummonAndKillBoss;
			goto IL_008C;
		case go.SummonAndKillBoss:
			go = go.BossFightTip;
			goto IL_008C;
		case go.BossFightTip:
			go = go.UpgradeHouse;
			goto IL_008C;
		case go.UpgradeHouse:
			go = (go)(-46);
			goto IL_008C;
		case go.RecruitHero:
			go = (go)(-32);
			goto IL_008C;
		case go.FinalWords:
			go = (go)(-41);
			goto IL_008C;
		case go.SacrificeStart:
			return;
		case go.GetEgg:
			return;
		case go.Hatch:
			return;
		case go.HatchEnd:
			go = (go)(-63);
			goto IL_008C;
		case go.ExtraTutorialCompleted:
			go = (go)(-70);
			goto IL_008C;
		}
		go = (go)(-36);
		IL_008C:
		this.dzi(go);
	}

	// Token: 0x0600252A RID: 9514 RVA: 0x00128048 File Offset: 0x00126248
	private void mib()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null && component.monsterTab != null)
			{
				component.monsterTab.gameObject.SetActive(true);
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x0600252B RID: 9515 RVA: 0x001257CB File Offset: 0x001239CB
	private IEnumerator ghj(float a)
	{
		yield return new WaitForSeconds(a);
		this.eaf();
		yield break;
	}

	// Token: 0x0600252C RID: 9516 RVA: 0x00128124 File Offset: 0x00126324
	private TutorialStepData ifd(go a)
	{
		foreach (TutorialStepData tutorialStepData in this.tutorialSteps)
		{
			if (tutorialStepData.step == a)
			{
				return tutorialStepData;
			}
		}
		return null;
	}

	// Token: 0x0600252D RID: 9517 RVA: 0x00127952 File Offset: 0x00125B52
	private void kcu()
	{
		if (UIController.oac.uISceneTop != null)
		{
			UIController.oac.uISceneTop.gameObject.SetActive(false);
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06002534 RID: 9524 RVA: 0x0012794B File Offset: 0x00125B4B
	// (set) Token: 0x0600252E RID: 9518 RVA: 0x00128156 File Offset: 0x00126356
	public static TutorialManager kvu { get; private set; }

	// Token: 0x0600252F RID: 9519 RVA: 0x00128156 File Offset: 0x00126356
	[CompilerGenerated]
	private static void bzo(TutorialManager a)
	{
		TutorialManager.<kvu>k__BackingField = a;
	}

	// Token: 0x06002530 RID: 9520 RVA: 0x00128160 File Offset: 0x00126360
	private void elk()
	{
		if (UIController.oac.pnHeroInfo != null)
		{
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_rename.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_bury.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_kickout.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002531 RID: 9521 RVA: 0x001257CB File Offset: 0x001239CB
	private IEnumerator imm(float a)
	{
		yield return new WaitForSeconds(a);
		this.eaf();
		yield break;
	}

	// Token: 0x06002532 RID: 9522 RVA: 0x001281DC File Offset: 0x001263DC
	private void ebl(gp a)
	{
		if (MainController.kfg == null || MainController.kfg.saveManager == null)
		{
			Debug.LogError(a.sxe());
			return;
		}
		TutorialSaveData tutorialSaveData = new TutorialSaveData
		{
			step = this.currentStep,
			pointType = a,
			dialogueIndex = this.kvw,
			isBasicTutorialCompleted = this.isTutorialCompleted,
			isAdvancedTutorialCompleted = (this.currentStep >= go.ExtraTutorialCompleted)
		};
		MainController.kfg.saveManager.dlh(tutorialSaveData);
		Debug.Log(string.Format(a.sxf(), this.currentStep, a, this.kvw));
	}

	// Token: 0x06002533 RID: 9523 RVA: 0x00128294 File Offset: 0x00126494
	public void gln()
	{
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		if (tutorialStepData == null || tutorialStepData.dialogues == null || tutorialStepData.dialogues.Length == 0)
		{
			Debug.LogError(string.Format(a.sxg(), this.currentStep));
			return;
		}
		TutorialData tutorialData = Resources.Load<TutorialData>(a.sxh());
		if (tutorialData == null)
		{
			Debug.LogError(a.sxi());
		}
		string text = tutorialStepData.dialogues[this.kvw];
		float num = this.defaultDialogueTime;
		if (tutorialStepData.dialogueTimes != null && tutorialStepData.dialogueTimes.Length > this.kvw)
		{
			num = tutorialStepData.dialogueTimes[this.kvw];
		}
		float num2 = this.defaultDialogueDelay;
		if (tutorialStepData.dialogueDelays != null && tutorialStepData.dialogueDelays.Length > this.kvw)
		{
			num2 = tutorialStepData.dialogueDelays[this.kvw];
		}
		float num3 = (float)text.Length * this.altarTalkPanel.typeSpeed;
		float num4 = Mathf.Max(num - num3, -1007f);
		if (this.altarTalkPanel != null)
		{
			this.altarTalkPanel.elb(num4, MainController.kfg.i18N_Controller.dhi(text, this.altarTalkPanel.talk_msg_text), default(Color), false, true);
			if (tutorialData != null && TownMng.kli != null && TownMng.kli.altar != null)
			{
				TutorialData.DialogueEntry[] array = tutorialData.dxx(this.currentStep);
				if (array != null && array.Length > this.kvw)
				{
					string altarAnimation = array[this.kvw].altarAnimation;
					if (!string.IsNullOrEmpty(altarAnimation))
					{
						TownMng.kli.altar.GetComponent<AltarController>().xt(altarAnimation);
					}
					string effectName = array[this.kvw].effectName;
					if (!string.IsNullOrEmpty(effectName))
					{
						this.ebj(effectName);
					}
				}
			}
		}
		if (this.kvw != tutorialStepData.dialogues.Length - 1)
		{
			this.kvy = base.StartCoroutine(this.eab(num + num2));
			return;
		}
		if (string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			this.ebb();
			this.kvy = base.StartCoroutine(this.eac(num + num2));
			return;
		}
		this.ead(tutorialStepData);
	}

	// Token: 0x06002535 RID: 9525 RVA: 0x001284C7 File Offset: 0x001266C7
	private void eau()
	{
		if (this.currentStep == go.SacrificeStart)
		{
			Debug.Log(a.sxj());
		}
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x00125A4A File Offset: 0x00123C4A
	public void eah(string a)
	{
		if (this.kvx.ContainsKey(a))
		{
			Action action = this.kvx[a];
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x001284E0 File Offset: 0x001266E0
	private void dzz()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(true);
			}
		}
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x00127952 File Offset: 0x00125B52
	private void dzw()
	{
		if (UIController.oac.uISceneTop != null)
		{
			UIController.oac.uISceneTop.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x00128534 File Offset: 0x00126734
	private void gnk()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monsterTab != null)
				{
					component.monsterTab.gameObject.SetActive(false);
				}
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x0600253A RID: 9530 RVA: 0x00125972 File Offset: 0x00123B72
	private void dzl()
	{
		this.dzp();
		this.dzt();
		this.dzy();
		this.dzx();
		this.dzn();
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x00128610 File Offset: 0x00126810
	public void tz()
	{
		this.isTutorialActive = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		TownMng.kli.altar.GetComponent<AltarController>().xt(a.sxk());
		this.dzh();
		this.dzi(go.WelcomeIntro);
	}

	// Token: 0x0600253C RID: 9532 RVA: 0x0012867E File Offset: 0x0012687E
	private void dzx()
	{
		if (UIController.oac.uISceneTop != null)
		{
			UIController.oac.uISceneTop.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600253D RID: 9533 RVA: 0x001286A8 File Offset: 0x001268A8
	private void fez()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(true);
			}
		}
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x001286FC File Offset: 0x001268FC
	private void mxs()
	{
		if (TownMng.kli != null && TownMng.kli.altar != null && FXController.ntt != null)
		{
			this.kwa = FXController.ntt.cha(FXController.ntt.fx_empty_room_arrow, TownMng.kli.altar.transform, -1351f);
			Debug.Log(a.sxl());
		}
	}

	// Token: 0x0600253F RID: 9535 RVA: 0x0012876D File Offset: 0x0012696D
	private void ndd()
	{
		if (this.currentStep == go.WelcomeIntro)
		{
			Debug.Log(a.sxm());
			this.eag();
		}
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x00128788 File Offset: 0x00126988
	private void obm()
	{
		this.eai();
		this.kvw++;
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		Debug.Log(a.sxn() + this.kvw.ToString() + a.sxo() + ((tutorialStepData != null) ? tutorialStepData.dialogues.Length.ToString() : a.sxp()));
		if (tutorialStepData != null && this.kvw < tutorialStepData.dialogues.Length)
		{
			this.eaa();
			return;
		}
		if (tutorialStepData != null && !string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			Debug.Log(a.sxq() + tutorialStepData.waitEventName);
			return;
		}
		Debug.Log(a.sxr());
		this.eag();
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x0012508E File Offset: 0x0012328E
	private void hmi()
	{
		if (TutorialManager.kvu == null)
		{
			TutorialManager.kvu = this;
			this.dze();
			base.StartCoroutine(this.dzd());
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002542 RID: 9538 RVA: 0x00128840 File Offset: 0x00126A40
	private void dzq()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x06002543 RID: 9539 RVA: 0x00128894 File Offset: 0x00126A94
	private void dzs()
	{
		if (UIController.oac.uIMainMenu != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (component != null)
			{
				if (component.monsterTab != null)
				{
					component.monsterTab.gameObject.SetActive(false);
				}
				if (component.CodexTab != null)
				{
					component.CodexTab.gameObject.SetActive(false);
				}
				if (component.statsTab != null)
				{
					component.statsTab.gameObject.SetActive(false);
				}
				if (component.decorateTab != null)
				{
					component.decorateTab.gameObject.SetActive(false);
				}
				if (component.settingTab != null)
				{
					component.settingTab.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x06002544 RID: 9540 RVA: 0x00128970 File Offset: 0x00126B70
	private void eai()
	{
		if (this.kvy != null)
		{
			base.StopCoroutine(this.kvy);
			this.kvy = null;
			Debug.Log(a.sxs());
		}
		if (this.kvz != null)
		{
			base.StopCoroutine(this.kvz);
			this.kvz = null;
			Debug.Log(a.sxt());
		}
		if (this.altarTalkPanel != null && this.altarTalkPanel.isTalking)
		{
			this.altarTalkPanel.elm();
		}
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x001289F0 File Offset: 0x00126BF0
	public void dcx()
	{
		go go;
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			go = go.OnBuildingCompleted;
			goto IL_008C;
		case go.OnBuildingCompleted:
			go = go.MonsterIntro;
			goto IL_008C;
		case go.MonsterIntro:
			go = go.CollectTax;
			goto IL_008C;
		case go.CollectTax:
			go = go.SummonMonster;
			goto IL_008C;
		case go.SummonMonster:
			go = go.SummonAndKillBoss;
			goto IL_008C;
		case go.SummonAndKillBoss:
			go = go.BossFightTip;
			goto IL_008C;
		case go.BossFightTip:
			go = go.UpgradeHouse;
			goto IL_008C;
		case go.UpgradeHouse:
			go = (go)86;
			goto IL_008C;
		case go.RecruitHero:
			go = (go)74;
			goto IL_008C;
		case go.FinalWords:
			go = (go)(-52);
			goto IL_008C;
		case go.SacrificeStart:
			return;
		case go.GetEgg:
			return;
		case go.Hatch:
			return;
		case go.HatchEnd:
			go = (go)(-87);
			goto IL_008C;
		case go.ExtraTutorialCompleted:
			go = (go)(-66);
			goto IL_008C;
		}
		go = (go)75;
		IL_008C:
		this.dzi(go);
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x00128A90 File Offset: 0x00126C90
	private void dzv()
	{
		if (TownMng.kli != null)
		{
			TownMng.kli.dbm(false);
			Debug.Log(a.sxu());
			TownMng.kli.tutorial_ban_auto_spawn = true;
		}
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x00128ABF File Offset: 0x00126CBF
	private void eaq()
	{
		if (this.currentStep == go.SummonAndKillBoss)
		{
			Debug.Log(a.sxv());
			this.dzi(go.BossFightTip);
		}
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x00128ADB File Offset: 0x00126CDB
	private void ji(TutorialStepData a)
	{
		if (this.kvz != null)
		{
			base.StopCoroutine(this.kvz);
		}
		this.kvz = base.StartCoroutine(this.eae(a));
		Debug.Log(a.sxw() + a.waitEventName);
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x00128B1C File Offset: 0x00126D1C
	private void ebj(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		Debug.Log(a.sxx() + a);
		if (!(a == a.sxy()) && !(a == a.sxz()))
		{
			if (!(a == a.sya()))
			{
				if (!(a == a.syb()))
				{
					if (!(a == a.syc()))
					{
						Debug.LogWarning(a.syd() + a);
					}
					else if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
					{
						FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(0f, 5f, -0.1f));
						return;
					}
				}
				else if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
				{
					FXController.ntt.chb(FXController.ntt.fx_smoke, TownMng.kli.altar.transform, new Vector3(0f, 5f, -0.1f));
					return;
				}
			}
			else if (TownMng.kli != null && TownMng.kli.altar != null)
			{
				TownMng.kli.altar.GetComponent<AltarController>().yr();
				return;
			}
		}
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x00127D5D File Offset: 0x00125F5D
	private IEnumerator ebe(int a)
	{
		a = Mathf.Max(1, a);
		num = Mathf.CeilToInt((float)a / 100f);
		num2 = a;
		int num4;
		for (i = 0; i < num; i = num4 + 1)
		{
			int num3 = Mathf.Min(100, num2);
			num2 -= num3;
			Vector3 vector = new Vector3(global::UnityEngine.Random.Range(-100f, 100f), global::UnityEngine.Random.Range(5f, 20f), -0.1f);
			if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, vector);
				this.ebc(a.ku(), num3, vector);
			}
			if (i < num - 1)
			{
				yield return new WaitForSeconds(0.05f);
			}
			num4 = i;
		}
		Debug.Log(string.Format(a.sqj(), a, num));
		yield break;
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x00125216 File Offset: 0x00123416
	private IEnumerator dgm(TutorialStepData a)
	{
		if (a == null || a.dialogues == null || a.dialogues.Length == 0)
		{
			yield break;
		}
		if (!this.isTutorialActive)
		{
			Debug.LogWarning(a.sqo());
			yield break;
		}
		text = a.dialogues[a.dialogues.Length - 1];
		num = ((a.dialogueTimes != null && a.dialogueTimes.Length != 0) ? a.dialogueTimes[a.dialogueTimes.Length - 1] : this.defaultDialogueTime);
		TutorialData tutorialData = Resources.Load<TutorialData>(a.sqp());
		delayToNextDialogue = this.repeatInterval;
		if (tutorialData != null)
		{
			TutorialData.DialogueEntry[] array = tutorialData.dxx(a.step);
			if (array != null && array.Length != 0)
			{
				delayToNextDialogue = array[array.Length - 1].delayToNextDialogue;
				Debug.Log(a.sqq() + array[array.Length - 1].delayToNextDialogue.ToString());
				if (delayToNextDialogue <= 0.1f)
				{
					delayToNextDialogue = this.repeatInterval;
				}
				Debug.Log(string.Format(a.sqr(), delayToNextDialogue));
			}
		}
		else
		{
			Debug.Log(string.Format(a.sqs(), delayToNextDialogue));
		}
		flag = false;
		while (this.isTutorialActive)
		{
			if (!flag)
			{
				Debug.Log(a.sqt());
				this.ebb();
				flag = true;
				this.ebl(gp.LastDialogue);
			}
			if (this.altarTalkPanel != null)
			{
				this.altarTalkPanel.elb(num, MainController.kfg.i18N_Controller.dhi(text, this.altarTalkPanel.talk_msg_text), default(Color), false, true);
				Debug.Log(string.Format(a.squ(), text, num, delayToNextDialogue));
			}
			yield return new WaitForSeconds(delayToNextDialogue);
			if (!this.isTutorialActive || this.currentStep != a.step)
			{
				Debug.Log(string.Format(a.sqv(), this.isTutorialActive, this.currentStep, a.step));
				break;
			}
		}
		yield break;
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x00128CB0 File Offset: 0x00126EB0
	private void eba(go a)
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.sye(), a));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.syf(), a, flag));
		switch (a)
		{
		case go.WelcomeIntro:
			Debug.Log(a.syg());
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			Debug.Log(a.syh());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.iuo());
			if (!flag)
			{
				this.ebd(400);
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			return;
		case go.CollectTax:
			Debug.Log(a.syi());
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			Debug.Log(a.syj());
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonAndKillBoss:
			Debug.Log(a.syk());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.BossFightTip:
			Debug.Log(a.syl());
			return;
		case go.UpgradeHouse:
			Debug.Log(a.sym());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-5f, 5f, -0.1f));
				this.ebc(a.elm(), 10, new Vector3(-5f, 5f, -0.1f));
				return;
			}
			break;
		case go.RecruitHero:
			Debug.Log(a.syn());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			Debug.Log(a.syo());
			this.dzl();
			return;
		case go.Completed:
			break;
		case go.SacrificeStart:
			Debug.Log(a.syp());
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.lfo());
			return;
		case go.GetEgg:
			Debug.Log(a.syq());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.iuo());
			return;
		case go.Hatch:
			Debug.Log(a.syr());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.iuo());
			return;
		case go.HatchEnd:
			Debug.Log(a.sys());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.lfo());
			return;
		case go.ExtraTutorialCompleted:
			Debug.Log(a.syt());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.lfo());
			this.dzl();
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x0012508E File Offset: 0x0012328E
	private void jyy()
	{
		if (TutorialManager.kvu == null)
		{
			TutorialManager.kvu = this;
			this.dze();
			base.StartCoroutine(this.dzd());
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x00125453 File Offset: 0x00123653
	private void jtv()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			this.eag();
		}
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x00125453 File Offset: 0x00123653
	private void lsh()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			this.eag();
		}
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x00128FEB File Offset: 0x001271EB
	private void ixy()
	{
		if (this.currentStep == go.SummonMonster)
		{
			this.eag();
		}
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x00128FFC File Offset: 0x001271FC
	private void glp()
	{
		if (TownMng.kli == null)
		{
			return;
		}
		GameObject gameObject = null;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component = gameObject2.GetComponent<BuildingController>();
			if (component != null && component.bbn())
			{
				gameObject = gameObject2;
				break;
			}
		}
		if (gameObject != null)
		{
			TownMng.kli.dbj();
			Debug.Log(a.syu());
			return;
		}
		Debug.LogWarning(a.syv());
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x0012794B File Offset: 0x00125B4B
	[CompilerGenerated]
	public static TutorialManager hhc()
	{
		return TutorialManager.<kvu>k__BackingField;
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x00125453 File Offset: 0x00123653
	private void ghs()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			this.eag();
		}
	}

	// Token: 0x06002554 RID: 9556 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cpo()
	{
	}

	// Token: 0x06002555 RID: 9557 RVA: 0x00128156 File Offset: 0x00126356
	[CompilerGenerated]
	private static void gnv(TutorialManager a)
	{
		TutorialManager.<kvu>k__BackingField = a;
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x001290A0 File Offset: 0x001272A0
	private void fle(gp a)
	{
		if (MainController.kfg == null || MainController.kfg.saveManager == null)
		{
			Debug.LogError(a.syw());
			return;
		}
		TutorialSaveData tutorialSaveData = new TutorialSaveData
		{
			step = this.currentStep,
			pointType = a,
			dialogueIndex = this.kvw,
			isBasicTutorialCompleted = this.isTutorialCompleted,
			isAdvancedTutorialCompleted = (this.currentStep >= (go)(-13))
		};
		MainController.kfg.saveManager.dlh(tutorialSaveData);
		Debug.Log(string.Format(a.syx(), this.currentStep, a, this.kvw));
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x00129156 File Offset: 0x00127356
	private void eal()
	{
		if (this.currentStep == go.OnBuildingCompleted)
		{
			Debug.Log(a.syy());
			this.eag();
		}
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x00129171 File Offset: 0x00127371
	private void bjk()
	{
		if (this.currentStep == (go)(-67))
		{
			Debug.Log(a.syz());
			this.dzi((go)89);
		}
	}

	// Token: 0x06002559 RID: 9561 RVA: 0x0012918F File Offset: 0x0012738F
	private void dzr()
	{
		UIController.oac.pnBuild != null;
	}

	// Token: 0x0600255A RID: 9562 RVA: 0x0012918F File Offset: 0x0012738F
	private void qc()
	{
		UIController.oac.pnBuild != null;
	}

	// Token: 0x0600255B RID: 9563 RVA: 0x001291A4 File Offset: 0x001273A4
	private void dzm()
	{
		if (UIController.oac.pnHeroInfo != null)
		{
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_rename.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_bury.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_kickout.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600255C RID: 9564 RVA: 0x00129220 File Offset: 0x00127420
	private void hsv()
	{
		if (this.kvy != null)
		{
			base.StopCoroutine(this.kvy);
			this.kvy = null;
			Debug.Log(a.sza());
		}
		if (this.kvz != null)
		{
			base.StopCoroutine(this.kvz);
			this.kvz = null;
			Debug.Log(a.szb());
		}
		if (this.altarTalkPanel != null && this.altarTalkPanel.isTalking)
		{
			this.altarTalkPanel.elm();
		}
	}

	// Token: 0x0600255D RID: 9565 RVA: 0x001292A0 File Offset: 0x001274A0
	private TutorialStepData mkc(go a)
	{
		foreach (TutorialStepData tutorialStepData in this.tutorialSteps)
		{
			if (tutorialStepData.step == a)
			{
				return tutorialStepData;
			}
		}
		return null;
	}

	// Token: 0x0600255E RID: 9566 RVA: 0x001292D2 File Offset: 0x001274D2
	private void eax()
	{
		if (this.currentStep == go.Hatch)
		{
			Debug.Log(a.szc());
			this.dzi(go.HatchEnd);
		}
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x00125F21 File Offset: 0x00124121
	private IEnumerator dzd()
	{
		yield return null;
		if (this.tutorialSteps == null || this.tutorialSteps.Length == 0)
		{
			Debug.LogWarning(a.sqf());
			yield break;
		}
		this.ebm();
		yield break;
	}

	// Token: 0x06002560 RID: 9568 RVA: 0x001292F0 File Offset: 0x001274F0
	private void gey(go a)
	{
		bool flag = this.kvv;
		if (this.kvv)
		{
			Debug.Log(string.Format(a.szd(), a));
			this.kvv = false;
		}
		Debug.Log(string.Format(a.sze(), a, flag));
		switch (a)
		{
		case go.WelcomeIntro:
			Debug.Log(a.szf());
			this.dzk();
			return;
		case go.OnBuildingCompleted:
			Debug.Log(a.szg());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.szh());
			if (!flag)
			{
				this.ebd(56);
			}
			this.dzk();
			this.dzq();
			return;
		case go.MonsterIntro:
			this.dzk();
			this.dzq();
			return;
		case go.CollectTax:
			Debug.Log(a.szi());
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonMonster:
			Debug.Log(a.szj());
			this.dzk();
			this.dzq();
			this.dzy();
			return;
		case go.SummonAndKillBoss:
			Debug.Log(a.szk());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			return;
		case go.BossFightTip:
			Debug.Log(a.szl());
			return;
		case go.UpgradeHouse:
			Debug.Log(a.szm());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			if (!flag)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-2521f, -239f, 5442f));
				this.ebc(a.szn(), 67, new Vector3(3332f, 5088f, -5642f));
				return;
			}
			break;
		case go.RecruitHero:
			Debug.Log(a.szo());
			this.dzk();
			this.dzq();
			this.dzy();
			this.dzu();
			this.dzx();
			this.dzr();
			this.dzz();
			return;
		case go.FinalWords:
			Debug.Log(a.szp());
			this.dzl();
			return;
		case go.Completed:
			break;
		case go.SacrificeStart:
			Debug.Log(a.szq());
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.isOn = true;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.szr());
			return;
		case go.GetEgg:
			Debug.Log(a.szs());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.szt());
			return;
		case go.Hatch:
			Debug.Log(a.szu());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.szv());
			return;
		case go.HatchEnd:
			Debug.Log(a.szw());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.szx());
			return;
		case go.ExtraTutorialCompleted:
			Debug.Log(a.szy());
			TownMng.kli.altar.GetComponent<AltarController>().xt(a.szz());
			this.dzl();
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = true;
			break;
		default:
			return;
		}
	}

	// Token: 0x06002561 RID: 9569 RVA: 0x00129628 File Offset: 0x00127828
	private void nof()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(true);
			}
		}
	}

	// Token: 0x06002562 RID: 9570 RVA: 0x0012967C File Offset: 0x0012787C
	public void lvx(go a)
	{
		this.eai();
		this.currentStep = a;
		this.kvw = 0;
		Debug.Log(a.taa() + a.ToString());
		TutorialStepData tutorialStepData = this.dzj(a);
		if (tutorialStepData == null)
		{
			Debug.LogError(a.tab() + a.ToString());
			return;
		}
		UnityEvent onStepStart = tutorialStepData.onStepStart;
		if (onStepStart != null)
		{
			onStepStart.Invoke();
		}
		this.eba(a);
		if (a == (go)18 || a == (go)87)
		{
			this.eay();
			return;
		}
		if (tutorialStepData.dialogues != null && tutorialStepData.dialogues.Length != 0)
		{
			this.eaa();
		}
		else
		{
			Debug.LogWarning(a.tac() + a.ToString());
		}
		this.ebl(gp.StepStart);
	}

	// Token: 0x06002563 RID: 9571 RVA: 0x00129748 File Offset: 0x00127948
	private void nyj()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.LevelUp_Button != null)
			{
				component.LevelUp_Button.SetActive(false);
			}
			if (component != null && component.HeroJoin_Button != null)
			{
				component.HeroJoin_Button.SetActive(false);
			}
		}
	}

	// Token: 0x06002564 RID: 9572 RVA: 0x001297C0 File Offset: 0x001279C0
	public void eag()
	{
		go go;
		switch (this.currentStep)
		{
		case go.WelcomeIntro:
			go = go.OnBuildingCompleted;
			goto IL_008C;
		case go.OnBuildingCompleted:
			go = go.MonsterIntro;
			goto IL_008C;
		case go.MonsterIntro:
			go = go.CollectTax;
			goto IL_008C;
		case go.CollectTax:
			go = go.SummonMonster;
			goto IL_008C;
		case go.SummonMonster:
			go = go.SummonAndKillBoss;
			goto IL_008C;
		case go.SummonAndKillBoss:
			go = go.BossFightTip;
			goto IL_008C;
		case go.BossFightTip:
			go = go.UpgradeHouse;
			goto IL_008C;
		case go.UpgradeHouse:
			go = go.RecruitHero;
			goto IL_008C;
		case go.RecruitHero:
			go = go.FinalWords;
			goto IL_008C;
		case go.FinalWords:
			go = go.Completed;
			goto IL_008C;
		case go.SacrificeStart:
			return;
		case go.GetEgg:
			return;
		case go.Hatch:
			return;
		case go.HatchEnd:
			go = go.ExtraTutorialCompleted;
			goto IL_008C;
		case go.ExtraTutorialCompleted:
			go = go.Completed;
			goto IL_008C;
		}
		go = go.Completed;
		IL_008C:
		this.dzi(go);
	}

	// Token: 0x06002565 RID: 9573 RVA: 0x00128156 File Offset: 0x00126356
	[CompilerGenerated]
	private static void jte(TutorialManager a)
	{
		TutorialManager.<kvu>k__BackingField = a;
	}

	// Token: 0x06002566 RID: 9574 RVA: 0x00129860 File Offset: 0x00127A60
	private void oez(string a, int b, Vector3 c)
	{
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			Vector3 vector = TownMng.kli.altar.transform.position + c;
			TownMng.kli.cze(a, b, vector, a.tad(), a.tae());
			Debug.Log(string.Format(a.taf(), a, b, vector));
			return;
		}
		Debug.LogError(a.tag());
	}

	// Token: 0x06002567 RID: 9575 RVA: 0x001298E8 File Offset: 0x00127AE8
	private void eay()
	{
		this.isTutorialActive = false;
		this.isTutorialCompleted = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = true;
		UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = true;
		this.eai();
		if (this.altarTalkPanel != null)
		{
			this.altarTalkPanel.ClosePanel();
		}
		if (this.currentStep == go.ExtraTutorialCompleted)
		{
			MainController.kfg.saveManager.dlj(true);
			Debug.Log(a.tah());
			TownMng.kli.dbk();
			this.ebg();
		}
		else
		{
			MainController.kfg.saveManager.dlg(true);
			Debug.Log(a.tai());
		}
		MainController.kfg.saveManager.dlh(null);
		Debug.Log(a.taj());
	}

	// Token: 0x06002568 RID: 9576 RVA: 0x00125464 File Offset: 0x00123664
	private void jto(int a)
	{
		base.StartCoroutine(this.ebe(a));
	}

	// Token: 0x06002569 RID: 9577 RVA: 0x001299C2 File Offset: 0x00127BC2
	private void mab()
	{
		if (this.currentStep == (go)(-62))
		{
			Debug.Log(a.tak());
			this.dzi((go)80);
		}
	}

	// Token: 0x0600256A RID: 9578 RVA: 0x00127D5D File Offset: 0x00125F5D
	private IEnumerator ijq(int a)
	{
		a = Mathf.Max(1, a);
		num = Mathf.CeilToInt((float)a / 100f);
		num2 = a;
		int num4;
		for (i = 0; i < num; i = num4 + 1)
		{
			int num3 = Mathf.Min(100, num2);
			num2 -= num3;
			Vector3 vector = new Vector3(global::UnityEngine.Random.Range(-100f, 100f), global::UnityEngine.Random.Range(5f, 20f), -0.1f);
			if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
			{
				FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, vector);
				this.ebc(a.ku(), num3, vector);
			}
			if (i < num - 1)
			{
				yield return new WaitForSeconds(0.05f);
			}
			num4 = i;
		}
		Debug.Log(string.Format(a.sqj(), a, num));
		yield break;
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x001299E0 File Offset: 0x00127BE0
	private void fqa()
	{
		if (UIController.oac.pnAltar != null)
		{
			PnAltarDefault component = UIController.oac.pnAltar.GetComponent<PnAltarDefault>();
			if (component != null && component.HeroSettle_Button != null)
			{
				component.HeroSettle_Button.SetActive(true);
			}
		}
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x00129A34 File Offset: 0x00127C34
	private void erp()
	{
		if (this.kvy != null)
		{
			base.StopCoroutine(this.kvy);
			this.kvy = null;
			Debug.Log(a.tal());
		}
		if (this.kvz != null)
		{
			base.StopCoroutine(this.kvz);
			this.kvz = null;
			Debug.Log(a.tam());
		}
		if (this.altarTalkPanel != null && this.altarTalkPanel.isTalking)
		{
			this.altarTalkPanel.elm();
		}
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x00128FEB File Offset: 0x001271EB
	private void eap()
	{
		if (this.currentStep == go.SummonMonster)
		{
			this.eag();
		}
	}

	// Token: 0x0600256E RID: 9582 RVA: 0x00129AB1 File Offset: 0x00127CB1
	public bool eaj()
	{
		return this.currentStep >= go.SacrificeStart && this.currentStep < go.ExtraTutorialCompleted;
	}

	// Token: 0x0600256F RID: 9583 RVA: 0x00125F21 File Offset: 0x00124121
	private IEnumerator ila()
	{
		yield return null;
		if (this.tutorialSteps == null || this.tutorialSteps.Length == 0)
		{
			Debug.LogWarning(a.sqf());
			yield break;
		}
		this.ebm();
		yield break;
	}

	// Token: 0x06002570 RID: 9584 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void gwh()
	{
	}

	// Token: 0x06002571 RID: 9585 RVA: 0x00129AC9 File Offset: 0x00127CC9
	private void eao()
	{
		if (this.currentStep == go.CollectTax)
		{
			this.eag();
		}
	}

	// Token: 0x06002572 RID: 9586 RVA: 0x00129ADC File Offset: 0x00127CDC
	private void oks(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		Debug.Log(a.tan() + a);
		if (!(a == a.tao()) && !(a == a.tap()))
		{
			if (!(a == a.taq()))
			{
				if (!(a == a.tar()))
				{
					if (!(a == a.tas()))
					{
						Debug.LogWarning(a.tat() + a);
					}
					else if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
					{
						FXController.ntt.chb(FXController.ntt.fx_monster_born, TownMng.kli.altar.transform, new Vector3(-1575f, 1552f, -2826f));
						return;
					}
				}
				else if (FXController.ntt != null && TownMng.kli != null && TownMng.kli.altar != null)
				{
					FXController.ntt.chb(FXController.ntt.fx_smoke, TownMng.kli.altar.transform, new Vector3(3594f, 9504f, -2747f));
					return;
				}
			}
			else if (TownMng.kli != null && TownMng.kli.altar != null)
			{
				TownMng.kli.altar.GetComponent<AltarController>().yr();
				return;
			}
		}
	}

	// Token: 0x06002573 RID: 9587 RVA: 0x00129C70 File Offset: 0x00127E70
	private void jzl()
	{
		if (TownMng.kli == null)
		{
			return;
		}
		GameObject gameObject = null;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component = gameObject2.GetComponent<BuildingController>();
			if (component != null && component.bbn())
			{
				gameObject = gameObject2;
				break;
			}
		}
		if (gameObject != null)
		{
			TownMng.kli.dbj();
			Debug.Log(a.tau());
			return;
		}
		Debug.LogWarning(a.tav());
	}

	// Token: 0x06002574 RID: 9588 RVA: 0x00129D14 File Offset: 0x00127F14
	private void jwk()
	{
		if (UIController.oac.pnHeroInfo != null)
		{
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_rename.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_bury.gameObject.SetActive(false);
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().btn_kickout.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002575 RID: 9589 RVA: 0x00129D90 File Offset: 0x00127F90
	private void jnr()
	{
		this.eai();
		this.kvw++;
		TutorialStepData tutorialStepData = this.dzj(this.currentStep);
		Debug.Log(a.taw() + this.kvw.ToString() + a.tax() + ((tutorialStepData != null) ? tutorialStepData.dialogues.Length.ToString() : a.tay()));
		if (tutorialStepData != null && this.kvw < tutorialStepData.dialogues.Length)
		{
			this.eaa();
			return;
		}
		if (tutorialStepData != null && !string.IsNullOrEmpty(tutorialStepData.waitEventName))
		{
			Debug.Log(a.taz() + tutorialStepData.waitEventName);
			return;
		}
		Debug.Log(a.tba());
		this.eag();
	}

	// Token: 0x04000A59 RID: 2649
	[Header("引导步骤配置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialStepData[] tutorialSteps;

	// Token: 0x04000A5A RID: 2650
	[Header("祭坛对话引用")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PnAltarTalk altarTalkPanel;

	// Token: 0x04000A5B RID: 2651
	[Header("引导状态")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public go currentStep;

	// Token: 0x04000A5C RID: 2652
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isTutorialActive;

	// Token: 0x04000A5D RID: 2653
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isTutorialCompleted;

	// Token: 0x04000A5E RID: 2654
	private bool kvv;

	// Token: 0x04000A5F RID: 2655
	[Header("对话设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float defaultDialogueTime = 8f;

	// Token: 0x04000A60 RID: 2656
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float defaultDialogueDelay = 0.5f;

	// Token: 0x04000A61 RID: 2657
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float repeatInterval = 10f;

	// Token: 0x04000A62 RID: 2658
	private int kvw;

	// Token: 0x04000A63 RID: 2659
	private Dictionary<string, Action> kvx = new Dictionary<string, Action>();

	// Token: 0x04000A64 RID: 2660
	private Coroutine kvy;

	// Token: 0x04000A65 RID: 2661
	private Coroutine kvz;

	// Token: 0x04000A66 RID: 2662
	private GameObject kwa;
}
