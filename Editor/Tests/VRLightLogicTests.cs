using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using io.github.azukimochi;

namespace io.github.azukimochi.Tests
{
    public class VRLightLogicTests
    {
        [Test]
        public void Localization_ReturnsCorrectProjectName()
        {
            // Verify that the project name "VR-Light" is correctly localized
            string title = Localization.S("outdated.title", 0); // English
            Assert.IsTrue(title.Contains("VR-Light"), $"English title should contain 'VR-Light'. Actual: {title}");

            string titleJP = Localization.S("outdated.title", 1); // Japanese
            Assert.IsTrue(titleJP.Contains("VR-Light"), $"Japanese title should contain 'VR-Light'. Actual: {titleJP}");
        }

        [Test]
        public void Localization_VerifyNewKeysExist()
        {
            // Verify new keys for advanced controls exist
            string[] keys = new[]
            {
                "label.hue",
                "label.value",
                "label.gamma",
                "label.shadow_env",
                "label.vertex_light",
                "label.distance_fade",
                "label.light_direction"
            };

            foreach (var key in keys)
            {
                string text = Localization.S(key);
                Assert.IsNotNull(text, $"Localization key '{key}' should not return null");
                Assert.AreNotEqual(key, text, $"Localization key '{key}' should return a translated string, not the key itself");
            }
        }

        [Test]
        public void Parameters_Defaults_GroupingEnabled()
        {
            // Verify that grouping is enabled by default as per CTO decision
            var paramsObj = new LightLimitChangerParameters();
            Assert.IsTrue(paramsObj.IsGroupingAdditionalControls, "IsGroupingAdditionalControls should be true by default to prevent menu overflow");
        }

        [Test]
        public void Parameters_NewControls_Defaults()
        {
            var p = new LightLimitChangerParameters();
            
            // Verify new controls are disabled by default
            Assert.IsFalse(p.AllowHueControl);
            Assert.IsFalse(p.AllowValueControl);
            Assert.IsFalse(p.AllowGammaControl);
            Assert.IsFalse(p.AllowShadowEnvControl);
            Assert.IsFalse(p.AllowVertexLightControl);
            Assert.IsFalse(p.AllowDistanceFadeControl);
            Assert.IsFalse(p.AllowLightDirectionControl);

            // Verify initial values
            Assert.AreEqual(0.5f, p.InitialHueControlValue);
            Assert.AreEqual(0.5f, p.InitialValueControlValue);
            Assert.AreEqual(0.5f, p.InitialGammaControlValue);
            Assert.AreEqual(0.5f, p.InitialShadowEnvControlValue);
            Assert.AreEqual(0.5f, p.InitialVertexLightControlValue);
            Assert.AreEqual(0.0f, p.InitialDistanceFadeControlValue);
            Assert.AreEqual(0.5f, p.InitialLightDirectionControlValue);
        }

        [Test]
        public void ControlType_Flags_AreUnique()
        {
            // Verify that all flags in LightLimitControlType are unique powers of two
            var values = System.Enum.GetValues(typeof(LightLimitControlType));
            var intValues = new HashSet<int>();

            foreach (LightLimitControlType val in values)
            {
                // Skip combined flags
                if (val == LightLimitControlType.Light || val == LightLimitControlType.AdditionalControls)
                    continue;

                int iVal = (int)val;
                Assert.IsFalse(intValues.Contains(iVal), $"Duplicate flag value found: {val} ({iVal})");
                intValues.Add(iVal);

                // Verify power of 2
                bool isPowerOfTwo = (iVal != 0) && ((iVal & (iVal - 1)) == 0);
                Assert.IsTrue(isPowerOfTwo, $"Flag {val} ({iVal}) is not a power of 2");
            }
        }

        [Test]
        public void ShaderInfo_LilToon_PropertyNames()
        {
            // Verify property name constants
            Assert.AreEqual("_MainTexHSVG", ShaderInfo.LilToon._MainTexHSVG);
            Assert.AreEqual("_ShadowEnvStrength", ShaderInfo.LilToon._ShadowEnvStrength);
            Assert.AreEqual("_VertexLightStrength", ShaderInfo.LilToon._VertexLightStrength);
            Assert.AreEqual("_DistanceFade", ShaderInfo.LilToon._DistanceFade);
            Assert.AreEqual("_LightDirectionOverride", ShaderInfo.LilToon._LightDirectionOverride);
        }
    }
}
