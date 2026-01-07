using System;
using System.Collections.Generic;
using nadena.dev.ndmf;
using nadena.dev.ndmf.localization;
using UnityEngine;

namespace pm.booth.appwizz.vrlight

{
    public class ErrorMessage : SimpleError
    {
        public ErrorMessage(string titleKey, ErrorSeverity severity)
        {

            TitleKey = titleKey;
            Severity = severity;
            // Use only en-US to bypass NDMF's automatic font loading for CJK, 
            // relying on Unity's default font fallback instead.
            Localizer = new Localizer("en-US", () => new List<(string, Func<string, string>)>
            {
                ("en-US", key => Localization.S(key)),
            });
        }
        public ErrorMessage(string titleKey, string hintKey, ErrorSeverity severity)
        {
            TitleKey = titleKey;
            Severity = severity;
            HintKey = hintKey;
            Localizer = new Localizer("en-US", () => new List<(string, Func<string, string>)>
            {
                ("en-US", key => Localization.S(key)),
            });
        }
        public override Localizer Localizer { get; }
        public override string TitleKey { get; }
        public override ErrorSeverity Severity { get; }
        public override string HintKey { get; }
    }
}