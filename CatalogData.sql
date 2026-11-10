CREATE Table Catalog (
ItemID INTEGER PRIMARY,
ItemName NVARCHAR(10000),
CategoryName NVARCHAR(10000),
CategoryID INTEGER,
UnitPrice DECIMAL(10,2),
Stock Integer
)

Insert into Catalog values
(1,'Mediheal Collagen Essential Face Sheet Mask', 'Skincare Product',1,21.90,100),
(2,'Wonrizon Sun and Moon Tapestry', 'Home Decoration',2,9.99,250),
(3,'Freshmint Charcoal Infused Memory Foam Bath Mat','Home Essentials',3,12.59,50)


