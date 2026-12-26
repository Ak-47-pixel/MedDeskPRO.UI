using System;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public static class ResponsiveFormScalingExtensions
    {
        public static ResponsiveFormScaler EnableResponsiveScaling(
            this Form form,
            Action<ResponsiveFormScaler> configure = null)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            var scaler = new ResponsiveFormScaler(form);

            if (configure != null)
                configure(scaler);

            scaler.Initialize();
            return scaler;
        }
    }
}