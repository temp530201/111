using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000015 RID: 21
[CreateAssetMenu(fileName = "SFXRegistry", menuName = "Audio/SFX Registry")]
[NotObfuscatedCause("Class: Obfuscation of ScriptableObjects got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of ScriptableObjects got deactivated by settings.")]
public class SFXRegistry : ScriptableObject
{
	// Token: 0x06000090 RID: 144 RVA: 0x000064D4 File Offset: 0x000046D4
	public AudioClip vb(string a)
	{
		if (this._lookup == null)
		{
			this._lookup = new Dictionary<string, AudioClip>();
			foreach (SFXRegistry.SFXEntry sfxentry in this.sounds)
			{
				if (!this._lookup.ContainsKey(sfxentry.id))
				{
					this._lookup[sfxentry.id] = sfxentry.clip;
				}
			}
		}
		AudioClip audioClip;
		if (this._lookup.TryGetValue(a, out audioClip))
		{
			return audioClip;
		}
		Debug.LogWarning(a.gh() + a);
		return null;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00006580 File Offset: 0x00004780
	public AudioClip btp(string a)
	{
		if (this._lookup == null)
		{
			this._lookup = new Dictionary<string, AudioClip>();
			foreach (SFXRegistry.SFXEntry sfxentry in this.sounds)
			{
				if (!this._lookup.ContainsKey(sfxentry.id))
				{
					this._lookup[sfxentry.id] = sfxentry.clip;
				}
			}
		}
		AudioClip audioClip;
		if (this._lookup.TryGetValue(a, out audioClip))
		{
			return audioClip;
		}
		Debug.LogWarning(a.gi() + a);
		return null;
	}

	// Token: 0x04000043 RID: 67
	[NotObfuscatedCause("Is in ScriptableObject and this ScriptableObject gets not obfuscated: Obfuscation of ScriptableObjects got deactivated by settings.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<SFXRegistry.SFXEntry> sounds = new List<SFXRegistry.SFXEntry>();

	// Token: 0x04000044 RID: 68
	[NotObfuscatedCause("Is in ScriptableObject and this ScriptableObject gets not obfuscated: Obfuscation of ScriptableObjects got deactivated by settings.")]
	private Dictionary<string, AudioClip> _lookup;

	// Token: 0x02000016 RID: 22
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class SFXEntry
	{
		// Token: 0x04000045 RID: 69
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string id;

		// Token: 0x04000046 RID: 70
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public AudioClip clip;
	}
}
