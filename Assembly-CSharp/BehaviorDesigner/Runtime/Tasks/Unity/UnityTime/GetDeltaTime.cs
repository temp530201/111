using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime
{
	// Token: 0x0200031A RID: 794
	[TaskCategory("Unity/Time")]
	[TaskDescription("Returns the time in seconds it took to complete the last frame.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetDeltaTime : Action
	{
		// Token: 0x06003B36 RID: 15158 RVA: 0x001A54D8 File Offset: 0x001A36D8
		public virtual void bie()
		{
			this.storeResult = 4486f;
		}

		// Token: 0x06003B38 RID: 15160 RVA: 0x001A54EA File Offset: 0x001A36EA
		public virtual TaskStatus mxa()
		{
			this.storeResult.Value = Time.deltaTime;
			return TaskStatus.Success;
		}

		// Token: 0x06003B39 RID: 15161 RVA: 0x001A54EA File Offset: 0x001A36EA
		public virtual TaskStatus kwk()
		{
			this.storeResult.Value = Time.deltaTime;
			return TaskStatus.Success;
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x001A54EA File Offset: 0x001A36EA
		public virtual TaskStatus egv()
		{
			this.storeResult.Value = Time.deltaTime;
			return TaskStatus.Success;
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x001A54FD File Offset: 0x001A36FD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = 0f;
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x001A54EA File Offset: 0x001A36EA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.deltaTime;
			return TaskStatus.Success;
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x001A550F File Offset: 0x001A370F
		public virtual void ebe()
		{
			this.storeResult = -867f;
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x001A5521 File Offset: 0x001A3721
		public virtual void kch()
		{
			this.storeResult = -560f;
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x001A54EA File Offset: 0x001A36EA
		public virtual TaskStatus hfg()
		{
			this.storeResult.Value = Time.deltaTime;
			return TaskStatus.Success;
		}

		// Token: 0x04001159 RID: 4441
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
