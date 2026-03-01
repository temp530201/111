using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLayerMask
{
	// Token: 0x02000403 RID: 1027
	[TaskCategory("Unity/LayerMask")]
	[TaskDescription("Sets the layer of a GameObject.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetLayer : Action
	{
		// Token: 0x06004303 RID: 17155 RVA: 0x001B7512 File Offset: 0x001B5712
		public virtual void bkr()
		{
			this.targetGameObject = null;
			this.layerName = a.ydo();
		}

		// Token: 0x06004304 RID: 17156 RVA: 0x001B752B File Offset: 0x001B572B
		public virtual void okx()
		{
			this.targetGameObject = null;
			this.layerName = a.ydp();
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x001B7544 File Offset: 0x001B5744
		public virtual TaskStatus eng()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).layer = LayerMask.NameToLayer(this.layerName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x001B756D File Offset: 0x001B576D
		public virtual void ima()
		{
			this.targetGameObject = null;
			this.layerName = a.ydq();
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x001B7544 File Offset: 0x001B5744
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).layer = LayerMask.NameToLayer(this.layerName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x001B759E File Offset: 0x001B579E
		public virtual void lmn()
		{
			this.targetGameObject = null;
			this.layerName = a.yds();
		}

		// Token: 0x0600430A RID: 17162 RVA: 0x001B75B7 File Offset: 0x001B57B7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.layerName = a.ydr();
		}

		// Token: 0x04001474 RID: 5236
		[Tooltip("The GameObject to set the layer of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001475 RID: 5237
		[Tooltip("The name of the layer to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString layerName = a.ydr();
	}
}
