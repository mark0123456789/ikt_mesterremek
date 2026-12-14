-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Dec 14. 19:53
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `furniq`
--
CREATE DATABASE IF NOT EXISTS `furniq` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE `furniq`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `addresses`
--

CREATE TABLE `addresses` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `postal_code` varchar(10) NOT NULL,
  `city` varchar(50) NOT NULL,
  `street` varchar(100) NOT NULL,
  `house_number` varchar(20) NOT NULL,
  `is_default` tinyint(1) DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `addresses`
--

INSERT INTO `addresses` (`id`, `user_id`, `name`, `postal_code`, `city`, `street`, `house_number`, `is_default`) VALUES
(1, 1, 'Kovacs Peter', '3530', 'Miskolc', 'Fo utca', '12', 1),
(2, 2, 'Nagy Anna', '3525', 'Miskolc', 'Kossuth utca', '25', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `bathroom`
--

CREATE TABLE `bathroom` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `bathroom`
--

INSERT INTO `bathroom` (`id`, `name`, `description`, `price`, `stock`, `image_url`, `active`) VALUES
(1, 'Bathroom Cabinet', 'Modern furdoszobai szekreny', 45990.00, 10, 'bathroom_cabinet.jpg', 1),
(2, 'Mirror Cabinet', 'Furdoszobai tukros szekreny', 32990.00, 6, 'mirror_cabinet.jpg', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `bedroom`
--

CREATE TABLE `bedroom` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `bedroom`
--

INSERT INTO `bedroom` (`id`, `name`, `description`, `price`, `stock`, `image_url`, `active`) VALUES
(1, 'Double Bed', 'Modern franciaagy ket szemelyre', 159990.00, 5, 'double_bed.jpg', 1),
(2, 'Wardrobe', 'Nagy meretu modern ruhasszekreny', 119990.00, 8, 'wardrobe.jpg', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `carts`
--

CREATE TABLE `carts` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `product_id` int(11) NOT NULL,
  `quantity` int(11) NOT NULL DEFAULT 1,
  `added_at` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `carts`
--

INSERT INTO `carts` (`id`, `user_id`, `product_id`, `quantity`, `added_at`) VALUES
(1, 1, 1, 1, '2026-11-22 13:06:44'),
(2, 1, 3, 2, '2026-11-22 13:06:44'),
(3, 2, 2, 1, '2026-11-22 13:06:44');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `categories`
--

CREATE TABLE `categories` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  `imgUrl` varchar(1000) DEFAULT NULL,
  `is_active` tinyint(1) DEFAULT 1,
  `is_featured` tinyint(1) DEFAULT 0,
  `display_order` int(11) DEFAULT 0,
  `created_at` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `categories`
--

INSERT INTO `categories` (`id`, `name`, `description`, `imgUrl`, `is_active`, `is_featured`, `display_order`, `created_at`) VALUES
(1, 'Living Room', 'Elevate your everyday lounging with pieces designed for comfort and style.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ5y8mMaLa3BJbHGulO89mD7G9q_LwVOMzvjpq4W5SFZA&s=10', 1, 1, 1, '2026-12-14 18:51:35'),
(2, 'Bedroom', 'Create your ultimate sanctuary for restful nights and cozy mornings.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR2X8zY7XSSIx7kLF-rlmbHcdpbSCGWUg08pupOwXmcAQ&s=10', 1, 1, 2, '2026-12-14 18:51:35'),
(3, 'Kitchen', 'Smart essentials and timeless designs for the true heart of your home.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQAAQnqnTvZjjqn_xeYZxqFYm-3uOFG18jCkYH916AW1A&s=10', 1, 1, 3, '2026-12-14 18:51:35'),
(4, 'Dining Room', 'Gather around in style with tables and seating made for unforgettable meals.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRKhLSFmKxF6qJbnj6njdK2xJwxYcqpVj0UyNdU1kJg0w&s=10', 1, 1, 4, '2026-12-14 18:51:35'),
(5, 'Bathroom', 'Turn your daily routine into a spa-like retreat with sleek, modern touches.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQoucI4zDV9M10ibdd-JroWl5GK0uNI4RVG9QBIuvsyAw&s=10', 1, 0, 5, '2026-12-14 18:51:35'),
(6, 'Hallway', 'Make a lasting first impression with clever storage and welcoming accents.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQktGRac2aQn2EeyfUktjoUnJyDbwBDRgfwcVBz7_SFmg&s=10', 1, 0, 6, '2026-12-14 18:51:35'),
(7, 'Home Office', 'Boost your focus and productivity with ergonomic, inspiring workspace solutions.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSj-EIRnswF007pzdeG4cogohAcY1rYwU06e0BWQSqL4g&s=10', 1, 0, 7, '2026-12-14 18:51:35'),
(8, 'Outdoor & Garden', 'Bring indoor comfort outside and transform your patio into a summer oasis.', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQT4ahIBa3_Mux2JWkSL5HwyUmW3t_XktQvja6GdYCSW4w&s=10', 1, 0, 8, '2026-12-14 18:51:35');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `dining_room`
--

CREATE TABLE `dining_room` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `dining_room`
--

INSERT INTO `dining_room` (`id`, `name`, `description`, `price`, `stock`, `image_url`, `active`) VALUES
(1, 'Dining Table', 'Fa etkezoasztal 6 szemelyre', 129990.00, 8, 'dining_table.jpg', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `hallway`
--

CREATE TABLE `hallway` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `hallway`
--

INSERT INTO `hallway` (`id`, `name`, `description`, `price`, `stock`, `image_url`, `active`) VALUES
(1, 'Shoe Cabinet', 'Modern ciposszekreny', 34990.00, 9, 'shoe_cabinet.jpg', 1),
(2, 'Hallway Mirror', 'Fali tukor eloszobaba', 19990.00, 14, 'hallway_mirror.jpg', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `home_office`
--

CREATE TABLE `home_office` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `kitchen`
--

CREATE TABLE `kitchen` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `kitchen`
--

INSERT INTO `kitchen` (`id`, `name`, `description`, `price`, `stock`, `image_url`, `active`) VALUES
(2, 'Kitchen Chair', 'Modern kenyelmes konyhai szek', 24990.00, 15, 'kitchen_chair.jpg', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `living_room`
--

CREATE TABLE `living_room` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `living_room`
--

INSERT INTO `living_room` (`id`, `name`, `description`, `price`, `stock`, `image_url`, `active`) VALUES
(1, 'Modern Sofa', 'Modern szurke kanape nappaliba', 189990.00, 5, 'sofa.jpg', 1),
(2, 'Coffee Table', 'Minimalista dohanyzoasztal', 39990.00, 12, 'coffee_table.jpg', 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `orders`
--

CREATE TABLE `orders` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `product_id` int(11) NOT NULL,
  `quantity` int(11) NOT NULL,
  `unit_price` decimal(10,2) NOT NULL,
  `order_date` datetime DEFAULT current_timestamp(),
  `status` varchar(50) DEFAULT NULL,
  `payment_method` varchar(50) DEFAULT NULL,
  `shipping_method` varchar(50) DEFAULT NULL,
  `total_price` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `orders`
--

INSERT INTO `orders` (`id`, `user_id`, `product_id`, `quantity`, `unit_price`, `order_date`, `status`, `payment_method`, `shipping_method`, `total_price`) VALUES
(1, 1, 1, 1, 189990.00, '2026-11-22 13:06:44', 'Processing', 'Card', 'Home delivery', 189990.00),
(2, 2, 2, 1, 129990.00, '2026-11-22 13:06:44', 'Delivered', 'Cash', 'Home delivery', 129990.00),
(3, 1, 3, 2, 69990.00, '2026-11-22 13:06:44', 'Shipped', 'Card', 'Parcel locker', 139980.00);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `outdoor_garden`
--

CREATE TABLE `outdoor_garden` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `products`
--

CREATE TABLE `products` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `category` varchar(50) DEFAULT NULL,
  `image_url` varchar(255) DEFAULT NULL,
  `active` tinyint(1) DEFAULT 1,
  `created_at` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `products`
--

INSERT INTO `products` (`id`, `name`, `description`, `price`, `stock`, `category`, `image_url`, `active`, `created_at`) VALUES
(1, 'Modern Sofa', 'Modern szurke kanape nappaliba', 189990.00, 5, 'Living Room', 'sofa.jpg', 1, '2026-11-22 13:06:44'),
(2, 'Dining Table', 'Fa etkezoasztal 6 szemelyre', 129990.00, 8, 'Dining Room', 'table.jpg', 1, '2026-11-22 13:06:44'),
(3, 'Office Chair', 'Ergonomikus irodai szek', 69990.00, 12, 'Home Office', 'chair.jpg', 1, '2026-11-22 13:06:44'),
(4, 'Double Bed', 'Modern franciaagy', 159990.00, 4, 'Bedroom', 'bed.jpg', 1, '2026-11-22 13:06:44');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `reviews`
--

CREATE TABLE `reviews` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `product_id` int(11) NOT NULL,
  `rating` int(11) NOT NULL,
  `comment` text DEFAULT NULL,
  `created_at` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `reviews`
--

INSERT INTO `reviews` (`id`, `user_id`, `product_id`, `rating`, `comment`, `created_at`) VALUES
(1, 1, 1, 5, 'Nagyon kenyelmes es jo minosegu kanape.', '2026-11-22 13:06:44'),
(2, 2, 2, 4, 'Szep asztal, konnyu volt osszeszerelni.', '2026-11-22 13:06:44'),
(3, 1, 3, 5, 'Nagyon kenyelmes irodai szek.', '2026-11-22 13:06:44'),
(4, 2, 1, 4, 'Jo minoseg, elegedett vagyok vele.', '2026-11-22 13:06:44');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `email` varchar(100) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `role` varchar(20) DEFAULT NULL,
  `registration_date` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `users`
--

INSERT INTO `users` (`id`, `name`, `email`, `password_hash`, `phone`, `role`, `registration_date`) VALUES
(1, 'Kovacs Peter', 'peter@gmail.com', 'test123', '+36301234567', 'user', '2026-11-22 13:06:44'),
(2, 'Nagy Anna', 'anna@gmail.com', 'test123', '+36309876543', 'user', '2026-11-22 13:06:44'),
(3, 'Admin User', 'admin@furniq.hu', 'admin123', '+36301112233', 'admin', '2026-11-22 13:06:44');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `addresses`
--
ALTER TABLE `addresses`
  ADD PRIMARY KEY (`id`),
  ADD KEY `user_id` (`user_id`);

--
-- A tábla indexei `bathroom`
--
ALTER TABLE `bathroom`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `bedroom`
--
ALTER TABLE `bedroom`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `carts`
--
ALTER TABLE `carts`
  ADD PRIMARY KEY (`id`),
  ADD KEY `user_id` (`user_id`),
  ADD KEY `product_id` (`product_id`);

--
-- A tábla indexei `categories`
--
ALTER TABLE `categories`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `dining_room`
--
ALTER TABLE `dining_room`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `hallway`
--
ALTER TABLE `hallway`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `home_office`
--
ALTER TABLE `home_office`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `kitchen`
--
ALTER TABLE `kitchen`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `living_room`
--
ALTER TABLE `living_room`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`id`),
  ADD KEY `user_id` (`user_id`),
  ADD KEY `product_id` (`product_id`);

--
-- A tábla indexei `outdoor_garden`
--
ALTER TABLE `outdoor_garden`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`id`);

--
-- A tábla indexei `reviews`
--
ALTER TABLE `reviews`
  ADD PRIMARY KEY (`id`),
  ADD KEY `user_id` (`user_id`),
  ADD KEY `product_id` (`product_id`);

--
-- A tábla indexei `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `addresses`
--
ALTER TABLE `addresses`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT a táblához `bathroom`
--
ALTER TABLE `bathroom`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT a táblához `bedroom`
--
ALTER TABLE `bedroom`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT a táblához `carts`
--
ALTER TABLE `carts`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT a táblához `categories`
--
ALTER TABLE `categories`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT a táblához `dining_room`
--
ALTER TABLE `dining_room`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT a táblához `hallway`
--
ALTER TABLE `hallway`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT a táblához `home_office`
--
ALTER TABLE `home_office`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT a táblához `kitchen`
--
ALTER TABLE `kitchen`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT a táblához `living_room`
--
ALTER TABLE `living_room`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT a táblához `orders`
--
ALTER TABLE `orders`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT a táblához `outdoor_garden`
--
ALTER TABLE `outdoor_garden`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT a táblához `products`
--
ALTER TABLE `products`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT a táblához `reviews`
--
ALTER TABLE `reviews`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT a táblához `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `addresses`
--
ALTER TABLE `addresses`
  ADD CONSTRAINT `addresses_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `carts`
--
ALTER TABLE `carts`
  ADD CONSTRAINT `carts_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `carts_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `orders_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `reviews`
--
ALTER TABLE `reviews`
  ADD CONSTRAINT `reviews_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `reviews_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
