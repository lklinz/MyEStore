using Microsoft.Data.Sqlite;
using Models;
using Users;
using Views;
using var connection = new SqliteConnection("Data Source=C:\\Users\\linhk\\OneDrive - Nebraska Wesleyan University\\Independent Study Fall 26\\ASP.NET\\my-store-console-app\\MyEStore\\Catalog.db");

//Phase 1: Log In
//Ask user for choice

//Ask for username and password
var userLogIn = new UserLogin();
var dataAdapter = new MyDataAdapter(connection);
var userActionSelection = new UserActionSelection();
var displayCart = new DisplayCart();

string username = "";
string password = "";  
string userChoice = "";
while (userChoice!="Cancel")
{
    //Ask user for choice
    Console.WriteLine("1. Enter your username and password");
    Console.WriteLine("2. Create a new account");
    Console.WriteLine("Cancel. Cancel");

    userChoice = userActionSelection.GetValidUserSelection(["1","2","Cancel"]);
    if (userChoice == "1")
    {
        //check if the username and password is valid. Return false if valid. Break out of the loop if false or user decides to create new account
        (username,password) = userLogIn.GetUserLoginInfo();
        if (userLogIn.IsValidAccount(username, password, dataAdapter))
        {
            break;
        }
        else
        {
            Console.WriteLine("Invalid Account. Please try again");
        }
    }

    else if (userChoice == "2")
    {
        //Ask for user information
        Console.WriteLine("Username: ");
        username = Console.ReadLine();
        Console.WriteLine("Password: ");
        password = Console.ReadLine();
        Console.WriteLine("First Name: ");
        string firstName = Console.ReadLine();
        Console.WriteLine("Last Name: ");
        string lastName = Console.ReadLine();
        Console.WriteLine("Address: ");
        string address = Console.ReadLine();
        Console.WriteLine("Email: ");
        string email = Console.ReadLine();


        //check if user make a mistake and have an account already
        var checkUsers = new CheckUsers();
        var status = checkUsers.GetLoginStatus(username,password,dataAdapter);

    //return true if they don't have an account, add that account and let use the login.
        if (!status){
            dataAdapter.AddAccount(username,password,firstName,lastName,address,email);
            Console.WriteLine("Account Successfully Created");
        } else
        {
            //if they have an account already, let them log in
            Console.WriteLine("Account Already Exists");
        }
    }
}

var cart = new Cart();

//find if the username already has an existing shopping cart
//existing cart is a list of cart item
var existingShoppingCart = dataAdapter.GetShoppingCart(username);

//update the cart if found existing shopping cart for the current user
if (existingShoppingCart != null)
{
   foreach (CartItem item in existingShoppingCart)
    {
        cart.AddToCart(item._itemID,item._itemName,item._unitPrice,item._quantity,item._categoryName);
    }
}
displayCart.Display(cart);
//Phase 2: Shopping
var DisplayItem = new DisplayItem();

//display catalog for choosing
DisplayItem.Display(dataAdapter);

Console.WriteLine("Select item to add to your cart or press C to check out or Cancel to cancel order");

//create a list of valid acton
var validActions = userActionSelection.GetValidActionsForCatalog(dataAdapter);
string selectedItemIDStr = userActionSelection.GetValidUserSelection(validActions);


while (selectedItemIDStr != "C" & selectedItemIDStr != "Cancel")
{   
    int.TryParse(selectedItemIDStr, out int selectedItemID);
    //retrieve item from database based on ID
    
    var (Id,name,unitPrice,quantity,categoryName,stock) = dataAdapter.getCatalog(selectedItemID);

    //check of the item is out of stock
    if (stock <= 0)
    {
        Console.WriteLine("Out of Stock");
    }
    else
    {
        //add to cart
        dataAdapter.AddItemToShoppingCart(username,Id,cart);
        cart.AddToCart(Id,name,unitPrice,quantity,categoryName);
    }
    //display new cart
    displayCart.Display(cart);

    Console.WriteLine("Select item to add to your cart or press C to check out or Cancel to cancel order");
    selectedItemIDStr = userActionSelection.GetValidUserSelection(validActions);

}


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
            displayCart.Display(cart);  
            break;
        } else if (itemAddedStr == "Cancel")
        {
            Console.WriteLine("Order Cancelled");
            displayCart.Display(cart);
            break;
        }

        //modify the cart as needed
        //TO-DO: call the data adapter witht the corresponding method
        int.TryParse(itemAddedStr,out int itemAdded);
        itemAdded -= 1;
        var itemSelected = cart.GetCartItem(itemAdded);
        if (nextAction == "1")
        {
            dataAdapter.IncreaseQuantityInShoppingCart(username,itemSelected._itemID);
            cart.IncreaseQuantity(itemSelected._itemID);
        } else if (nextAction == "2")
        {
            dataAdapter.DecreaseQuantityInShoppingCart(username,itemSelected._itemID);
            cart.DecreaseQuantity(itemSelected._itemID);
        }else if (nextAction == "3")
        {
            dataAdapter.RemoveItemFromShoppingCart(username,itemSelected._itemID);
            cart.DeleteFromCart(itemSelected._itemID);
        }
        //display after each change made
        displayCart.Display(cart);


        Console.WriteLine("Do you want to 1.add item's quantity 2.decrease item's quantity 3.Delete item P.Payment option Cancel. Cancel");
        nextAction = userActionSelection.GetValidUserSelection(["1","2","3","P","Cancel"]);
    }

    //after the while loop: handle when user choose next action as payment or cancel
    if (nextAction == "P")
    {
        Console.WriteLine("Order Placed");
        displayCart.Display(cart);

        //Phase 4: Complete order: loop through cart and decrease the stock based on the quantity.
        var itemCollection = cart.GetItemCollection();
        connection.Open();
        foreach (CartItem item in itemCollection)
        {
            var itemID = item._itemID;
            dataAdapter.SaveCatalog(itemID,item._quantity);
        }

        //clear the user shopping cart
        dataAdapter.ClearShoppingCart(username);

    } else if (nextAction == "Cancel") //do nothing if the user select to cancel the order
    {
        Console.WriteLine("Order Cancelled");
        displayCart.Display(cart);
    }
}