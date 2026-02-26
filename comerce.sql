create table users
(
id	SERIAL primary key ,
fullname VARCHAR(255) not null ,
email VARCHAR(100) not null unique ,
phone VARCHAR(30) not null unique ,	
address	VARCHAR(255) not null
);

create table categories
(
id	SERIAL primary key ,
name VARCHAR(255) not null ,
isActive BOOLEAN 	
);

create table products
(
id	SERIAL primary key ,
category_id	INT references categories(id) , 
name VARCHAR(30) not null ,
description	VARCHAR(500) ,
price DECIMAL	,
quantity INT
);
create table orders
(
id	SERIAL primary key ,
user_id	INT references users(id) ,
total_amount DECIMAL ,	
status	INT	,
created_at	TIMESTAMP ,
delivered_at	TIMESTAMP
);

create table orderItems
(
id	SERIAL primary key ,
product_id	INT references products(id) ,
order_id	INT references orders(id) ,
quantity	INT	,
amount	DECIMAL	
);
