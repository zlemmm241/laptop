CREATE DATABASE IF NOT EXISTS dss_laptop;
USE dss_laptop;

-- 1. Bảng Thương hiệu (Brands)
CREATE TABLE Brands (
    id INT AUTO_INCREMENT PRIMARY KEY,
    brand_name VARCHAR(50) NOT NULL UNIQUE
);

-- 2. Bảng Phân loại phân khúc (Categories)
CREATE TABLE Categories (
    id INT AUTO_INCREMENT PRIMARY KEY,
    category_name VARCHAR(50) NOT NULL UNIQUE
);

-- 3. Bảng Laptop (Laptops)
CREATE TABLE Laptops (
    id INT AUTO_INCREMENT PRIMARY KEY,
    brand_id INT,
    category_id INT,
    model_name VARCHAR(255) NOT NULL,
    price DECIMAL(15, 2) NOT NULL,
    cpu VARCHAR(100) NOT NULL,
    ram INT NOT NULL, -- Đơn vị: GB
    storage INT NOT NULL, -- Đơn vị: GB
    screen_size DECIMAL(3,1) NOT NULL, -- Đơn vị: Inch
    weight DECIMAL(3,2) NOT NULL, -- Đơn vị: Kg
    battery_capacity INT NOT NULL, -- Đơn vị: Wh
    image_url VARCHAR(255),
    FOREIGN KEY (brand_id) REFERENCES Brands(id) ON DELETE SET NULL,
    FOREIGN KEY (category_id) REFERENCES Categories(id) ON DELETE SET NULL
);

-- 4. Bảng Các đặc trưng ẩn phục vụ cho Hệ Luật (Features)
CREATE TABLE Features (
    id INT AUTO_INCREMENT PRIMARY KEY,
    feature_name VARCHAR(100) NOT NULL UNIQUE
);

-- 5. Bảng trung gian kết nối Laptop và Đặc trưng (Laptop_Features)
CREATE TABLE Laptop_Features (
    laptop_id INT,
    feature_id INT,
    PRIMARY KEY (laptop_id, feature_id),
    FOREIGN KEY (laptop_id) REFERENCES Laptops(id) ON DELETE CASCADE,
    FOREIGN KEY (feature_id) REFERENCES Features(id) ON DELETE CASCADE
);
USE dss_laptop;

-- Thêm các hãng còn thiếu (Bỏ qua nếu đã có)
INSERT INTO Brands (brand_name) 
VALUES ('Lenovo'), ('MSI')
ON DUPLICATE KEY UPDATE brand_name=brand_name;

-- Đảm bảo có phân khúc Gaming và Đồ họa
INSERT INTO Categories (category_name) 
VALUES ('Gaming'), ('Đồ họa kỹ thuật'), ('Văn phòng mỏng nhẹ')
ON DUPLICATE KEY UPDATE category_name=category_name;
