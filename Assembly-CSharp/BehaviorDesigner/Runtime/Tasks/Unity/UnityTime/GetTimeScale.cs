using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime
{
	// Token: 0x0200031D RID: 797
	[TaskCategory("Unity/Time")]
	[TaskDescription("Returns the scale at which time is passing.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetTimeScale : Action
	{
		// Token: 0x06003B51 RID: 15185 RVA: 0x001A55D7 File Offset: 0x001A37D7
		public virtual void kmh()
		{
			this.storeResult = -7346f;
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x001A55E9 File Offset: 0x001A37E9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = 0f;
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x001A55FB File Offset: 0x001A37FB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.timeScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x001A55FB File Offset: 0x001A37FB
		public virtual TaskStatus ipe()
		{
			this.storeResult.Value = Time.timeScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x001A560E File Offset: 0x001A380E
		public virtual void mc()
		{
			this.storeResult = 5651f;
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x001A55FB File Offset: 0x001A37FB
		public virtual TaskStatus eez()
		{
			this.storeResult.Value = Time.timeScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x001A55FB File Offset: 0x001A37FB
		public virtual TaskStatus lry()
		{
			this.storeResult.Value = Time.timeScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x001A5620 File Offset: 0x001A3820
		public virtual void jew()
		{
			this.storeResult = 9325f;
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x001A55FB File Offset: 0x001A37FB
		public virtual TaskStatus dfp()
		{
			this.storeResult.Value = Time.timeScale;
			return TaskStatus.Success;
		}

		// Token: 0x0400115C RID: 4444
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
