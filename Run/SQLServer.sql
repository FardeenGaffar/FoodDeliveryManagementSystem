CREATE TABLE Restaurants (
 RestaurantID int IDENTITY(1,1) PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE,
 Area nvarchar(60) NOT NULL DEFAULT 'Dhaka',
 Cuisine nvarchar(60) NOT NULL, Minutes int NOT NULL CHECK (Minutes BETWEEN 1 AND 300)
);
CREATE TABLE Customers (
 CustomerID int IDENTITY(1,1) PRIMARY KEY, FullName nvarchar(100) NOT NULL, Address nvarchar(250) NOT NULL
);
CREATE TABLE Riders (
 RiderID int IDENTITY(1,1) PRIMARY KEY, FullName nvarchar(100) NOT NULL
);
CREATE TABLE Accounts (
 Disabled int NOT NULL DEFAULT 0, LoginVersion int NOT NULL DEFAULT 0,
 AccountID int IDENTITY(1,1) PRIMARY KEY, Email nvarchar(150) NOT NULL UNIQUE,
 Salt varchar(64) NOT NULL, PasswordHash varchar(100) NOT NULL,
 UserRole varchar(20) NOT NULL, CustomerID int REFERENCES Customers(CustomerID),
 RestaurantID int REFERENCES Restaurants(RestaurantID), RiderID int REFERENCES Riders(RiderID),
 CHECK ((UserRole='Customer' AND CustomerID IS NOT NULL AND RestaurantID IS NULL AND RiderID IS NULL)
 OR (UserRole='Restaurant' AND RestaurantID IS NOT NULL AND CustomerID IS NULL AND RiderID IS NULL)
 OR (UserRole='Rider' AND RiderID IS NOT NULL AND RestaurantID IS NULL AND CustomerID IS NULL)
 OR (UserRole='Admin' AND RiderID IS NULL AND CustomerID IS NULL AND RestaurantID IS NULL))
);
CREATE TABLE MenuItems (
 MenuItemID int IDENTITY(1,1) PRIMARY KEY, RestaurantID int NOT NULL REFERENCES Restaurants(RestaurantID),
 DishName nvarchar(100) NOT NULL, Price int NOT NULL CHECK (Price BETWEEN 1 AND 100000),
 Available int NOT NULL DEFAULT 1 CHECK (Available IN (0,1)), UNIQUE(RestaurantID,DishName)
);
CREATE TABLE Orders (
 Archived int NOT NULL DEFAULT 0,
 OrderID int IDENTITY(1,1) PRIMARY KEY, CustomerID int NOT NULL REFERENCES Customers(CustomerID),
 RestaurantID int NOT NULL REFERENCES Restaurants(RestaurantID), RiderID int REFERENCES Riders(RiderID),
 DeliveryAddress nvarchar(250) NOT NULL, DeliveryFee int NOT NULL DEFAULT 50 CHECK(DeliveryFee>=0),
 Progress int NOT NULL DEFAULT 0 CHECK(Progress BETWEEN 0 AND 100),
 Status varchar(20) NOT NULL DEFAULT 'Received' CHECK(Status IN ('Received','Preparing','Ready','On the way','Delivered')),
 LastLocation nvarchar(200), OrderedAt varchar(25) NOT NULL, PickupAt varchar(25),
 CHECK ((Status='Received' AND Progress=0) OR (Status='Preparing' AND Progress BETWEEN 1 AND 99)
 OR (Status='Ready' AND Progress=100) OR (Status IN ('On the way','Delivered') AND Progress=100 AND RiderID IS NOT NULL))
);
CREATE TABLE OrderItems (
 OrderID int NOT NULL REFERENCES Orders(OrderID), MenuItemID int NOT NULL REFERENCES MenuItems(MenuItemID),
 Quantity int NOT NULL CHECK(Quantity BETWEEN 1 AND 99), UnitPrice int NOT NULL CHECK(UnitPrice>0),
 PRIMARY KEY(OrderID,MenuItemID)
);
CREATE TABLE AppState (StateID int PRIMARY KEY, Revision int NOT NULL);
INSERT INTO AppState VALUES (1,0);
CREATE INDEX IXCustomer ON Orders(CustomerID);
CREATE INDEX IXRestaurant ON Orders(RestaurantID);
CREATE INDEX IXRider ON Orders(RiderID);
