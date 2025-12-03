using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCheckoutSystemTEST
{
    public class CatalogueItem
    {
        // declare class properties
        public string itemID;
        public string itemTitle;
        public string itemType;
        public string dailyLateFee;


        // constructor 
        public CatalogueItem(string argItemID, string argItemTitle, string argItemType, string argDailyLateFee)
        {
            itemID = argItemID;
            itemTitle = argItemTitle;
            itemType = argItemType;
            dailyLateFee = argDailyLateFee;
        }

        // make it print all pretty in my list (and work for comma seperated file stuff)
        public override string ToString()
        {
            return $"{itemID},{itemTitle},{itemType},{dailyLateFee}";
        }

    }

}

