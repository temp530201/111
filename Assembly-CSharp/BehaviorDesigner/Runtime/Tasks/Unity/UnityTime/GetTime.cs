using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime
{
	// Token: 0x0200031C RID: 796
	[TaskCategory("Unity/Time")]
	[TaskDescription("Returns the time in second since the start of the game.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetTime : Action
	{
		// Token: 0x06003B4B RID: 15179 RVA: 0x001A55A0 File Offset: 0x001A37A0
		public virtual void nqw()
		{
			this.storeResult = 6945f;
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x001A55B2 File Offset: 0x001A37B2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = 0f;
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x001A55C4 File Offset: 0x001A37C4
		public virtual TaskStatus mft()
		{
			this.storeResult.Value = Time.time;
			return TaskStatus.Success;
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x001A55C4 File Offset: 0x001A37C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.time;
			return TaskStatus.Success;
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x001A55C4 File Offset: 0x001A37C4
		public virtual TaskStatus laz()
		{
			this.storeResult.Value = Time.time;
			return TaskStatus.Success;
		}

		// Token: 0x0400115B RID: 4443
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
