create table roles (
	id serial primary key,
	name character varying(64) unique not null
);

create table users (
	id serial primary key,
	role_id integer not null,
	surname character varying(255) not null,
	name character varying(255) not null,
	patronymic character varying(255) not null,
	login character varying(255) unique not null,
	password character varying(255) not null,

	foreign key (role_id) references roles (id)
);

create table product_naming (
	id serial primary key,
	name character varying(64) unique not null
);

create table measure_units (
	id serial primary key,
	name character varying(64) unique not null
);

create table suppliers (
	id serial primary key,
	name character varying(64) unique not null
);

create table manufacturers (
	id serial primary key,
	name character varying(64) unique not null
);

create table categories (
	id serial primary key,
	name character varying(64) unique not null
);

create table products (
	id serial primary key,
	article character varying(64) unique not null,
	product_naming_id integer not null,
	measure_unit_id integer not null,
	price numeric not null,
	supplier_id integer not null,
	manufacturer_id integer not null,
	category_id integer not null,
	discount integer not null default 0,
	quantity integer not null default 0,
	description text not null,
	image character varying(255),

	foreign key (product_naming_id) references product_naming (id),
	foreign key (measure_unit_id) references measure_units (id),
	foreign key (supplier_id) references suppliers (id),
	foreign key (manufacturer_id) references manufacturers (id),
	foreign key (category_id) references categories (id)
);

create table statuses (
	id serial primary key,
	name character varying(64) unique not null
);

create table pickup_points (
	id serial primary key,
	post_index character varying(6) not null,
	city character varying(255) not null,
	street character varying(255) not null,
	house character varying(8) not null
);

create table orders (
 	id serial primary key,
	order_date date not null default NOW(),
	delivery_date date not null,
	pickup_point_id integer not null,
	user_id integer not null,
	code character varying(32) not null,
	status_id integer not null,

	foreign key (pickup_point_id) references pickup_points (id),
	foreign key (status_id) references statuses (id)
);

create table orders_products (
	id serial primary key,
	order_id integer not null,
	product_id integer not null,
	quantity integer not null default 0,

	foreign key (order_id) references orders (id),
	foreign key (product_id) references products (id)
);

