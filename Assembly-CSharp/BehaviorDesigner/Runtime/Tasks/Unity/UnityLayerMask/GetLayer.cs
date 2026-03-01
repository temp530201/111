using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLayerMask
{
	// Token: 0x02000402 RID: 1026
	[TaskCategory("Unity/LayerMask")]
	[TaskDescription("Gets the layer of a GameObject.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLayer : Action
	{
		// Token: 0x060042FD RID: 17149 RVA: 0x001B7478 File Offset: 0x001B5678
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			this.storeResult.Value = LayerMask.LayerToName(defaultGameObject.layer);
			return TaskStatus.Success;
		}

		// Token: 0x060042FE RID: 17150 RVA: 0x001B74AE File Offset: 0x001B56AE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = a.s();
		}

		// Token: 0x060042FF RID: 17151 RVA: 0x001B74C7 File Offset: 0x001B56C7
		public virtual void hui()
		{
			this.targetGameObject = null;
			this.storeResult = a.ydl();
		}

		// Token: 0x06004301 RID: 17153 RVA: 0x001B74E0 File Offset: 0x001B56E0
		public virtual void ixl()
		{
			this.targetGameObject = null;
			this.storeResult = a.ydm();
		}

		// Token: 0x06004302 RID: 17154 RVA: 0x001B74F9 File Offset: 0x001B56F9
		public virtual void eff()
		{
			this.targetGameObject = null;
			this.storeResult = a.ydn();
		}

		// Token: 0x04001472 RID: 5234
		[Tooltip("The GameObject to set the layer of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001473 RID: 5235
		[Tooltip("The name of the layer to get")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;
	}
}
