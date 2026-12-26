using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public sealed class FormFactory : IFormFactory
    {
        private readonly IServiceProvider serviceProvider;

        public FormFactory(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public TForm Create<TForm>() where TForm : Form
        {
            return serviceProvider.GetRequiredService<TForm>();
        }
    }
}
