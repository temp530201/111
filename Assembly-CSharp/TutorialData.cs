using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001C6 RID: 454
[CreateAssetMenu(fileName = "TutorialData", menuName = "Tutorial/Tutorial Data", order = 1)]
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of ScriptableObjects got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of ScriptableObjects got deactivated by settings.")]
public class TutorialData : ScriptableObject
{
	// Token: 0x06002494 RID: 9364 RVA: 0x00124038 File Offset: 0x00122238
	public string dxy(go a)
	{
		foreach (TutorialData.StepData stepData in this.steps)
		{
			if (stepData.step == a)
			{
				return stepData.waitEventName;
			}
		}
		return a.s();
	}

	// Token: 0x06002495 RID: 9365 RVA: 0x00124074 File Offset: 0x00122274
	public string lsi(go a)
	{
		foreach (TutorialData.StepData stepData in this.steps)
		{
			if (stepData.step == a)
			{
				return stepData.waitEventName;
			}
		}
		return a.sot();
	}

	// Token: 0x06002496 RID: 9366 RVA: 0x001240B0 File Offset: 0x001222B0
	public TutorialData.DialogueEntry[] dxx(go a)
	{
		foreach (TutorialData.StepData stepData in this.steps)
		{
			if (stepData.step == a)
			{
				return stepData.dialogues;
			}
		}
		return null;
	}

	// Token: 0x06002497 RID: 9367 RVA: 0x001240E8 File Offset: 0x001222E8
	public string bfj(go a)
	{
		foreach (TutorialData.StepData stepData in this.steps)
		{
			if (stepData.step == a)
			{
				return stepData.waitEventName;
			}
		}
		return a.sou();
	}

	// Token: 0x04000A27 RID: 2599
	[NotObfuscatedCause("Is in ScriptableObject and this ScriptableObject gets not obfuscated: Obfuscation of ScriptableObjects got deactivated by settings.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TutorialData.StepData[] steps;

	// Token: 0x020001C7 RID: 455
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class DialogueEntry
	{
		// Token: 0x04000A28 RID: 2600
		[TextArea(3, 10)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string text;

		// Token: 0x04000A29 RID: 2601
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float displayTime = 5f;

		// Token: 0x04000A2A RID: 2602
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float delayToNextDialogue = 0.1f;

		// Token: 0x04000A2B RID: 2603
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string altarAnimation = a.s();

		// Token: 0x04000A2C RID: 2604
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string effectName = a.s();
	}

	// Token: 0x020001C8 RID: 456
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class StepData
	{
		// Token: 0x04000A2D RID: 2605
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public go step;

		// Token: 0x04000A2E RID: 2606
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public TutorialData.DialogueEntry[] dialogues;

		// Token: 0x04000A2F RID: 2607
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string waitEventName;
	}
}
