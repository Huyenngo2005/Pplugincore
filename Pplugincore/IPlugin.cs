using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pplugincore
{
    public interface IPlugin// Giao diện cho các plugin
    {
        string Name { get; }// Tên plugin
        string Description { get; } // Mô tả plugin
        void Execute();// Thực thi plugin
    }
}
