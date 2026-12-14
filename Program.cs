using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Transactions;
using System.Xml.Linq;

namespace BankAccountSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankSystem Account = new BankSystem("QNB", "Benha Branch,", "El-Velal", "EGP");
            while (true)
            {
                Account.StartApp();
                Account.EndApp();
            }
        }
    }
}