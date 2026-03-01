using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002CF RID: 719
	[TaskIcon("{SkinColor}EntryIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class EntryTask : ParentTask
	{
		// Token: 0x060038D9 RID: 14553 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int MaxChildren()
		{
			return 1;
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual int nqo()
		{
			return 1;
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual int glq()
		{
			return 1;
		}
	}
}
