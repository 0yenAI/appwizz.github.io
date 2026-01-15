using nadena.dev.ndmf;
using UnityEngine;
using System;

namespace pm.booth.appwizz.vrlight
{
    internal static partial class Passes
    {
        internal sealed class CheckConflictPass : Pass<CheckConflictPass>
        {
            public override string DisplayName => "Check Conflict";

            protected override void Execute(BuildContext context)
            {
                var avatarRoot = context.AvatarRootObject;
                var components = avatarRoot.GetComponentsInChildren<MonoBehaviour>(true);

                foreach (var component in components)
                {
                    if (component == null) continue;

                    var type = component.GetType();
                    var fullName = type.FullName ?? "";
                    var name = type.Name;

                    // Light Limit Changer (V1/V2) detection
                    if (fullName.IndexOf("lightlimitchanger", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.Equals("LightLimitChangerSettings") ||
                        name.Equals("LightLimitChanger"))
                    {
                        // Check to ensure we aren't detecting ourselves, though namespaces differ.
                         if (fullName.StartsWith("pm.booth.appwizz.vrlight")) continue;

                        ErrorReport.ReportError(
                            new ErrorMessage("error.conflict.llc_detected", ErrorSeverity.Error)
                        );
                        break;
                    }
                }
            }
        }
    }
}
