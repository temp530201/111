using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000294 RID: 660
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedTransformList : SharedVariable<List<Transform>>
	{
		// Token: 0x060035AC RID: 13740 RVA: 0x00197CC7 File Offset: 0x00195EC7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedTransformList(List<Transform> value)
		{
			return new SharedTransformList
			{
				mValue = value
			};
		}

		// Token: 0x060035AD RID: 13741 RVA: 0x00197CC7 File Offset: 0x00195EC7
		public static SharedTransformList fjy(List<Transform> value)
		{
			return new SharedTransformList
			{
				mValue = value
			};
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x00197CC7 File Offset: 0x00195EC7
		public static SharedTransformList jwn(List<Transform> value)
		{
			return new SharedTransformList
			{
				mValue = value
			};
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x00197CD5 File Offset: 0x00195ED5
		public SharedTransformList()
		{
			this.mValue = new List<Transform>();
		}

		// Token: 0x060035B0 RID: 13744 RVA: 0x00197CC7 File Offset: 0x00195EC7
		public static SharedTransformList iok(List<Transform> value)
		{
			return new SharedTransformList
			{
				mValue = value
			};
		}

		// Token: 0x060035B1 RID: 13745 RVA: 0x00197CC7 File Offset: 0x00195EC7
		public static SharedTransformList kzj(List<Transform> value)
		{
			return new SharedTransformList
			{
				mValue = value
			};
		}
	}
}
