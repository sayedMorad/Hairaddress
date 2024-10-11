using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HairDresser.Interfaces
{
    public interface IFormHandler
    {
        List<string> RequiredColumns { get; } // الأعمدة المطلوبة لكل شاشة
        void HandleRowDoubleClick(DataGridViewRow row); // منطق التعامل مع الصف
    }
}
