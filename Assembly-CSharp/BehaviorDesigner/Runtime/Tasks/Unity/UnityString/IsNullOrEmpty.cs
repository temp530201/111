using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000325 RID: 805
	[TaskCategory("Unity/String")]
	[TaskDescription("Returns success if the string is null or empty")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsNullOrEmpty : Conditional
	{
		// Token: 0x06003B8E RID: 15246 RVA: 0x001A5C97 File Offset: 0x001A3E97
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!string.IsNullOrEmpty(this.targetString.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x001A5CAE File Offset: 0x001A3EAE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetString = a.s();
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x001A5C97 File Offset: 0x001A3E97
		public virtual TaskStatus caw()
		{
			if (!string.IsNullOrEmpty(this.targetString.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x001A5CC0 File Offset: 0x001A3EC0
		public virtual void khd()
		{
			this.targetString = a.xss();
		}

		// Token: 0x0400116F RID: 4463
		[Tooltip("The target string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString targetString;
	}
}
