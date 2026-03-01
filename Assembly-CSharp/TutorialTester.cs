using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001D5 RID: 469
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TutorialTester : MonoBehaviour
{
	// Token: 0x060025C7 RID: 9671 RVA: 0x0012A8F4 File Offset: 0x00128AF4
	public void lhp()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.eag();
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbb() + this.tutorialManager.currentStep.ToString());
		}
	}

	// Token: 0x060025C8 RID: 9672 RVA: 0x0012A964 File Offset: 0x00128B64
	public void kal()
	{
		if (this.tutorialManager != null && this.eventSelector != null)
		{
			string text = this.kwb[this.eventSelector.value];
			this.tutorialManager.eah(text);
			Debug.Log(a.tbc() + text);
		}
	}

	// Token: 0x060025C9 RID: 9673 RVA: 0x0012A9C0 File Offset: 0x00128BC0
	private void lyp()
	{
		if (this.stepSelector != null)
		{
			this.stepSelector.ClearOptions();
			List<string> list = new List<string>();
			foreach (string text in Enum.GetNames(typeof(go)))
			{
				list.Add(text);
			}
			this.stepSelector.AddOptions(list);
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
			this.stepSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebo));
		}
		if (this.eventSelector != null)
		{
			this.eventSelector.ClearOptions();
			this.eventSelector.AddOptions(this.kwb);
			this.eventSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebp));
		}
		if (this.triggerEventButton != null)
		{
			this.triggerEventButton.onClick.AddListener(new UnityAction(this.ebq));
		}
		if (this.startTutorialButton != null)
		{
			this.startTutorialButton.onClick.AddListener(new UnityAction(this.ebr));
		}
		if (this.nextStepButton != null)
		{
			this.nextStepButton.onClick.AddListener(new UnityAction(this.ebs));
		}
		if (this.resetTutorialButton != null)
		{
			this.resetTutorialButton.onClick.AddListener(new UnityAction(this.ebt));
		}
	}

	// Token: 0x060025CA RID: 9674 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void ebp(int a)
	{
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x0012AB44 File Offset: 0x00128D44
	public void ebq()
	{
		if (this.tutorialManager != null && this.eventSelector != null)
		{
			string text = this.kwb[this.eventSelector.value];
			this.tutorialManager.eah(text);
			Debug.Log(a.tbd() + text);
		}
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x0012ABA0 File Offset: 0x00128DA0
	public void jqc()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzg();
			Debug.Log(a.tbe());
		}
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x0012ABC8 File Offset: 0x00128DC8
	private void gvy()
	{
		if (this.tutorialManager != null && this.stepSelector != null && this.stepSelector.value != (int)this.tutorialManager.currentStep)
		{
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
		}
	}

	// Token: 0x060025CE RID: 9678 RVA: 0x0012AC20 File Offset: 0x00128E20
	public void dle()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.eag();
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbf() + this.tutorialManager.currentStep.ToString());
		}
	}

	// Token: 0x060025CF RID: 9679 RVA: 0x0012AC90 File Offset: 0x00128E90
	public void dnk()
	{
		if (this.tutorialManager != null && this.eventSelector != null)
		{
			string text = this.kwb[this.eventSelector.value];
			this.tutorialManager.eah(text);
			Debug.Log(a.tbg() + text);
		}
	}

	// Token: 0x060025D0 RID: 9680 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lir(int a)
	{
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x0012ACEC File Offset: 0x00128EEC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
		}
		if (this.tutorialData == null)
		{
			this.tutorialData = Resources.Load<TutorialData>(a.spp());
		}
		this.ebn();
	}

	// Token: 0x060025D2 RID: 9682 RVA: 0x0012AD2B File Offset: 0x00128F2B
	public void ebo(int a)
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzi((go)a);
		}
	}

	// Token: 0x060025D3 RID: 9683 RVA: 0x0012AD48 File Offset: 0x00128F48
	private void hwz()
	{
		if (this.tutorialManager != null && this.stepSelector != null && this.stepSelector.value != (int)this.tutorialManager.currentStep)
		{
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
		}
	}

	// Token: 0x060025D4 RID: 9684 RVA: 0x0012ADA0 File Offset: 0x00128FA0
	private void euk()
	{
		if (this.stepSelector != null)
		{
			this.stepSelector.ClearOptions();
			List<string> list = new List<string>();
			foreach (string text in Enum.GetNames(typeof(go)))
			{
				list.Add(text);
			}
			this.stepSelector.AddOptions(list);
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
			this.stepSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebo));
		}
		if (this.eventSelector != null)
		{
			this.eventSelector.ClearOptions();
			this.eventSelector.AddOptions(this.kwb);
			this.eventSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebp));
		}
		if (this.triggerEventButton != null)
		{
			this.triggerEventButton.onClick.AddListener(new UnityAction(this.ebq));
		}
		if (this.startTutorialButton != null)
		{
			this.startTutorialButton.onClick.AddListener(new UnityAction(this.ebr));
		}
		if (this.nextStepButton != null)
		{
			this.nextStepButton.onClick.AddListener(new UnityAction(this.ebs));
		}
		if (this.resetTutorialButton != null)
		{
			this.resetTutorialButton.onClick.AddListener(new UnityAction(this.ebt));
		}
	}

	// Token: 0x060025D5 RID: 9685 RVA: 0x0012AF24 File Offset: 0x00129124
	private void coj()
	{
		if (this.stepSelector != null)
		{
			this.stepSelector.ClearOptions();
			List<string> list = new List<string>();
			foreach (string text in Enum.GetNames(typeof(go)))
			{
				list.Add(text);
			}
			this.stepSelector.AddOptions(list);
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
			this.stepSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebo));
		}
		if (this.eventSelector != null)
		{
			this.eventSelector.ClearOptions();
			this.eventSelector.AddOptions(this.kwb);
			this.eventSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebp));
		}
		if (this.triggerEventButton != null)
		{
			this.triggerEventButton.onClick.AddListener(new UnityAction(this.ebq));
		}
		if (this.startTutorialButton != null)
		{
			this.startTutorialButton.onClick.AddListener(new UnityAction(this.ebr));
		}
		if (this.nextStepButton != null)
		{
			this.nextStepButton.onClick.AddListener(new UnityAction(this.ebs));
		}
		if (this.resetTutorialButton != null)
		{
			this.resetTutorialButton.onClick.AddListener(new UnityAction(this.ebt));
		}
	}

	// Token: 0x060025D6 RID: 9686 RVA: 0x0012B0A8 File Offset: 0x001292A8
	public void edf()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.eag();
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbh() + this.tutorialManager.currentStep.ToString());
		}
	}

	// Token: 0x060025D7 RID: 9687 RVA: 0x0012B118 File Offset: 0x00129318
	public void rm()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.eag();
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbi() + this.tutorialManager.currentStep.ToString());
		}
	}

	// Token: 0x060025D8 RID: 9688 RVA: 0x0012B188 File Offset: 0x00129388
	private void ebn()
	{
		if (this.stepSelector != null)
		{
			this.stepSelector.ClearOptions();
			List<string> list = new List<string>();
			foreach (string text in Enum.GetNames(typeof(go)))
			{
				list.Add(text);
			}
			this.stepSelector.AddOptions(list);
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
			this.stepSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebo));
		}
		if (this.eventSelector != null)
		{
			this.eventSelector.ClearOptions();
			this.eventSelector.AddOptions(this.kwb);
			this.eventSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebp));
		}
		if (this.triggerEventButton != null)
		{
			this.triggerEventButton.onClick.AddListener(new UnityAction(this.ebq));
		}
		if (this.startTutorialButton != null)
		{
			this.startTutorialButton.onClick.AddListener(new UnityAction(this.ebr));
		}
		if (this.nextStepButton != null)
		{
			this.nextStepButton.onClick.AddListener(new UnityAction(this.ebs));
		}
		if (this.resetTutorialButton != null)
		{
			this.resetTutorialButton.onClick.AddListener(new UnityAction(this.ebt));
		}
	}

	// Token: 0x060025D9 RID: 9689 RVA: 0x0012B30C File Offset: 0x0012950C
	private void dtl()
	{
		if (this.tutorialManager != null && this.stepSelector != null && this.stepSelector.value != (int)this.tutorialManager.currentStep)
		{
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
		}
	}

	// Token: 0x060025DA RID: 9690 RVA: 0x0012B364 File Offset: 0x00129564
	public void sm()
	{
		if (this.tutorialManager != null && this.eventSelector != null)
		{
			string text = this.kwb[this.eventSelector.value];
			this.tutorialManager.eah(text);
			Debug.Log(a.tbj() + text);
		}
	}

	// Token: 0x060025DC RID: 9692 RVA: 0x0012B420 File Offset: 0x00129620
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.tutorialManager != null && this.stepSelector != null && this.stepSelector.value != (int)this.tutorialManager.currentStep)
		{
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
		}
	}

	// Token: 0x060025DD RID: 9693 RVA: 0x0012B478 File Offset: 0x00129678
	public void gmg()
	{
		if (this.tutorialManager != null && this.eventSelector != null)
		{
			string text = this.kwb[this.eventSelector.value];
			this.tutorialManager.eah(text);
			Debug.Log(a.tbk() + text);
		}
	}

	// Token: 0x060025DE RID: 9694 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cua(int a)
	{
	}

	// Token: 0x060025DF RID: 9695 RVA: 0x0012B4D4 File Offset: 0x001296D4
	public void kfd()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzg();
			Debug.Log(a.tbl());
		}
	}

	// Token: 0x060025E0 RID: 9696 RVA: 0x0012B4F9 File Offset: 0x001296F9
	public void ebr()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzg();
			Debug.Log(a.tbm());
		}
	}

	// Token: 0x060025E1 RID: 9697 RVA: 0x0012B51E File Offset: 0x0012971E
	public void kys()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzg();
			Debug.Log(a.tbn());
		}
	}

	// Token: 0x060025E2 RID: 9698 RVA: 0x0012AD2B File Offset: 0x00128F2B
	public void hkp(int a)
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzi((go)a);
		}
	}

	// Token: 0x060025E3 RID: 9699 RVA: 0x0012B544 File Offset: 0x00129744
	private void qu()
	{
		if (this.stepSelector != null)
		{
			this.stepSelector.ClearOptions();
			List<string> list = new List<string>();
			foreach (string text in Enum.GetNames(typeof(go)))
			{
				list.Add(text);
			}
			this.stepSelector.AddOptions(list);
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
			this.stepSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebo));
		}
		if (this.eventSelector != null)
		{
			this.eventSelector.ClearOptions();
			this.eventSelector.AddOptions(this.kwb);
			this.eventSelector.onValueChanged.AddListener(new UnityAction<int>(this.ebp));
		}
		if (this.triggerEventButton != null)
		{
			this.triggerEventButton.onClick.AddListener(new UnityAction(this.ebq));
		}
		if (this.startTutorialButton != null)
		{
			this.startTutorialButton.onClick.AddListener(new UnityAction(this.ebr));
		}
		if (this.nextStepButton != null)
		{
			this.nextStepButton.onClick.AddListener(new UnityAction(this.ebs));
		}
		if (this.resetTutorialButton != null)
		{
			this.resetTutorialButton.onClick.AddListener(new UnityAction(this.ebt));
		}
	}

	// Token: 0x060025E4 RID: 9700 RVA: 0x0012B6C8 File Offset: 0x001298C8
	public void ebs()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.eag();
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbo() + this.tutorialManager.currentStep.ToString());
		}
	}

	// Token: 0x060025E5 RID: 9701 RVA: 0x0012B738 File Offset: 0x00129938
	public void ebt()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.currentStep = go.NotStarted;
			this.tutorialManager.isTutorialActive = false;
			this.tutorialManager.isTutorialCompleted = false;
			if (MainController.kfg != null && MainController.kfg.saveManager != null)
			{
				MainController.kfg.saveManager.dlg(false);
			}
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbp());
		}
	}

	// Token: 0x060025E6 RID: 9702 RVA: 0x0012B7D8 File Offset: 0x001299D8
	public void bvm()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.currentStep = go.NotStarted;
			this.tutorialManager.isTutorialActive = false;
			this.tutorialManager.isTutorialCompleted = false;
			if (MainController.kfg != null && MainController.kfg.saveManager != null)
			{
				MainController.kfg.saveManager.dlg(false);
			}
			if (this.stepSelector != null)
			{
				this.stepSelector.value = (int)this.tutorialManager.currentStep;
			}
			Debug.Log(a.tbq());
		}
	}

	// Token: 0x060025E7 RID: 9703 RVA: 0x0012B877 File Offset: 0x00129A77
	private void gtu()
	{
		if (this.tutorialManager == null)
		{
			this.tutorialManager = global::UnityEngine.Object.FindObjectOfType<TutorialManager>();
		}
		if (this.tutorialData == null)
		{
			this.tutorialData = Resources.Load<TutorialData>(a.tbr());
		}
		this.ebn();
	}

	// Token: 0x060025E8 RID: 9704 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void iey(int a)
	{
	}

	// Token: 0x060025E9 RID: 9705 RVA: 0x0012B8B8 File Offset: 0x00129AB8
	private void gqh()
	{
		if (this.tutorialManager != null && this.stepSelector != null && this.stepSelector.value != (int)this.tutorialManager.currentStep)
		{
			this.stepSelector.value = (int)this.tutorialManager.currentStep;
		}
	}

	// Token: 0x060025EA RID: 9706 RVA: 0x0012B90F File Offset: 0x00129B0F
	public void mcj()
	{
		if (this.tutorialManager != null)
		{
			this.tutorialManager.dzg();
			Debug.Log(a.tbs());
		}
	}

	// Token: 0x04000A81 RID: 2689
	[Header("引用")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialManager tutorialManager;

	// Token: 0x04000A82 RID: 2690
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialData tutorialData;

	// Token: 0x04000A83 RID: 2691
	[Header("UI组件")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dropdown stepSelector;

	// Token: 0x04000A84 RID: 2692
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button triggerEventButton;

	// Token: 0x04000A85 RID: 2693
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dropdown eventSelector;

	// Token: 0x04000A86 RID: 2694
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button startTutorialButton;

	// Token: 0x04000A87 RID: 2695
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button nextStepButton;

	// Token: 0x04000A88 RID: 2696
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button resetTutorialButton;

	// Token: 0x04000A89 RID: 2697
	private List<string> kwb = new List<string>
	{
		a.ssh(),
		a.ssi(),
		a.ssl(),
		a.ssm(),
		a.sso(),
		a.ssp()
	};
}
