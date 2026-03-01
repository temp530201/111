using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime
{
	// Token: 0x0200031E RID: 798
	[TaskCategory("Unity/Time")]
	[TaskDescription("Sets the scale at which time is passing.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetTimeScale : Action
	{
		// Token: 0x06003B5B RID: 15195 RVA: 0x001A5632 File Offset: 0x001A3832
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Time.timeScale = this.timeScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x001A5645 File Offset: 0x001A3845
		public virtual void csc()
		{
			this.timeScale.Value = -2500f;
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x001A5632 File Offset: 0x001A3832
		public virtual TaskStatus mrp()
		{
			Time.timeScale = this.timeScale.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x001A5657 File Offset: 0x001A3857
		public virtual void lzv()
		{
			this.timeScale.Value = 5896f;
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x001A5669 File Offset: 0x001A3869
		public virtual void kwi()
		{
			this.timeScale.Value = -7662f;
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x001A567B File Offset: 0x001A387B
		public virtual void bzy()
		{
			this.timeScale.Value = -6116f;
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x001A568D File Offset: 0x001A388D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.timeScale.Value = 0f;
		}

		// Token: 0x0400115D RID: 4445
		[Tooltip("The timescale")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat timeScale;
	}
}
