using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200034D RID: 845
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Gets the Transform from the GameObject. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SharedGameObjectToTransform : Action
	{
		// Token: 0x06003CA7 RID: 15527 RVA: 0x001A790B File Offset: 0x001A5B0B
		public virtual void hcs()
		{
			this.sharedGameObject = null;
			this.sharedTransform = null;
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x001A790B File Offset: 0x001A5B0B
		public virtual void hgb()
		{
			this.sharedGameObject = null;
			this.sharedTransform = null;
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x001A790B File Offset: 0x001A5B0B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.sharedGameObject = null;
			this.sharedTransform = null;
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x001A791B File Offset: 0x001A5B1B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.sharedGameObject.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedTransform.Value = this.sharedGameObject.Value.GetComponent<Transform>();
			return TaskStatus.Success;
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x001A790B File Offset: 0x001A5B0B
		public virtual void nxu()
		{
			this.sharedGameObject = null;
			this.sharedTransform = null;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x001A791B File Offset: 0x001A5B1B
		public virtual TaskStatus fsh()
		{
			if (this.sharedGameObject.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedTransform.Value = this.sharedGameObject.Value.GetComponent<Transform>();
			return TaskStatus.Success;
		}

		// Token: 0x040011C9 RID: 4553
		[Tooltip("The GameObject to get the Transform of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject sharedGameObject;

		// Token: 0x040011CA RID: 4554
		[RequiredField]
		[Tooltip("The Transform to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform sharedTransform;
	}
}
