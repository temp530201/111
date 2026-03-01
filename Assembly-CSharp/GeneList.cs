using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001FD RID: 509
[CreateAssetMenu(fileName = "GeneList", menuName = "ScriptableObject/GeneList")]
[NotObfuscatedCause("Class: Obfuscation of ScriptableObjects got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of ScriptableObjects got deactivated by settings.")]
public class GeneList : ScriptableObject
{
	// Token: 0x04000BC1 RID: 3009
	[NotObfuscatedCause("Is in ScriptableObject and this ScriptableObject gets not obfuscated: Obfuscation of ScriptableObjects got deactivated by settings.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] geneSprite;
}
