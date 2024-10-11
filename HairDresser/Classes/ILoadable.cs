using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HairDresser.Classes
{
    public interface ILoadable
    {
        Task LoadRequestedDataAsync();
    }
}
