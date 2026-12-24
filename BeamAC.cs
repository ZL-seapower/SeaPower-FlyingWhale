using System;
using AnchorChain;

namespace FlyingWhale.BeamAC
{
    [ACPlugin(PluginGuid, PluginName, PluginVersion)]
    public class BeamPluginAC : IAnchorChainMod
    {
        public const string PluginGuid = "com.flyingwhale.beam.ac";
        public const string PluginName = "Flying Whale Beam";
        public const string PluginVersion = "1.0.6";

        public void TriggerEntryPoint()
        {
            try
            {
                BeamLog.Info("=== Flying Whale Beam AC loaded (v" + PluginVersion + ", Sea Power 0.9.3) ===");
                BeamLog.Info("assembly : " + SafeLocation());
                BeamLog.Info("harmony  : " + typeof(HarmonyLib.Harmony).Assembly.FullName);

                BeamPatch.Install();

                BeamRoot.Ensure();

                BeamLog.Info("=== Flying Whale Beam AC entry done ===");
            }
            catch (Exception e)
            {
                BeamFuse.Fail("BeamPluginAC.TriggerEntryPoint", e);
            }
        }

        private static string SafeLocation()
        {
            try
            {
                string loc = typeof(BeamPluginAC).Assembly.Location;
                return string.IsNullOrEmpty(loc) ? "<empty>" : loc;
            }
            catch (Exception e)
            {
                return "<unavailable: " + e.GetType().Name + ">";
            }
        }
    }
}
