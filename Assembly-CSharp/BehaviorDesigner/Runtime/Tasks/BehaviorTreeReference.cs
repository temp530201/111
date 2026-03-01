using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200029D RID: 669
	[TaskDescription("Behavior Tree Reference allows you to run another behavior tree within the current behavior tree.")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer/external-behavior-trees/")]
	[TaskIcon("BehaviorTreeReferenceIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class BehaviorTreeReference : BehaviorReference
	{
	}
}
