using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000322 RID: 802
	[TaskCategory("Unity/String")]
	[TaskDescription("Stores the length of the string")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLength : Action
	{
		// Token: 0x06003B7A RID: 15226 RVA: 0x001A5998 File Offset: 0x001A3B98
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.targetString.Value.Length;
			return TaskStatus.Success;
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x001A59B6 File Offset: 0x001A3BB6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetString = a.s();
			this.storeResult = 0;
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x001A5998 File Offset: 0x001A3B98
		public virtual TaskStatus lut()
		{
			this.storeResult.Value = this.targetString.Value.Length;
			return TaskStatus.Success;
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x001A5998 File Offset: 0x001A3B98
		public virtual TaskStatus fhw()
		{
			this.storeResult.Value = this.targetString.Value.Length;
			return TaskStatus.Success;
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x001A59D4 File Offset: 0x001A3BD4
		public virtual void lau()
		{
			this.targetString = a.xsl();
			this.storeResult = 0;
		}

		// Token: 0x04001167 RID: 4455
		[Tooltip("The target string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString targetString;

		// Token: 0x04001168 RID: 4456
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeResult;
	}
}
