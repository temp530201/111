using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003EF RID: 1007
	[TaskCategory("Unity/Math")]
	[TaskDescription("Sets an int value")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetInt : Action
	{
		// Token: 0x0600424A RID: 16970 RVA: 0x001B5972 File Offset: 0x001B3B72
		public virtual void ig()
		{
			this.intValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x001B598C File Offset: 0x001B3B8C
		public virtual TaskStatus jjn()
		{
			this.storeResult.Value = this.intValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x001B5972 File Offset: 0x001B3B72
		public virtual void zp()
		{
			this.intValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x001B598C File Offset: 0x001B3B8C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.intValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x001B598C File Offset: 0x001B3B8C
		public virtual TaskStatus hqw()
		{
			this.storeResult.Value = this.intValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004250 RID: 16976 RVA: 0x001B5972 File Offset: 0x001B3B72
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.intValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x04001428 RID: 5160
		[Tooltip("The int value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt intValue;

		// Token: 0x04001429 RID: 5161
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeResult;
	}
}
