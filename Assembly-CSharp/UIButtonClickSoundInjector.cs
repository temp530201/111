using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000019 RID: 25
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIButtonClickSoundInjector : MonoBehaviour
{
	// Token: 0x060000C3 RID: 195 RVA: 0x00007C93 File Offset: 0x00005E93
	private void lth(Button a)
	{
		a.onClick.AddListener(new UnityAction(this.vp));
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00007C93 File Offset: 0x00005E93
	private void del(Button a)
	{
		a.onClick.AddListener(new UnityAction(this.vp));
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00007C93 File Offset: 0x00005E93
	private void vo(Button a)
	{
		a.onClick.AddListener(new UnityAction(this.vp));
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00007CAC File Offset: 0x00005EAC
	[CompilerGenerated]
	private void dma()
	{
		AudioManager.nou.vh(this.clickSFXId, -4698f, null);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00007CEC File Offset: 0x00005EEC
	private void eze()
	{
		foreach (Button button in global::UnityEngine.Object.FindObjectsOfType<Button>(true))
		{
			this.vo(button);
		}
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00007D1C File Offset: 0x00005F1C
	[CompilerGenerated]
	private void vp()
	{
		AudioManager.nou.vh(this.clickSFXId, 1f, null);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00007D48 File Offset: 0x00005F48
	private void vn()
	{
		foreach (Button button in global::UnityEngine.Object.FindObjectsOfType<Button>(true))
		{
			this.vo(button);
		}
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00007D75 File Offset: 0x00005F75
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.vn();
	}

	// Token: 0x04000053 RID: 83
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string clickSFXId = a.gj();
}
