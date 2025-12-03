using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace LibraryCheckoutSystemTEST
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // store some default items in the catalogue
            using (StreamWriter writer = new StreamWriter("catalogue.txt", append: true))
            {
                writer.WriteLine("100,Galaxy Quest,DVD,0.99");
                writer.WriteLine("101,Disney's Hercules,DVD,0.99");
                writer.WriteLine("102,Alien,DVD,0.99");
                writer.WriteLine("103,Night Watch,Book,0.55");
                writer.WriteLine("104,Monstrous Regiment,Book,0.55");
            }


            // assign placeholder values to exitChoice and menuChoice variables
            string exitChoice = "im looping weeeeeeeeeeee";
            int menuChoice = 18;

            //create while loop for menu
            while (exitChoice.ToUpper()  != "Y")
            {

                //clear screen
                Console.Clear();

                // tell user what's up
                Console.WriteLine("Welcome to the Library Checkout System!");
                

                // DISPLAY MENU OPTIONS
                Console.WriteLine();
                Console.WriteLine("1. Add item to catalogue.");
                Console.WriteLine("2. View items in catalogue.");
                Console.WriteLine("3. Check out item.");
                Console.WriteLine("4. Return item.");
                Console.WriteLine("5. View checkout reciept.");
                Console.WriteLine("6. Complete checkout.");
                Console.WriteLine("7. Load checked out items.");
                Console.WriteLine("8. Exit.");
                Console.WriteLine();

                // prompt user to select option
                try
                {
                    Console.WriteLine("Select an option.");
                    menuChoice = Convert.ToInt32(Console.ReadLine());
                }
                // prevent other data type input
                catch (System.FormatException)
                {
                    Console.WriteLine("Invalid data type. Please select a valid option from the menu.");
                }

                Console.Clear();




                // MENU CHOICE DECISION STRUCTURE

                // exit loop
                if (menuChoice == 8)
                {
                    //confirm decision to exit program
                    Console.WriteLine("Are you sure you want to exit? Y/N");

                    //end loop condition
                    exitChoice = Console.ReadLine();
                }
                // load reciept choice
                else if (menuChoice == 7)
                {
                    LoadReciept();
                    Console.ReadLine();
                }
                //save reciept choice
                else if (menuChoice == 6)
                {
                    SaveReceipt();
                    Console.ReadLine();
                }
                // view reciept choice
                else if (menuChoice == 5)
                {
                    ViewReciept();
                    Console.ReadLine();
                }
                // return item choice
                else if (menuChoice == 4)
                {
                    returnItem();
                }
                //checkout item choice
                else if (menuChoice == 3)
                {
                    //call checkout item function
                    checkout();
                   
                }
                //view item choice
                else if (menuChoice == 2)
                {
                    //call viewCatalogue function
                    viewCatalogue();
                    Console.ReadLine();
                }
                //add item choice
                else if (menuChoice == 1)
                {
                    //call add item function
                    AddCatalogueItem();
                }

                //catch other invalid input
                else
                {
                    Console.Clear();
                    Console.WriteLine("Please select a valid option from the menu.");
                    Console.ReadLine();
                }

            }

            Console.Clear();

            // confirm the loop has been exited
            Console.WriteLine("Goodbye!");
        }







        // <<<<<<<<<<<<< FUNCTIONS DOWN HERE >>>>>>>>>>>>>>>>>>>>>

        // store pending checkouts temporarily
        static List<CheckoutItem> tempCheckoutList = new List<CheckoutItem>();

        // ADD ITEM
        static void AddCatalogueItem()
        {
            //tell the user what's happening
            Console.WriteLine("Add an item to the library catalogue.");
            Console.WriteLine();

            //create loop-breaking variable and assign placeholder value
            string addAnotherItem = "HAHAHHA ADDING SO MANY ITEMS";


           

            // create loop so multiple items can be added in one go
            while (addAnotherItem.ToUpper() != "N")
            {
                // create catalogue item list
                List<CatalogueItem> newItems = new List<CatalogueItem>();


                // get properties of new item from user
                Console.WriteLine("What is the catalogue number?");
                string addNum = Console.ReadLine();

                Console.Clear();
                Console.WriteLine("What is the title?");
                string addTitle = Console.ReadLine();

                Console.Clear();
                Console.WriteLine("What is the media format?");
                string addType = Console.ReadLine();

                Console.Clear();
                Console.WriteLine("What is the daily late fee?");
                string addFee = Console.ReadLine();
                Console.Clear();


                //create catalogueItem object for new list item
                CatalogueItem additionalItem = new CatalogueItem(addNum, addTitle, addType, addFee);

                //add new item to catalogue list
                newItems.Add(additionalItem);

                //print to check list
                foreach (var addedItem in newItems)
                {
                    Console.WriteLine("You have added " + additionalItem);
                }

                // append list items to catalogue.txt
                using (StreamWriter writer = new StreamWriter("catalogue.txt", append: true))
                {
                    foreach (var item in newItems)
                    {
                        writer.WriteLine(item);
                    }
                }

                // break loop
                Console.WriteLine("Would you like to add another item? Y/N");
                addAnotherItem = Console.ReadLine();
            }
        }




        // SAVE RECIEPT
        static void SaveReceipt()
        {
            //let user know if they call this function without having added anything to the checkout list
            if (tempCheckoutList.Count == 0)
            {
                Console.WriteLine("There aren't any items in your checkout list! Go add some and come back.");
                return;
            }

            // establish file pathes
            string cataloguePath = "catalogue.txt";
            string checkedOutPath = "checkedOut.txt";

            // load catalogue items line by line and convert back into list data
            var allItems = File.ReadAllLines(cataloguePath).ToList();
            var updatedCatalogue = new List<string>(allItems);

            // remove items from catalogue usings StartsWith
            foreach (var checkoutItem in tempCheckoutList)
            {
                // remove from catalogue.txt
                string lineToRemove = allItems.FirstOrDefault(line => line.StartsWith(checkoutItem.itemID + ","));
                if (lineToRemove != null)
                    updatedCatalogue.Remove(lineToRemove);

                // add to checkedOut.txt
                File.AppendAllText(checkedOutPath, checkoutItem.ToString() + Environment.NewLine);
            }

            // save updated catalogue.txt
            File.WriteAllLines(cataloguePath, updatedCatalogue);

            Console.WriteLine("Done! All items saved to receipt.");

            // clear temporary list for next time
            tempCheckoutList.Clear();
        }




        // LOAD RECIEPT
        static void LoadReciept()
            {

            //assign file path
            string filePath = @"checkedOut.txt";

            //open file
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    //give file path
                    FileName = filePath,
                    //open with default program
                    UseShellExecute = true
                });

                Console.WriteLine("Press any key to return to the menu.");
            }
            //catch filepath errors
            catch (Exception ex)
            {
                Console.WriteLine("Someone screwed up: " + ex.Message);
            }
        }




        // VIEW RECIEPT
        static void ViewReciept()
        {

            // catch empty checkout list
            if (tempCheckoutList.Count == 0)
            {
                Console.WriteLine("You didn't check anything out. Do you hate reading?");
                return;
            }

            //reciept formatting
            Console.WriteLine("Pending Checkout Items:");
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");

            // loop through and format list items
            foreach (var item in tempCheckoutList)
            {
                // make pretty
                Console.WriteLine($"{item.itemID} | {item.itemTitle} | {item.itemType} | Due: {item.DueDate:yyyy-MM-dd} | Estimated Late Fee: {item.dailyLateFee} | Total Late Fee: {item.CalculateLateFee()}");
            }

            //more reciept formatting
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("Press any key to return to the menu. Except for shift.");
            Console.ReadKey();
        }


        // VIEW CATALOGUE
        static void viewCatalogue()
        {

            //assign file path
            string filePath = @"catalogue.txt"; 

            // open catalogue
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    //give file path
                    FileName = filePath,
                    //open with default program
                    UseShellExecute = true 
                });

                Console.WriteLine("Press any key to return to the menu.");
            }
            // catch filepath errors
            catch (Exception ex)
            {
                Console.WriteLine("An error occured: " + ex.Message);
            }
        }


     

        //CHECKOUT 
        static void checkout()
        {
            string cataloguePath = "catalogue.txt";

            // make sure catalogue is real
            if (!File.Exists(cataloguePath))
            {
                Console.WriteLine("Catalogue does not exist. This is the matrix. Humans are a cancer, etc.");
                return;
            }

            // convert to list so we can use yummy yummy list methods
            var allItems = File.ReadAllLines(cataloguePath).ToList();

            // loop control
            string continueCheckout = "i'm gonna check out so much stuff im gonna read so much and be so smart";

            // while loop for doing multiple items at a time
            while (continueCheckout.ToUpper() != "N")
            {
                Console.WriteLine("Enter the catalogue number of the item you wish to check out: ");
                string catNum = Console.ReadLine();

                //search and DO NOT destroy
                string foundLine = allItems.FirstOrDefault(line => line.StartsWith(catNum + ","));

                //catch incorrect/missing cat numbers
                if (foundLine == null)
                {
                    Console.WriteLine("Item not found in catalogue. It does not exist or is currently checked out.");
                }
                else
                {
                    // check out this nifty date thing I found
                    // calculates the due date by adding two weeks to the checkout date
                    DateTime dueDate = DateTime.Today.AddDays(14);
                    int daysLate = 0;

                    // make the new item with all the nice little properties in a lovely comma seperated format
                    var parts = foundLine.Split(',');
                    var checkoutItem = new CheckoutItem(parts[0], parts[1], parts[2], parts[3], daysLate, dueDate);

                    // add to temporary list
                    tempCheckoutList.Add(checkoutItem);

                    // confirm item has been added
                    Console.WriteLine($"{checkoutItem.itemTitle} added to your checkout list.");
                }

                // escape the infinite horrors
                Console.WriteLine("Add another item? Do it. Reading is good for you. (Y/N)");
                continueCheckout = Console.ReadLine();
            }

            // micromanage the user's decisions 
            Console.WriteLine("All items added to the checkout list! Select 'Save Reciept' from the menu to complete your transaction.");
        }


        static void returnItem()
        {

            // declare file pathes (paths?)
            string cataloguePath = "catalogue.txt";
            string checkedOutPath = "checkedOut.txt";

            // make sure file existis (it is past my bed time and I can't spell anymore i genuinely can't fix this one)
            // omg im dumb i literally wrote 'exists' right underneath
            //im leaving this here to prevent any future displays of hubris
            if (!File.Exists(checkedOutPath))
            {
                Console.WriteLine("No items are currently checked out.");
                return;
            }

            // get return cat num from user
            Console.WriteLine("Enter the catalogue number of the item you want to return:");
            string catNum = Console.ReadLine();

            // put it in the list
            var checkedOutItems = File.ReadAllLines(checkedOutPath).ToList();
            string foundLine = checkedOutItems.FirstOrDefault(line => line.StartsWith(catNum + ","));

            //catch incorrect cat numbers
            if (foundLine == null)
            {
                Console.WriteLine("Item does not seem to exist. Perhaps you are hallucinating.");
                return;
            }

            // convert back to CatalogueItem (remove checkout properties)
            var parts = foundLine.Split(',');
            var returnedItem = new CatalogueItem(parts[0], parts[1], parts[2], parts[3]);

            // put everything safely back in catalogue.txt where it belongs
            File.AppendAllText(cataloguePath, returnedItem.ToString() + Environment.NewLine);

            // search and destroy
            checkedOutItems.Remove(foundLine);
            File.WriteAllLines(checkedOutPath, checkedOutItems);

            // confirm return
            Console.WriteLine($"{returnedItem.itemTitle} returned successfully.");
        }


    }

    //every time i blink i see "error: expected '}'" flash before my eyes
}