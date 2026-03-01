using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000323 RID: 803
	[TaskCategory("Unity/String")]
	[TaskDescription("Randomly selects a string from the array of strings.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRandomString : Action
	{
		// Token: 0x06003B81 RID: 15233 RVA: 0x001A59F2 File Offset: 0x001A3BF2
		public virtual TaskStatus kuf()
		{
			this.storeResult.Value = this.source[global::UnityEngine.Random.Range(0, this.source.Length)].Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B82 RID: 15234 RVA: 0x001A5A1A File Offset: 0x001A3C1A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.source = null;
			this.storeResult = null;
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x001A59F2 File Offset: 0x001A3BF2
		public virtual TaskStatus oob()
		{
			this.storeResult.Value = this.source[global::UnityEngine.Random.Range(0, this.source.Length)].Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x001A59F2 File Offset: 0x001A3BF2
		public virtual TaskStatus mii()
		{
			this.storeResult.Value = this.source[global::UnityEngine.Random.Range(0, this.source.Length)].Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x001A59F2 File Offset: 0x001A3BF2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.source[global::UnityEngine.Random.Range(0, this.source.Length)].Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001169 RID: 4457
		[Tooltip("The array of strings")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString[] source;

		// Token: 0x0400116A RID: 4458
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;
	}
}
