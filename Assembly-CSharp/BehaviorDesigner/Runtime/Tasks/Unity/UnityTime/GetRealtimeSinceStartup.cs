using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime
{
	// Token: 0x0200031B RID: 795
	[TaskCategory("Unity/Time")]
	[TaskDescription("Returns the real time in seconds since the game started.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRealtimeSinceStartup : Action
	{
		// Token: 0x06003B40 RID: 15168 RVA: 0x001A5533 File Offset: 0x001A3733
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Time.realtimeSinceStartup;
			return TaskStatus.Success;
		}

		// Token: 0x06003B41 RID: 15169 RVA: 0x001A5533 File Offset: 0x001A3733
		public virtual TaskStatus ome()
		{
			this.storeResult.Value = Time.realtimeSinceStartup;
			return TaskStatus.Success;
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x001A5533 File Offset: 0x001A3733
		public virtual TaskStatus hbr()
		{
			this.storeResult.Value = Time.realtimeSinceStartup;
			return TaskStatus.Success;
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x001A5533 File Offset: 0x001A3733
		public virtual TaskStatus csk()
		{
			this.storeResult.Value = Time.realtimeSinceStartup;
			return TaskStatus.Success;
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x001A5533 File Offset: 0x001A3733
		public virtual TaskStatus dwz()
		{
			this.storeResult.Value = Time.realtimeSinceStartup;
			return TaskStatus.Success;
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x001A5546 File Offset: 0x001A3746
		public virtual void jqm()
		{
			this.storeResult = -8138f;
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x001A5558 File Offset: 0x001A3758
		public virtual void kje()
		{
			this.storeResult = -8231f;
		}

		// Token: 0x06003B48 RID: 15176 RVA: 0x001A556A File Offset: 0x001A376A
		public virtual void cri()
		{
			this.storeResult = -6355f;
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x001A557C File Offset: 0x001A377C
		public virtual void gqw()
		{
			this.storeResult = 4141f;
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x001A558E File Offset: 0x001A378E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = 0f;
		}

		// Token: 0x0400115A RID: 4442
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
