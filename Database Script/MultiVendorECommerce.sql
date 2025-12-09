DROP DATABASE multivendorecommerece;
CREATE DATABASE multivendorecommerece;
USE multivendorecommerece;

CREATE TABLE Users (
	user_id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(30),
    email VARCHAR(50) UNIQUE,
    password_hash VARCHAR(50),
    phone VARCHAR(15),
    role VARCHAR(15),
    created_at DATETIME,
	updated_at DATETIME,
    is_active BOOLEAN,
    INDEX(email)
);

CREATE TABLE Vendors (
	vendor_id INT PRIMARY KEY,
    name VARCHAR(30),
	description TEXT,
	address VARCHAR(100),
	status ENUM('Pending', 'Approved', 'Rejected'),
	created_at DATETIME,
    updated_at DATETIME,
    FOREIGN KEY(vendor_id) REFERENCES Users(user_id) ON DELETE CASCADE
);

CREATE TABLE Categories (
	category_id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(30) UNIQUE,
    description TEXT,
    created_at DATETIME
);

CREATE TABLE Products (
	product_id INT PRIMARY KEY AUTO_INCREMENT,
    vendor_id INT,
    category_id INT,
    name VARCHAR(100),
    description TEXT,
    price INT,
    stock INT,
	status ENUM('Pending', 'Approved', 'Rejected'),
	created_at DATETIME,
    updated_at DATETIME,
	FOREIGN KEY(vendor_id) REFERENCES Vendors(vendor_id) ON DELETE CASCADE,
	FOREIGN KEY(category_id) REFERENCES Categories(category_id) ON DELETE CASCADE
);

CREATE TABLE ProductImages (
	product_image_id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT,
    url TEXT,
    created_at DATETIME,
	FOREIGN KEY(product_id) REFERENCES Products(product_id) ON DELETE CASCADE
);

CREATE TABLE ProductReviews (
	product_review_id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT,
	user_id INT,
    rating INT CHECK (rating BETWEEN 1 AND 5),
    comment TEXT,
    created_at DATETIME,
	FOREIGN KEY(product_id) REFERENCES Products(product_id) ON DELETE CASCADE,
	FOREIGN KEY(user_id) REFERENCES Users(user_id) ON DELETE CASCADE
);

CREATE TABLE CartItems (
	cart_item_id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT,
	user_id INT,
    created_at DATETIME,
    updated_at DATETIME,
    quantity INT,
	FOREIGN KEY(product_id) REFERENCES Products(product_id) ON DELETE CASCADE,
	FOREIGN KEY(user_id) REFERENCES Users(user_id) ON DELETE CASCADE,
    UNIQUE(user_id, product_id)
);

CREATE TABLE Orders (
	order_id INT PRIMARY KEY AUTO_INCREMENT,
	user_id INT,
    created_at DATETIME,
    updated_at DATETIME,
    total_amount INT,
    payment_id INT,
    payment_status ENUM('Pending', 'Paid', 'Failed', 'Refunded'),
	order_status ENUM('Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Cancelled'),
	FOREIGN KEY(user_id) REFERENCES Users(user_id) ON DELETE CASCADE
);

CREATE TABLE OrderItems (
	order_item_id INT PRIMARY KEY AUTO_INCREMENT,
    order_id INT,
    product_id INT,
	vendor_id INT,
    quantity INT,
	unit_price INT,
	sub_total INT GENERATED ALWAYS AS (quantity * unit_price) STORED,
	FOREIGN KEY(product_id) REFERENCES Products(product_id) ON DELETE CASCADE,
    FOREIGN KEY(vendor_id) REFERENCES Vendors(vendor_id) ON DELETE CASCADE,
    FOREIGN KEY(order_id) REFERENCES Orders(order_id) ON DELETE CASCADE
);

CREATE TABLE Payments (
	payment_id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT,
    order_id INT,
    amount INT,
    status ENUM('Pending', 'Success', 'Failed'),
    transaction_ref VARCHAR(100),
    paid_at DATETIME,
	FOREIGN KEY(order_id) REFERENCES Orders(order_id) ON DELETE CASCADE
);

CREATE TABLE AdminLogs (
	log_id INT PRIMARY KEY AUTO_INCREMENT,
	admin_id INT,
    action_type VARCHAR(100),
    description TEXT,
    created_at DATETIME,
	FOREIGN KEY(admin_id) REFERENCES Users(user_id) ON DELETE CASCADE
);

CREATE TABLE Notifications (
	notification_id INT PRIMARY KEY AUTO_INCREMENT,
	user_id INT,
    title VARCHAR(100),
    message TEXT,
    created_at DATETIME,
    is_read BOOLEAN,
	FOREIGN KEY(user_id) REFERENCES Users(user_id) ON DELETE CASCADE
);

ALTER TABLE Orders
ADD CONSTRAINT fk_constraint_name
FOREIGN KEY (payment_id)
REFERENCES Payments(payment_id);

GRANT ALL PRIVILEGES ON MultiVendorECommerce.* TO 'essam'@'localhost';
FLUSH PRIVILEGES;

GRANT ALL PRIVILEGES ON multivendorecommerece.* TO 'essam'@'localhost';
FLUSH PRIVILEGES;

select * FROM Users;




