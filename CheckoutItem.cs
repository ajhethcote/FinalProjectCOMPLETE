using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCheckoutSystemTEST
{
    public class CheckoutItem : CatalogueItem

    {
        //	CheckoutItem(or similar)
        //	Contains a reference to a LibraryItem(composition)
        //	Additional fields/properties such as:
        //	DueDate(can be a string like "2025-12-01" if date types are hard, or simply an integer representing days allowed)
        //	DaysLate or ReturnDate for calculating late fees
        //	A method that:
        //	Calculates the estimated late fee given a certain number of late days.
        //	Returns a formatted line for the receipt.

        // new properties for checked-out items
        public int DaysLate { get; set; }
        public DateTime DueDate { get; set; }

        // Constructor
        public CheckoutItem(string number, string title, string type, string fee, int daysLate, DateTime dueDate)
            : base(number, title, type, fee)
        {
            DaysLate = daysLate;
            DueDate = dueDate;
        }

        // make comma seperated to make all the file stuff easier
        public override string ToString()
        {
            return $"{itemID},{itemTitle},{itemType},{dailyLateFee},{DaysLate},{DueDate:yyyy-MM-dd}";
        }

        // make pretty for receipts
        public string ToDisplayString()
        {
            return $"ID: {itemID} | Title: {itemTitle} | Format: {itemType} | Fee: ${dailyLateFee} | Due: {DueDate:yyyy-MM-dd} | Days Late: {DaysLate} | {CalculateLateFee()}";
        }

        // figure out late fee
        public decimal CalculateLateFee()
        {
            if (!decimal.TryParse(dailyLateFee, out decimal fee))
                fee = 0;
            return fee * DaysLate;
        }

        // load from comma seperated line
        public static CheckoutItem FromCSV(string line)
        {
            // seperate with commas
            var parts = line.Split(',');
            return new CheckoutItem(
                parts[0],
                parts[1],
                parts[2],
                parts[3],
                //convert to integer
                int.Parse(parts[4]),
                DateTime.Parse(parts[5])
            );
        }

    }
}

