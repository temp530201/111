using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020001CE RID: 462
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class TutorialStepData
{
	// Token: 0x04000A52 RID: 2642
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public go step;

	// Token: 0x04000A53 RID: 2643
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string[] dialogues;

	// Token: 0x04000A54 RID: 2644
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public UnityEvent onStepStart;

	// Token: 0x04000A55 RID: 2645
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string waitEventName;

	// Token: 0x04000A56 RID: 2646
	[Tooltip("每条对话的显示时间（秒）")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float[] dialogueTimes;

	// Token: 0x04000A57 RID: 2647
	[Tooltip("每条对话到下一条的间隔时间（秒）")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float[] dialogueDelays;
}
