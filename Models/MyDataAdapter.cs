using Microsoft.Data.Sqlite;
using Views;
using System.Collections;
namespace Models
{
    public class MyDataAdapter
    {
        private SqliteConnection _connection;
        public MyDataAdapter (SqliteConnection connection)
        {
            _connection = connection;
        }

        public List<Product> Display()
        {
            
            _connection.Open();
            using SqliteCommand command = new SqliteCommand(@"SELECT ItemID,ItemName, c.CategoryName, UnitPrice From Products
            inner join Category as c using(CategoryID)",_connection);

            //retrieve data from teh command
            using var reader = command.ExecuteReader();

            List<Product> productList  = new List<Product>();

            while (reader.Read())
            {
                int _itemID = reader.GetInt32(0);
                string _itemName = reader.GetString(1);
                string _categoryName = reader.GetString(2);
                double _unitPrice = reader.GetDouble(3);
                var product =  new Product(_itemID,_itemName,_categoryName,_unitPrice);
                productList.Add(product);
            }

            return productList;
        }

        public (int,string,double,int,string,int) getCatalog(int selectedItemID)
        {
            //retrieve item from database based on ID
            _connection.Open();
            using SqliteCommand getItemCmd = new SqliteCommand(
                @"Select p.ItemId,p.ItemName,p.UnitPrice,c.CategoryName,w.Stock from Products as p 
                join Category as c using(CategoryID)
                join Warehouse as w using(ItemID)
                where p.ItemID=@selectedItemID",_connection);
            getItemCmd.Parameters.AddWithValue("@selectedItemID",selectedItemID);
            using var getItemReader = getItemCmd.ExecuteReader();

            getItemReader.Read();

            //retrieve single cell value and assign to corresponding variable
            int Id = getItemReader.GetInt32(0);
            string name = getItemReader.GetString(1); 
            double unitPrice = getItemReader.GetDouble(2);
            int quantity = 1; 
            string categoryName = getItemReader.GetString(3);
            int stock = getItemReader.GetInt32(4);

            _connection.Close();

            return (Id,name,unitPrice,quantity,categoryName,stock);

        }

        public void SaveCatalog(int itemID, int quantity)
        {
            _connection.Open();
            using SqliteCommand decreaseQuantityCmd = new SqliteCommand("Update Warehouse Set Stock = Stock - @quantity where ItemID=@itemID",_connection);
            decreaseQuantityCmd.Parameters.AddWithValue("@itemID",itemID);
            decreaseQuantityCmd.Parameters.AddWithValue("@quantity",quantity);
            decreaseQuantityCmd.ExecuteNonQuery();
            _connection.Close();
        }

        private int GetUserID(string currentUsername)
        {
            _connection.Open();
            using SqliteCommand getUserIDCmd= new SqliteCommand("Select UserID from Users where Username = @currentUsername",_connection);
            getUserIDCmd.Parameters.AddWithValue("@currentUsername",currentUsername);
            var getUserIDReader = getUserIDCmd.ExecuteReader();
            getUserIDReader.Read();
            var userID = getUserIDReader.GetInt32(0);
            _connection.Close();
            return userID;
        }

        public List<CartItem> GetShoppingCart(string currentUsername)
        {
            int userID = GetUserID(currentUsername);
            _connection.Open();
            using SqliteCommand getShoppingCartCmd = new SqliteCommand(
            @"
            Select ItemID, p.ItemName,p.UnitPrice,c.CategoryName,Quantity, w.Stock 
            from ShoppingCart as sc
            join Products as p using(ItemID)
            join Category as c on p.CategoryID = c.CategoryID
            join Warehouse as w using(ItemID)
            where UserID = @userID"
            ,_connection);
            getShoppingCartCmd.Parameters.AddWithValue("@userID",userID);
            using var getShoppingCartReader = getShoppingCartCmd.ExecuteReader();

            List<CartItem> existingShoppingCart = new List<CartItem>();
            
            while (getShoppingCartReader.Read())
            {
                //retrieve information about the item
                int selectedItemID = getShoppingCartReader.GetInt32(0);
                string itemName = getShoppingCartReader.GetString(1);
                double unitPrice = getShoppingCartReader.GetDouble(2);
                string categoryName = getShoppingCartReader.GetString(3);
                int existingQuantity = getShoppingCartReader.GetInt32(4);
                int stock = getShoppingCartReader.GetInt32(5);

                //add to cart
                CartItem item = new CartItem(selectedItemID,itemName,categoryName,unitPrice,existingQuantity);
                existingShoppingCart.Add(item);
            }

            //display cart
            return existingShoppingCart;
        }
        //remove all items for user
        public void ClearShoppingCart(string currentUsername)
        {
            var userId = GetUserID(currentUsername);
            _connection.Open();
            using SqliteCommand clearCartCmd = new SqliteCommand("Delete from ShoppingCart where UserID = @UserID",_connection);
            clearCartCmd.Parameters.AddWithValue("@UserID",userId);
            clearCartCmd.ExecuteNonQuery();
            _connection.Close();
        }
        //remove individual item from shopping cart
        public void RemoveItemFromShoppingCart(string currentUsername,int itemID)
        {
            var userId = GetUserID(currentUsername);
            _connection.Open();
            using SqliteCommand removeItemFromCartCmd = new SqliteCommand("Delete from ShoppingCart where UserID = @UserID and ItemID = @ItemID",_connection);
            removeItemFromCartCmd.Parameters.AddWithValue("@UserID",userId);
            removeItemFromCartCmd.Parameters.AddWithValue("@ItemID",itemID);
            removeItemFromCartCmd.ExecuteNonQuery();
            _connection.Close();
        }
        public void DecreaseQuantityInShoppingCart(string currentUsername,int itemID)
        {
            var userId = GetUserID(currentUsername);
            _connection.Open();
            using SqliteCommand decreaseQuantityInCartCmd = new SqliteCommand("Update ShoppingCart Set Quantity = Quantity - 1 where UserID = @UserID and ItemID = @ItemID",_connection);
            decreaseQuantityInCartCmd.Parameters.AddWithValue("@UserID",userId);
            decreaseQuantityInCartCmd.Parameters.AddWithValue("@ItemID",itemID);
            decreaseQuantityInCartCmd.ExecuteNonQuery();
            _connection.Close();
        }
        //add quantity to an exisitng item
        public void IncreaseQuantityInShoppingCart(string currentUsername,int itemID)
        {
            var userId = GetUserID(currentUsername);
            _connection.Open();
            using SqliteCommand decreaseQuantityInCartCmd = new SqliteCommand("Update ShoppingCart Set Quantity = Quantity + 1 where UserID = @UserID and ItemID = @ItemID",_connection);
            decreaseQuantityInCartCmd.Parameters.AddWithValue("@UserID",userId);
            decreaseQuantityInCartCmd.Parameters.AddWithValue("@ItemID",itemID);
            decreaseQuantityInCartCmd.ExecuteNonQuery();
            _connection.Close();
        }

        //insert a new in the shopping cart
        public void AddItemToShoppingCart(string currentUsername, int itemID, Cart cart)
        {
            var userId = GetUserID(currentUsername);
            var itemCollection = cart.GetItemCollection();
            _connection.Open();

            bool existedItem = false;
            foreach (CartItem item in itemCollection)
            {
                if (itemID == item._itemID)
                {
                    this.IncreaseQuantityInShoppingCart(currentUsername,itemID);
                    existedItem = true;
                }
            }
            if (!existedItem)
            {
                using SqliteCommand insertShoppingCartCmd = new SqliteCommand("Insert into ShoppingCart values (@userID,@itemID,@Quantity)",_connection);
                insertShoppingCartCmd.Parameters.AddWithValue("@userID",userId);
                insertShoppingCartCmd.Parameters.AddWithValue("@itemID",itemID);
                insertShoppingCartCmd.Parameters.AddWithValue("@Quantity",1);
                insertShoppingCartCmd.ExecuteNonQuery();
            }
            _connection.Close();
        }

        public List<User> GetUserLogin()
        {
            _connection.Open();
            using SqliteCommand userCommand = new SqliteCommand("Select Username, Password, FirstName, LastName, Email, Address from Users",_connection);
            using var reader = userCommand.ExecuteReader();
            
            List<User> userList = new List<User>{};
            while (reader.Read())
            {
                var user = new User(reader.GetString(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),reader.GetString(4),reader.GetString(5));
                userList.Add(user);
            }
            _connection.Close();
            return userList;
        }

        public void AddAccount(string username,string password,string firstName, string lastName, string address,string email)
        {
            _connection.Open();
            using SqliteCommand addAccountCmd = new SqliteCommand("Insert into Users (Username,Password,FirstName,LastName,Address,Email) values (@username,@password,@firstName,@lastName,@address,@email)",_connection);
            addAccountCmd.Parameters.AddWithValue("@username",username);
            addAccountCmd.Parameters.AddWithValue("@password",password);
            addAccountCmd.Parameters.AddWithValue("@firstName",firstName);
            addAccountCmd.Parameters.AddWithValue("@lastName",lastName);
            addAccountCmd.Parameters.AddWithValue("@address",address);
            addAccountCmd.Parameters.AddWithValue("@email",email);

            addAccountCmd.ExecuteNonQuery();
            _connection.Close();
        }

        public int GetValidActionsForCatalog()
        {
            _connection.Open();
            using SqliteCommand command = new SqliteCommand("SELECT * From Products;",_connection);

            using var reader = command.ExecuteReader();

            int num = 1;
            while (reader.Read())
            {
                num += 1;
            }
            _connection.Close();
            return num;
        }
    }
}