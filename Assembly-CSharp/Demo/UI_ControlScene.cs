using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x02000277 RID: 631
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class UI_ControlScene : MonoBehaviour
	{
		// Token: 0x0600347C RID: 13436 RVA: 0x00192A6E File Offset: 0x00190C6E
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			this.m_ButtonFPS.onClick.AddListener(new UnityAction(this.fih));
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x00192A8C File Offset: 0x00190C8C
		private void wu()
		{
			int num = 0;
			int.TryParse(this.m_InputField_FPS.text, out num);
			Mathf.Max(1, num);
			Application.targetFrameRate = num;
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x00192A6E File Offset: 0x00190C6E
		private void iqe()
		{
			this.m_ButtonFPS.onClick.AddListener(new UnityAction(this.fih));
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x00192A6E File Offset: 0x00190C6E
		private void nta()
		{
			this.m_ButtonFPS.onClick.AddListener(new UnityAction(this.fih));
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x00192ABC File Offset: 0x00190CBC
		private void fih()
		{
			int num = 0;
			int.TryParse(this.m_InputField_FPS.text, out num);
			Mathf.Max(1, num);
			Application.targetFrameRate = num;
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x00192AEC File Offset: 0x00190CEC
		private void ljf()
		{
			int num = 0;
			int.TryParse(this.m_InputField_FPS.text, out num);
			Mathf.Max(1, num);
			Application.targetFrameRate = num;
		}

		// Token: 0x04000F54 RID: 3924
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonFPS;

		// Token: 0x04000F55 RID: 3925
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InputField m_InputField_FPS;
	}
}
