using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x0200031F RID: 799
	[TaskCategory("Unity/String")]
	[TaskDescription("Creates a string from multiple other strings.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class BuildString : Action
	{
		// Token: 0x06003B63 RID: 15203 RVA: 0x001A569F File Offset: 0x001A389F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.source = null;
			this.storeResult = null;
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x001A569F File Offset: 0x001A389F
		public virtual void nke()
		{
			this.source = null;
			this.storeResult = null;
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x001A56B0 File Offset: 0x001A38B0
		public virtual TaskStatus cdf()
		{
			for (int i = 0; i < this.source.Length; i++)
			{
				SharedString sharedString = this.storeResult;
				string value = sharedString.Value;
				SharedString sharedString2 = this.source[i];
				sharedString.Value = value + ((sharedString2 != null) ? sharedString2.ToString() : null);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x001A56FC File Offset: 0x001A38FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.source.Length; i++)
			{
				SharedString sharedString = this.storeResult;
				string value = sharedString.Value;
				SharedString sharedString2 = this.source[i];
				sharedString.Value = value + ((sharedString2 != null) ? sharedString2.ToString() : null);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400115E RID: 4446
		[Tooltip("The array of strings")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString[] source;

		// Token: 0x0400115F RID: 4447
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;
	}
}
