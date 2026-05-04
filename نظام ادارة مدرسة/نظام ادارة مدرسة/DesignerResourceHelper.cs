using System.ComponentModel;
using System.Drawing;
using System.Resources;

namespace نظام_ادارة_مدرسة
{
    internal static class DesignerResourceHelper
    {
        internal static Image? GetImage(ComponentResourceManager resources, string key)
        {
            try
            {
                return resources.GetObject(key) as Image;
            }
            catch (MissingManifestResourceException)
            {
                return null;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}