using Microsoft.Data.Sqlite;
using Models;
using Users;
using Views;
using var connection = new SqliteConnection("Data Source=C:\\Users\\linhk\\OneDrive - Nebraska Wesleyan University\\Independent Study Fall 26\\ASP.NET\\my-store-console-app\\MyEStore\\Catalog.db");

//Phase 1: Log In
//Ask user for choice
Console.WriteLine("1. Enter your username and password");
Console.WriteLine("2. Create a new account");

var userActionSelection = new UserActionSelection(connection);
var userChoice = userActionSelection.GetValidUserSelection(["1","2"]);
if (userChoice == "1")
{
    connection.Open();

    //Ask for username and password
    
    var UserLogin = new UserLogin(connection);

    //check if the username and password is valid. Return false if valid. Break out of the loop if false or user decides to create new account
    while (userChoice != "2" & !UserLogin.IsValidAccount()){
        Console.WriteLine("1. Enter your username and password");
        Console.WriteLine("2. Create a new account");
        userChoice = Console.ReadLine();
    }

    connection.Close();
}

if (userChoice == "2")
{
    //Ask for user information
    Console.WriteLine("Username: ");
    string username = Console.ReadLine();
    Console.WriteLine("Password: ");
    string password = Console.ReadLine();
    Console.WriteLine("First Name: ");
    string firstName = Console.ReadLine();
    Console.WriteLine("Last Name: ");
    string lastName = Console.ReadLine();
    Console.WriteLine("Address: ");
    string address = Console.ReadLine();
    Console.WriteLine("Email: ");
    string email = Console.ReadLine();

    connection.Open();

    //check if user make a mistake and have an account already
    var accountCreator = new AccountCreator(connection);
    var checkUsers = new CheckUsers(connection);
    var status = checkUsers.GetUserLogin(username,password);

    var userLogin = new UserLogin(connection);
//return true if they don't have an account, add that account and let use the login.
    if (!status){
        accountCreator.AddAccount(username,password,firstName,lastName,address,email);
        Console.WriteLine("Log in: ");
        userLogin.IsValidAccount();
    } else
    {
        //if they have an account already, let them log in
        Console.WriteLine("Account already exists");
        while (!userLogin.IsValidAccount())
        {
            userLogin.IsValidAccount();
        }
    }
    connection.Close();
}

//Phase 2: Shopping
connection.Open();
var DisplayItem = new DisplayItem(connection);
DisplayItem.Display();
connection.Close();

Console.WriteLine("Select item to add to your cart or press C to check out or Cancel to cancel order");

connection.Open();
//
var validActions = userActionSelection.GetValidActionsForCatalog();
string selectedItemIDStr = userActionSelection.GetValidUserSelection(validActions);

var cart = new Cart();


while (selectedItemIDStr != "C" & selectedItemIDStr != "Cancel")
{   
    int.TryParse(selectedItemIDStr, out int selectedItemID);
    //retrieve item from database based on ID
    using SqliteCommand getItemCmd = new SqliteCommand("Select * from Catalog where ItemID=@selectedItemID",connection);
    getItemCmd.Parameters.AddWithValue("@selectedItemID",selectedItemID);
    using var getItemReader = getItemCmd.ExecuteReader();

    getItemReader.Read();

    //retrieve single cell value and assign to corresponding variable
    int Id = getItemReader.GetInt32(0);
    string name = getItemReader.GetString(1); 
    double unitPrice = getItemReader.GetDouble(4);
    int quantity = 1;
    int categoryID = getItemReader.GetInt32(3); 
    string category = getItemReader.GetString(2);
    int stock = getItemReader.GetInt32(5);

    //check of the item is out of stock
    if (stock <= 0)
    {
        Console.WriteLine("Out of Stock");
    }
    else
    {
        //add to cart
        cart.AddToCart(Id,name,unitPrice,quantity,categoryID,category);
    }

    Console.WriteLine("Select item to add to your cart or press C to check out or Cancel to cancel order");
    selectedItemIDStr = userActionSelection.GetValidUserSelection(validActions);

}

connection.Close();

var displayCart = new DisplayCart(cart);
displayCart.Display();

//Phase 3: Modify cart as needed

if (selectedItemIDStr != "Cancel")
{
    //add one more item
    Console.WriteLine("Do you want to 1.add item's quantity 2.decrease item's quantity 3.Delete item P.Payment option Cancel. Cancel");

    //
    string nextAction = userActionSelection.GetValidUserSelection(["1","2","3","P","Cancel"]);
    string itemAddedStr;

    while (nextAction != "P" & nextAction != "Cancel")
    {
        Console.WriteLine("Select item you want to modify or P for payment or Cancel for cancel");
        var validActionsForCart = userActionSelection.GetValidActionsForCart(cart);
        itemAddedStr = userActionSelection.GetValidUserSelection(validActionsForCart);

        //handle when user no longer want to stick to their initial choice (not equal to payment or cancel)
        if (itemAddedStr == "P")
        {
            Console.WriteLine("Order Placed");
            displayCart.Display();  
            break;
        } else if (itemAddedStr == "Cancel")
        {
            Console.WriteLine("Order Cancelled");
            displayCart.Display();
            break;
        }

        int.TryParse(itemAddedStr,out int itemAdded);
        itemAdded -= 1;
        var itemSelected = cart.GetCartItem(itemAdded);
        if (nextAction == "1")
        {
            cart.IncreaseQuantity(itemSelected.ItemID);
        } else if (nextAction == "2")
        {
            cart.DecreaseQuantity(itemSelected.ItemID);
        }else if (nextAction == "3")
        {
            cart.DeleteFromCart(itemSelected.ItemID);
        }
        displayCart.Display();
        Console.WriteLine("Do you want to 1.add item's quantity 2.decrease item's quantity 3.Delete item P.Payment option Cancel. Cancel");
        nextAction = userActionSelection.GetValidUserSelection(["1","2","3","P","Cancel"]);
    }

    //handle when user choose next action as payment or cancel
    if (nextAction == "P")
    {
        Console.WriteLine("Order Placed");
        displayCart.Display();

        //Phase 4: Complete order: loop through cart and decrease the stock based on the quantity.
        var itemCollection = cart.GetItemCollection();
        connection.Open();
        foreach (CartItem item in itemCollection)
        {
            var itemID = item.ItemID;
            using SqliteCommand decreaseQuantityCmd = new SqliteCommand("Update Catalog Set Stock = Stock -1 where ItemID=@itemID",connection);
            decreaseQuantityCmd.Parameters.AddWithValue("@itemID",itemID);
            decreaseQuantityCmd.ExecuteNonQuery();
        }

    } else if (nextAction == "Cancel")
    {
        Console.WriteLine("Order Cancelled");
        displayCart.Display();
    }
}