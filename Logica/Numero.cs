using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.EventHandlers;

namespace Logica
{
    [TestClass]
    public sealed class Numero
    {
        [TestMethod]
        public static bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }
    }
}
