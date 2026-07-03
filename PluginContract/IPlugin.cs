using System;
using System.Windows.Forms;

namespace PluginContract
{
    public interface IPlugin
    {
        string Name { get; }
        string Version { get; }
        string Author { get; }
        void Execute(Form hostForm);
    }
}