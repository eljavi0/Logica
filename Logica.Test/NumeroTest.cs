using Microsoft.VisualStudio.TestTools.UnitTesting;
using Logica;

namespace Logica.Test
{
    [TestClass]
    public sealed class NumeroTest
    {
        [TestMethod]
        public void EsPar_ConNumero2_DebeRetornarTrue()
        {
            bool resultado = Numero.EsPar(2);
            Assert.IsTrue(resultado);
        }
    }
}
