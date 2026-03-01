using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000324 RID: 804
	[TaskCategory("Unity/String")]
	[TaskDescription("Stores a substring of the target string")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSubstring : Action
	{
		// Token: 0x06003B86 RID: 15238 RVA: 0x001A5A2A File Offset: 0x001A3C2A
		public virtual void gnc()
		{
			this.targetString = a.xsm();
			this.startIndex = 0;
			this.length = -1;
			this.storeResult = a.xsn();
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x001A5A64 File Offset: 0x001A3C64
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetString = a.s();
			this.startIndex = 0;
			this.length = -1;
			this.storeResult = a.s();
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x001A5AA0 File Offset: 0x001A3CA0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.length.Value != -1)
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value, this.length.Value);
			}
			else
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x001A5B35 File Offset: 0x001A3D35
		public virtual void mip()
		{
			this.targetString = a.xso();
			this.startIndex = 0;
			this.length = -1;
			this.storeResult = a.xsp();
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x001A5B70 File Offset: 0x001A3D70
		public virtual TaskStatus jeu()
		{
			if (this.length.Value != -1)
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value, this.length.Value);
			}
			else
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x001A5BE8 File Offset: 0x001A3DE8
		public virtual TaskStatus okp()
		{
			if (this.length.Value != -1)
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value, this.length.Value);
			}
			else
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x001A5C5D File Offset: 0x001A3E5D
		public virtual void jjt()
		{
			this.targetString = a.xsq();
			this.startIndex = 0;
			this.length = -1;
			this.storeResult = a.xsr();
		}

		// Token: 0x0400116B RID: 4459
		[Tooltip("The target string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString targetString;

		// Token: 0x0400116C RID: 4460
		[Tooltip("The start substring index")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt startIndex = 0;

		// Token: 0x0400116D RID: 4461
		[Tooltip("The length of the substring. Don't use if -1")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt length = -1;

		// Token: 0x0400116E RID: 4462
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;
	}
}
