using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000326 RID: 806
	[TaskCategory("Unity/String")]
	[TaskDescription("Replaces a string with the new string")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Replace : Action
	{
		// Token: 0x06003B93 RID: 15251 RVA: 0x001A5CD2 File Offset: 0x001A3ED2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.targetString.Value.Replace(this.oldString.Value, this.newString.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x001A5D08 File Offset: 0x001A3F08
		public virtual void mil()
		{
			this.targetString = a.xst();
			this.oldString = a.xsu();
			this.newString = a.xsv();
			this.storeResult = a.xsw();
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x001A5D58 File Offset: 0x001A3F58
		public virtual void rp()
		{
			this.targetString = a.xsx();
			this.oldString = a.xsy();
			this.newString = a.xsz();
			this.storeResult = a.xta();
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x001A5DA8 File Offset: 0x001A3FA8
		public virtual void gax()
		{
			this.targetString = a.xtb();
			this.oldString = a.xtc();
			this.newString = a.xtd();
			this.storeResult = a.xte();
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x001A5DF8 File Offset: 0x001A3FF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetString = a.s();
			this.oldString = a.s();
			this.newString = a.s();
			this.storeResult = a.s();
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x001A5E48 File Offset: 0x001A4048
		public virtual void ihe()
		{
			this.targetString = a.xtf();
			this.oldString = a.xtg();
			this.newString = a.xth();
			this.storeResult = a.xti();
		}

		// Token: 0x04001170 RID: 4464
		[Tooltip("The target string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString targetString;

		// Token: 0x04001171 RID: 4465
		[Tooltip("The old replace")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString oldString;

		// Token: 0x04001172 RID: 4466
		[Tooltip("The new string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString newString;

		// Token: 0x04001173 RID: 4467
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;
	}
}
