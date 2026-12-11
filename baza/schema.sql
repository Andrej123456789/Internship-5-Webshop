CREATE TYPE CATEGORY AS ENUM (
	'ELECTRONICS',
	'PERIPHERAL',
	'SOFTWARE',
	'OTHER'
);

CREATE TYPE STATUS AS ENUM (
	'PROCESSING',
	'SENT',
	'DELIVERED',
	'CANCELED'
);

CREATE TABLE webshop_user (
	user_id SERIAL PRIMARY KEY,
	user_name VARCHAR(100) NOT NULL,
	user_surname VARCHAR(200),
	user_birth DATE,
	user_email VARCHAR(200) UNIQUE NOT NULL
);

CREATE TABLE webshop_product (
	product_id SERIAL PRIMARY KEY,
	product_name VARCHAR(200) NOT NULL,
	product_category CATEGORY,
	product_price FLOAT,
	product_available INTEGER
);

CREATE TABLE webshop_reservation (
	reservation_id SERIAL PRIMARY KEY,
	user_id INTEGER NOT NULL,
	reservation_amount INTEGER,
	reservation_total_price FLOAT,
	reservation_date DATE,
	reservation_status STATUS
);

CREATE TABLE webshop_reservation_product (
	reservation_product_id SERIAL PRIMARY KEY,
	reservation_id INTEGER NOT NULL,
	product_id INTEGER NOT NULL,
	reservation_product_amount INTEGER,

	FOREIGN KEY (reservation_id) REFERENCES webshop_reservation(reservation_id),
	FOREIGN KEY (product_id) REFERENCES webshop_product(product_id)
);
