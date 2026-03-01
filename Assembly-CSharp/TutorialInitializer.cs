using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020001C9 RID: 457
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TutorialInitializer : MonoBehaviour
{
	// Token: 0x0600249A RID: 9370 RVA: 0x00124158 File Offset: 0x00122358
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
			if (this.tutorialManager == null)
			{
				GameObject gameObject = new GameObject(a.soy());
				this.tutorialManager = gameObject.AddComponent<TutorialManager>();
			}
		}
		if (this.altarTalkPanel == null)
		{
			this.altarTalkPanel = global::UnityEngine.Object.FindObjectOfType<PnAltarTalk>();
			if (this.altarTalkPanel == null)
			{
				Debug.LogError(a.soz());
				return;
			}
		}
		if (this.tutorialTriggers == null)
		{
			this.tutorialTriggers = global::UnityEngine.Object.FindObjectOfType<TutorialTriggers>();
			if (this.tutorialTriggers == null)
			{
				GameObject gameObject2 = new GameObject(a.spa());
				this.tutorialTriggers = gameObject2.AddComponent<TutorialTriggers>();
			}
		}
		this.tutorialManager.altarTalkPanel = this.altarTalkPanel;
		this.dye();
		Debug.Log(a.spb() + ((this.tutorialManager.tutorialSteps != null) ? this.tutorialManager.tutorialSteps.Length.ToString() : a.bbz()));
	}

	// Token: 0x0600249B RID: 9371 RVA: 0x0012426B File Offset: 0x0012246B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		base.StartCoroutine(this.dyf());
	}

	// Token: 0x0600249C RID: 9372 RVA: 0x00124284 File Offset: 0x00122484
	private void gzk()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
			if (this.tutorialManager == null)
			{
				GameObject gameObject = new GameObject(a.spc());
				this.tutorialManager = gameObject.AddComponent<TutorialManager>();
			}
		}
		if (this.altarTalkPanel == null)
		{
			this.altarTalkPanel = global::UnityEngine.Object.FindObjectOfType<PnAltarTalk>();
			if (this.altarTalkPanel == null)
			{
				Debug.LogError(a.spd());
				return;
			}
		}
		if (this.tutorialTriggers == null)
		{
			this.tutorialTriggers = global::UnityEngine.Object.FindObjectOfType<TutorialTriggers>();
			if (this.tutorialTriggers == null)
			{
				GameObject gameObject2 = new GameObject(a.spe());
				this.tutorialTriggers = gameObject2.AddComponent<TutorialTriggers>();
			}
		}
		this.tutorialManager.altarTalkPanel = this.altarTalkPanel;
		this.dye();
		Debug.Log(a.spf() + ((this.tutorialManager.tutorialSteps != null) ? this.tutorialManager.tutorialSteps.Length.ToString() : a.spg()));
	}

	// Token: 0x0600249D RID: 9373 RVA: 0x0012426B File Offset: 0x0012246B
	private void bto()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		base.StartCoroutine(this.dyf());
	}

	// Token: 0x0600249F RID: 9375 RVA: 0x001243A6 File Offset: 0x001225A6
	public void dyg()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.eaz();
			return;
		}
		MainController.kfg.saveManager.dlk();
		Debug.Log(a.sph());
	}

	// Token: 0x060024A0 RID: 9376 RVA: 0x001243DB File Offset: 0x001225DB
	private IEnumerator ejp()
	{
		yield return null;
		this.tutorialTriggers.ect();
		Debug.Log(a.sow());
		yield break;
	}

	// Token: 0x060024A1 RID: 9377 RVA: 0x001243EC File Offset: 0x001225EC
	private void cbt()
	{
		if (this.tutorialData == null)
		{
			this.tutorialData = Resources.Load<TutorialData>(a.spi());
			if (this.tutorialData == null)
			{
				Debug.LogError(a.spj());
				return;
			}
		}
		List<TutorialStepData> list = new List<TutorialStepData>();
		foreach (TutorialData.StepData stepData in this.tutorialData.steps)
		{
			TutorialStepData tutorialStepData = new TutorialStepData();
			tutorialStepData.step = stepData.step;
			tutorialStepData.waitEventName = stepData.waitEventName;
			List<string> list2 = new List<string>();
			List<float> list3 = new List<float>();
			List<float> list4 = new List<float>();
			foreach (TutorialData.DialogueEntry dialogueEntry in stepData.dialogues)
			{
				list2.Add(dialogueEntry.text);
				list3.Add(dialogueEntry.displayTime);
				list4.Add(dialogueEntry.delayToNextDialogue);
			}
			tutorialStepData.dialogues = list2.ToArray();
			tutorialStepData.dialogueTimes = list3.ToArray();
			tutorialStepData.dialogueDelays = list4.ToArray();
			tutorialStepData.onStepStart = new UnityEvent();
			list.Add(tutorialStepData);
		}
		this.tutorialManager.tutorialSteps = list.ToArray();
	}

	// Token: 0x060024A2 RID: 9378 RVA: 0x0012452C File Offset: 0x0012272C
	private void fbm()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
			if (this.tutorialManager == null)
			{
				GameObject gameObject = new GameObject(a.spk());
				this.tutorialManager = gameObject.AddComponent<TutorialManager>();
			}
		}
		if (this.altarTalkPanel == null)
		{
			this.altarTalkPanel = global::UnityEngine.Object.FindObjectOfType<PnAltarTalk>();
			if (this.altarTalkPanel == null)
			{
				Debug.LogError(a.spl());
				return;
			}
		}
		if (this.tutorialTriggers == null)
		{
			this.tutorialTriggers = global::UnityEngine.Object.FindObjectOfType<TutorialTriggers>();
			if (this.tutorialTriggers == null)
			{
				GameObject gameObject2 = new GameObject(a.spm());
				this.tutorialTriggers = gameObject2.AddComponent<TutorialTriggers>();
			}
		}
		this.tutorialManager.altarTalkPanel = this.altarTalkPanel;
		this.dye();
		Debug.Log(a.spn() + ((this.tutorialManager.tutorialSteps != null) ? this.tutorialManager.tutorialSteps.Length.ToString() : a.spo()));
	}

	// Token: 0x060024A3 RID: 9379 RVA: 0x00124640 File Offset: 0x00122840
	private void dye()
	{
		if (this.tutorialData == null)
		{
			this.tutorialData = Resources.Load<TutorialData>(a.spp());
			if (this.tutorialData == null)
			{
				Debug.LogError(a.spq());
				return;
			}
		}
		List<TutorialStepData> list = new List<TutorialStepData>();
		foreach (TutorialData.StepData stepData in this.tutorialData.steps)
		{
			TutorialStepData tutorialStepData = new TutorialStepData();
			tutorialStepData.step = stepData.step;
			tutorialStepData.waitEventName = stepData.waitEventName;
			List<string> list2 = new List<string>();
			List<float> list3 = new List<float>();
			List<float> list4 = new List<float>();
			foreach (TutorialData.DialogueEntry dialogueEntry in stepData.dialogues)
			{
				list2.Add(dialogueEntry.text);
				list3.Add(dialogueEntry.displayTime);
				list4.Add(dialogueEntry.delayToNextDialogue);
			}
			tutorialStepData.dialogues = list2.ToArray();
			tutorialStepData.dialogueTimes = list3.ToArray();
			tutorialStepData.dialogueDelays = list4.ToArray();
			tutorialStepData.onStepStart = new UnityEvent();
			list.Add(tutorialStepData);
		}
		this.tutorialManager.tutorialSteps = list.ToArray();
	}

	// Token: 0x060024A4 RID: 9380 RVA: 0x00124780 File Offset: 0x00122980
	private void kkj()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
			if (this.tutorialManager == null)
			{
				GameObject gameObject = new GameObject(a.spr());
				this.tutorialManager = gameObject.AddComponent<TutorialManager>();
			}
		}
		if (this.altarTalkPanel == null)
		{
			this.altarTalkPanel = global::UnityEngine.Object.FindObjectOfType<PnAltarTalk>();
			if (this.altarTalkPanel == null)
			{
				Debug.LogError(a.sps());
				return;
			}
		}
		if (this.tutorialTriggers == null)
		{
			this.tutorialTriggers = global::UnityEngine.Object.FindObjectOfType<TutorialTriggers>();
			if (this.tutorialTriggers == null)
			{
				GameObject gameObject2 = new GameObject(a.spt());
				this.tutorialTriggers = gameObject2.AddComponent<TutorialTriggers>();
			}
		}
		this.tutorialManager.altarTalkPanel = this.altarTalkPanel;
		this.dye();
		Debug.Log(a.spu() + ((this.tutorialManager.tutorialSteps != null) ? this.tutorialManager.tutorialSteps.Length.ToString() : a.spv()));
	}

	// Token: 0x060024A5 RID: 9381 RVA: 0x001243DB File Offset: 0x001225DB
	private IEnumerator dyf()
	{
		yield return null;
		this.tutorialTriggers.ect();
		Debug.Log(a.sow());
		yield break;
	}

	// Token: 0x060024A6 RID: 9382 RVA: 0x0012426B File Offset: 0x0012246B
	private void kyz()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		base.StartCoroutine(this.dyf());
	}

	// Token: 0x060024A7 RID: 9383 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void dyd()
	{
	}

	// Token: 0x060024A8 RID: 9384 RVA: 0x00124894 File Offset: 0x00122A94
	private void lh()
	{
		if (this.tutorialData == null)
		{
			this.tutorialData = Resources.Load<TutorialData>(a.spw());
			if (this.tutorialData == null)
			{
				Debug.LogError(a.spx());
				return;
			}
		}
		List<TutorialStepData> list = new List<TutorialStepData>();
		foreach (TutorialData.StepData stepData in this.tutorialData.steps)
		{
			TutorialStepData tutorialStepData = new TutorialStepData();
			tutorialStepData.step = stepData.step;
			tutorialStepData.waitEventName = stepData.waitEventName;
			List<string> list2 = new List<string>();
			List<float> list3 = new List<float>();
			List<float> list4 = new List<float>();
			foreach (TutorialData.DialogueEntry dialogueEntry in stepData.dialogues)
			{
				list2.Add(dialogueEntry.text);
				list3.Add(dialogueEntry.displayTime);
				list4.Add(dialogueEntry.delayToNextDialogue);
			}
			tutorialStepData.dialogues = list2.ToArray();
			tutorialStepData.dialogueTimes = list3.ToArray();
			tutorialStepData.dialogueDelays = list4.ToArray();
			tutorialStepData.onStepStart = new UnityEvent();
			list.Add(tutorialStepData);
		}
		this.tutorialManager.tutorialSteps = list.ToArray();
	}

	// Token: 0x060024A9 RID: 9385 RVA: 0x001249D4 File Offset: 0x00122BD4
	private void dtm()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
			if (this.tutorialManager == null)
			{
				GameObject gameObject = new GameObject(a.spy());
				this.tutorialManager = gameObject.AddComponent<TutorialManager>();
			}
		}
		if (this.altarTalkPanel == null)
		{
			this.altarTalkPanel = global::UnityEngine.Object.FindObjectOfType<PnAltarTalk>();
			if (this.altarTalkPanel == null)
			{
				Debug.LogError(a.spz());
				return;
			}
		}
		if (this.tutorialTriggers == null)
		{
			this.tutorialTriggers = global::UnityEngine.Object.FindObjectOfType<TutorialTriggers>();
			if (this.tutorialTriggers == null)
			{
				GameObject gameObject2 = new GameObject(a.sqa());
				this.tutorialTriggers = gameObject2.AddComponent<TutorialTriggers>();
			}
		}
		this.tutorialManager.altarTalkPanel = this.altarTalkPanel;
		this.dye();
		Debug.Log(a.sqb() + ((this.tutorialManager.tutorialSteps != null) ? this.tutorialManager.tutorialSteps.Length.ToString() : a.sqc()));
	}

	// Token: 0x060024AA RID: 9386 RVA: 0x00124AE8 File Offset: 0x00122CE8
	private void kb()
	{
		if (this.tutorialData == null)
		{
			this.tutorialData = Resources.Load<TutorialData>(a.sqd());
			if (this.tutorialData == null)
			{
				Debug.LogError(a.sqe());
				return;
			}
		}
		List<TutorialStepData> list = new List<TutorialStepData>();
		foreach (TutorialData.StepData stepData in this.tutorialData.steps)
		{
			TutorialStepData tutorialStepData = new TutorialStepData();
			tutorialStepData.step = stepData.step;
			tutorialStepData.waitEventName = stepData.waitEventName;
			List<string> list2 = new List<string>();
			List<float> list3 = new List<float>();
			List<float> list4 = new List<float>();
			foreach (TutorialData.DialogueEntry dialogueEntry in stepData.dialogues)
			{
				list2.Add(dialogueEntry.text);
				list3.Add(dialogueEntry.displayTime);
				list4.Add(dialogueEntry.delayToNextDialogue);
			}
			tutorialStepData.dialogues = list2.ToArray();
			tutorialStepData.dialogueTimes = list3.ToArray();
			tutorialStepData.dialogueDelays = list4.ToArray();
			tutorialStepData.onStepStart = new UnityEvent();
			list.Add(tutorialStepData);
		}
		this.tutorialManager.tutorialSteps = list.ToArray();
	}

	// Token: 0x060024AB RID: 9387 RVA: 0x0012426B File Offset: 0x0012246B
	private void cla()
	{
		if (!this.enableTutorial)
		{
			return;
		}
		base.StartCoroutine(this.dyf());
	}

	// Token: 0x04000A30 RID: 2608
	[Header("教程管理器引用")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialManager tutorialManager;

	// Token: 0x04000A31 RID: 2609
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PnAltarTalk altarTalkPanel;

	// Token: 0x04000A32 RID: 2610
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialTriggers tutorialTriggers;

	// Token: 0x04000A33 RID: 2611
	[Header("教程数据")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialData tutorialData;

	// Token: 0x04000A34 RID: 2612
	[Header("设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableTutorial = true;
}
