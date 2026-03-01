using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000320 RID: 800
	[TaskCategory("Unity/String")]
	[TaskDescription("Compares the first string to the second string. Returns an int which indicates whether the first string precedes, matches, or follows the second string.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareTo : Action
	{
		// Token: 0x06003B68 RID: 15208 RVA: 0x001A5747 File Offset: 0x001A3947
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x001A5747 File Offset: 0x001A3947
		public virtual TaskStatus hmx()
		{
			this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003B6B RID: 15211 RVA: 0x001A5747 File Offset: 0x001A3947
		public virtual TaskStatus juj()
		{
			this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x001A5747 File Offset: 0x001A3947
		public virtual TaskStatus mrn()
		{
			this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x001A5770 File Offset: 0x001A3970
		public virtual void mke()
		{
			this.firstString = a.xse();
			this.secondString = a.xsf();
			this.storeResult = 0;
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x001A579E File Offset: 0x001A399E
		public virtual void d()
		{
			this.firstString = a.xsg();
			this.secondString = a.xsh();
			this.storeResult = 0;
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x001A57CC File Offset: 0x001A39CC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.firstString = a.s();
			this.secondString = a.s();
			this.storeResult = 0;
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x001A5747 File Offset: 0x001A3947
		public virtual TaskStatus nlp()
		{
			this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04001160 RID: 4448
		[Tooltip("The string to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString firstString;

		// Token: 0x04001161 RID: 4449
		[Tooltip("The string to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString secondString;

		// Token: 0x04001162 RID: 4450
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeResult;
	}
}
