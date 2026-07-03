using System.Windows.Forms;

namespace FlightPluginInterfaces
{
    public interface IFlightPlugin
    {
        string Name { get; }
        string Version { get; }
        string Author { get; }
        void Execute(Form hostForm);
    }
}