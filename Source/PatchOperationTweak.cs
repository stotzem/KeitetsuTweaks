using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using Verse;

namespace KeitetsuTweaks
{
    /// <summary>
    /// Applies its operations only when a bool setting is on (and, if given, the bool setting
    /// named in <c>requires</c> too). Inside the operations,
    /// <c>{settingName}</c> is replaced with the value of that setting. Runs while the game loads,
    /// after the mod's settings were read, so a changed setting needs a restart.
    /// </summary>
    /// <example>
    /// <code>
    /// &lt;Operation Class="KeitetsuTweaks.PatchOperationTweak"&gt;
    ///     &lt;setting&gt;stackableChunks&lt;/setting&gt;
    ///     &lt;operations&gt;
    ///         &lt;li Class="PatchOperationReplace"&gt; ... {chunkStackLimit} ... &lt;/li&gt;
    ///     &lt;/operations&gt;
    /// &lt;/Operation&gt;
    /// </code>
    /// Operations may carry <c>MayRequire</c>, like in a PatchOperationSequence.
    /// </example>
    public class PatchOperationTweak : PatchOperation
    {
        private static readonly Regex Placeholder = new Regex(@"\{(\w+)\}");

        // Set by the XML loader.
#pragma warning disable CS0649
        private string setting;
        private string requires;
        private XmlContainer operations;
#pragma warning restore CS0649

        protected override bool ApplyWorker(XmlDocument xml)
        {
            KeitetsuTweaksSettings settings = KeitetsuTweaksMod.Settings;
            if (!IsOn(setting) || (requires != null && !IsOn(requires)))
            {
                return true;
            }

            string inner = Placeholder.Replace(operations.node.InnerXml, match =>
                KeitetsuTweaksSettings.Field(match.Groups[1].Value) != null
                    ? settings.Format(match.Groups[1].Value)
                    : match.Value);

            var document = new XmlDocument();
            document.LoadXml($"<li Class=\"PatchOperationSequence\"><operations>{inner}</operations></li>");
            var sequence = DirectXmlToObject.ObjectFromXml<PatchOperation>(document.DocumentElement, false);
            sequence.sourceFile = sourceFile;
            return sequence.Apply(xml);
        }

        private static bool IsOn(string name) =>
            KeitetsuTweaksSettings.Field(name)?.GetValue(KeitetsuTweaksMod.Settings) is true;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            foreach (string name in new[] { setting, requires })
            {
                if (name != null && KeitetsuTweaksSettings.Field(name)?.FieldType != typeof(bool))
                {
                    yield return $"'{name}' is not a bool setting of KeitetsuTweaks";
                }
            }
            if (setting == null)
            {
                yield return "setting missing";
            }
            if (operations?.node == null)
            {
                yield return "operations missing";
            }
        }

        public override string ToString() => $"{base.ToString()}({setting})";
    }
}
