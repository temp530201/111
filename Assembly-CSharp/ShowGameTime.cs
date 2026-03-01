using System;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200025D RID: 605
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ShowGameTime : MonoBehaviour
{
	// Token: 0x06003342 RID: 13122 RVA: 0x0018EC6C File Offset: 0x0018CE6C
	private void fcs()
	{
		this.text.text = GameTime.kek.ToString();
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x0018EC94 File Offset: 0x0018CE94
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.text.text = GameTime.kek.ToString();
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x0018ECBC File Offset: 0x0018CEBC
	private void flw()
	{
		this.text.text = GameTime.kek.ToString();
	}

	// Token: 0x06003346 RID: 13126 RVA: 0x0018ECE4 File Offset: 0x0018CEE4
	private void fwg()
	{
		this.text.text = GameTime.kek.ToString();
	}

	// Token: 0x04000EEB RID: 3819
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text;
}
