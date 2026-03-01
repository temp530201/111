using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000148 RID: 328
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TextDisplay : MonoBehaviour
{
	// Token: 0x0600189F RID: 6303 RVA: 0x000CE1B7 File Offset: 0x000CC3B7
	private IEnumerator ctv(string a)
	{
		this.uiText = base.GetComponent<TextMeshProUGUI>();
		this.uiText.text = a.s();
		foreach (char c in a)
		{
			if (c == '\n')
			{
				TextMeshProUGUI textMeshProUGUI = this.uiText;
				textMeshProUGUI.text += a.hvq();
			}
			else
			{
				TextMeshProUGUI textMeshProUGUI2 = this.uiText;
				textMeshProUGUI2.text += c.ToString();
				if (a[a.Length - 1] == c)
				{
					yield return new WaitForSeconds(1f);
					if (base.transform.parent != null)
					{
						global::UnityEngine.Object.Destroy(base.transform.parent.gameObject);
					}
				}
				this.uiText.text = this.uiText.text.Replace(a.kwm(), a.hvq());
				yield return new WaitForSeconds(this.delay);
			}
		}
		string text = null;
		yield break;
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x000CE1CD File Offset: 0x000CC3CD
	public void ctw(string a)
	{
		this.kji = a;
		Debug.Log(a.kwn() + this.kji);
		base.StartCoroutine(this.ctv(this.kji));
	}

	// Token: 0x04000757 RID: 1879
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI uiText;

	// Token: 0x04000758 RID: 1880
	private string kji;

	// Token: 0x04000759 RID: 1881
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay = 0.1f;

	// Token: 0x0400075A RID: 1882
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float exitTime = 2f;
}
