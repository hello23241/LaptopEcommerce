USE [Your_Database_Name_Here];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

BEGIN TRY
	/* =========================
	   CLEAN OLD DATA (FK-SAFE)
	   ========================= */
	DELETE FROM [dbo].[OrderDetails];
	DELETE FROM [dbo].[Cart];
	DELETE FROM [dbo].[Wishlist];
	DELETE FROM [dbo].[Reviews];
	DELETE FROM [dbo].[ProductDetails];
	DELETE FROM [dbo].[Products];
	DELETE FROM [dbo].[Brands];
	DELETE FROM [dbo].[Categories];

	/* =========================
	   CATEGORIES
	   ========================= */
	INSERT INTO [dbo].[Categories] ([CategoryName], [Description], [Icon], [Slug], [ParentID])
	VALUES
		(N'Laptop',       N'Các dòng laptop học tập, văn phòng và gaming hiệu năng cao.', N'fa-laptop',         N'laptop',   NULL),
		(N'Chuột',        N'Chuột không dây và gaming mouse chính xác cao.',               N'fa-computer-mouse', N'mouse',    NULL),
		(N'Tai nghe',     N'Tai nghe chống ồn, âm thanh chi tiết, đeo thoải mái.',         N'fa-headphones',     N'headset',  NULL),
		(N'Balo/Túi xách',N'Balo và túi chống sốc bảo vệ laptop khi di chuyển.',           N'fa-briefcase',      N'bag',      NULL),
		(N'Lót chuột',    N'Bề mặt di chuột mượt, tối ưu tracking cho công việc và game.', N'fa-table',          N'mousepad', NULL);

	/* =========================
	   BRANDS
	   ========================= */
	INSERT INTO [dbo].[Brands] ([BrandName], [BrandLogo], [ContactInfo], [Address])
	VALUES
		(N'Apple',    N'apple.png',    N'support@apple.local',    N'Cupertino, CA'),
		(N'ASUS',     N'asus.png',     N'support@asus.local',     N'Taipei, Taiwan'),
		(N'Dell',     N'dell.png',     N'support@dell.local',     N'Round Rock, TX'),
		(N'HP',       N'hp.png',       N'support@hp.local',       N'Palo Alto, CA'),
		(N'Logitech', N'logitech.png', N'support@logitech.local', N'Lausanne, Switzerland'),
		(N'Razer',    N'razer.png',    N'support@razer.local',    N'Irvine, CA'),
		(N'Sony',     N'sony.png',     N'support@sony.local',     N'Tokyo, Japan');

	DECLARE @CatLaptop   INT = (SELECT TOP 1 [CategoryId] FROM [dbo].[Categories] WHERE [Slug] = N'laptop');
	DECLARE @CatMouse    INT = (SELECT TOP 1 [CategoryId] FROM [dbo].[Categories] WHERE [Slug] = N'mouse');
	DECLARE @CatHeadset  INT = (SELECT TOP 1 [CategoryId] FROM [dbo].[Categories] WHERE [Slug] = N'headset');
	DECLARE @CatBag      INT = (SELECT TOP 1 [CategoryId] FROM [dbo].[Categories] WHERE [Slug] = N'bag');
	DECLARE @CatMousepad INT = (SELECT TOP 1 [CategoryId] FROM [dbo].[Categories] WHERE [Slug] = N'mousepad');

	DECLARE @BrandApple    INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'Apple');
	DECLARE @BrandAsus     INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'ASUS');
	DECLARE @BrandDell     INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'Dell');
	DECLARE @BrandHP       INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'HP');
	DECLARE @BrandLogitech INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'Logitech');
	DECLARE @BrandRazer    INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'Razer');
	DECLARE @BrandSony     INT = (SELECT TOP 1 [BrandId] FROM [dbo].[Brands] WHERE [BrandName] = N'Sony');

	/* =========================
	   PRODUCTS (26 items)
	   ========================= */
	INSERT INTO [dbo].[Products]
	(
		[ProductName], [Description], [BrandID], [CategoryID],
		[BasePrice], [StockQuantity], [ProductImage], [Status], [CreatedAt]
	)
	VALUES
	(N'Laptop ASUS ROG Zephyrus G14', N'Laptop gaming mỏng nhẹ, hiệu năng bứt phá với thiết kế đậm chất game thủ.', @BrandAsus, @CatLaptop, 42990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'asus-rog-zephyrus-g14.png', N'Available', GETDATE()),
	(N'Laptop ASUS TUF Gaming A15', N'Bền bỉ chuẩn quân đội, chiến game ổn định và làm việc đa nhiệm mượt mà mỗi ngày.', @BrandAsus, @CatLaptop, 25990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'asus-tuf-a15.png', N'Available', GETDATE()),
	(N'Laptop ASUS Zenbook 14', N'Ultrabook thanh lịch cho dân văn phòng, pin tốt và màn hình đẹp cho công việc sáng tạo.', @BrandAsus, @CatLaptop, 28990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'asus-zenbook-14.png', N'Available', GETDATE()),
	(N'Lót chuột ASUS ROG Balteus', N'Lót chuột cao cấp cho gaming setup, bề mặt tracking chính xác và thẩm mỹ nổi bật.', @BrandAsus, @CatMousepad, 1890000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'asus-rog-balteus.png', N'Available', GETDATE()),

	(N'Laptop Dell Alienware M16', N'Quái vật gaming màn hình lớn, hiệu năng mạnh mẽ cho game AAA và render nặng.', @BrandDell, @CatLaptop, 57990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-alienware-m16.png', N'Available', GETDATE()),
	(N'Laptop Dell XPS 13', N'Mỏng nhẹ cao cấp, trải nghiệm gõ phím và hiển thị tuyệt vời cho doanh nhân hiện đại.', @BrandDell, @CatLaptop, 36990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-xps-13.png', N'Available', GETDATE()),
	(N'Laptop Dell Inspiron 14', N'Lựa chọn cân bằng giữa hiệu năng và giá trị cho học tập, làm việc và giải trí.', @BrandDell, @CatLaptop, 21990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-inspiron-14.png', N'Available', GETDATE()),
	(N'Túi chống sốc Dell Premier', N'Túi laptop sang trọng, chống sốc tốt và phù hợp di chuyển hằng ngày.', @BrandDell, @CatBag, 1290000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-premier-bag.png', N'Available', GETDATE()),

	(N'Laptop HP Envy x360', N'Laptop xoay gập linh hoạt, phù hợp làm việc sáng tạo và học tập đa tình huống.', @BrandHP, @CatLaptop, 27990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'hp-envy-x360.png', N'Available', GETDATE()),
	(N'Laptop HP Spectre x360', N'Dòng premium mỏng nhẹ, màn hình sắc nét và trải nghiệm cao cấp trong từng chi tiết.', @BrandHP, @CatLaptop, 39990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'hp-spectre-x360.jpg', N'Available', GETDATE()),
	(N'Laptop HP Victus 16', N'Laptop gaming tản nhiệt tốt, hiệu suất ổn định cho cả chơi game và làm việc nặng.', @BrandHP, @CatLaptop, 24990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'hp-victus-16.png', N'Available', GETDATE()),

	(N'Laptop MacBook Air M3 13 inch', N'Mỏng nhẹ, yên tĩnh và pin lâu; lựa chọn lý tưởng cho công việc di động chuyên nghiệp.', @BrandApple, @CatLaptop, 32990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'macbook-air-m3.png', N'Available', GETDATE()),
	(N'Laptop MacBook Pro M3', N'Hiệu năng đột phá với chip M3, xử lý mượt từ chỉnh ảnh đến dựng video chuyên sâu.', @BrandApple, @CatLaptop, 51990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'macbook-pro-m3.jpg', N'Available', GETDATE()),

	(N'Chuột Logitech MX Master 3S', N'Chuột công thái học cao cấp, cuộn siêu tốc và tracking chính xác trên nhiều bề mặt.', @BrandLogitech, @CatMouse, 2590000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'logitech-mx-master-3s.png', N'Available', GETDATE()),
	(N'Tai nghe Logitech G Pro X', N'Tai nghe gaming âm thanh chi tiết, micro rõ ràng giúp giao tiếp đội nhóm hiệu quả.', @BrandLogitech, @CatHeadset, 3290000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'logitech-g-pro-x.png', N'Available', GETDATE()),

	(N'Laptop Razer Blade 14', N'Gaming laptop nhỏ gọn nhưng đầy uy lực, cân bằng giữa hiệu năng và tính cơ động.', @BrandRazer, @CatLaptop, 49990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'razer-blade-14.png', N'Available', GETDATE()),
	(N'Laptop Razer Blade 16', N'Cấu hình cao cấp cho game thủ và creator, xử lý nặng vẫn mượt và ổn định.', @BrandRazer, @CatLaptop, 59990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'razer-blade-16.png', N'Available', GETDATE()),
	(N'Lót chuột Razer BlackWidow V4 Edition', N'Phiên bản phụ kiện đồng bộ setup, chất liệu cao cấp và phong cách gaming nổi bật.', @BrandRazer, @CatMousepad, 3590000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'razer-blackwidow-v4.png', N'Available', GETDATE()),

	(N'Tai nghe Sony WH-1000XM5', N'Chống ồn hàng đầu phân khúc, âm thanh chi tiết và đeo êm cho hành trình dài.', @BrandSony, @CatHeadset, 8990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'sony-wh-1000xm5.png', N'Available', GETDATE()),

	(N'Laptop ASUS ROG Zephyrus G14 (Bản màu đen)', N'Phiên bản màu đen huyền bí, giữ trọn hiệu năng gaming trong thân máy gọn nhẹ.', @BrandAsus, @CatLaptop, 43990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'asus-rog-zephyrus-g14-2.png', N'Available', GETDATE()),
	(N'Laptop Dell Alienware M16 (Bản nâng cấp RAM)', N'Bản nâng cấp RAM cho trải nghiệm đa nhiệm mượt mà hơn khi chơi game và streaming.', @BrandDell, @CatLaptop, 58990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-alienware-m16-2.png', N'Available', GETDATE()),
	(N'Laptop HP Envy x360 (Bản cảm ứng)', N'Phiên bản cảm ứng mượt mà, linh hoạt cho ghi chú, thuyết trình và sáng tạo nội dung.', @BrandHP, @CatLaptop, 28990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'hp-envy-x360-2.png', N'Available', GETDATE()),
	(N'Chuột Logitech MX Master 3S (Graphite)', N'Màu Graphite hiện đại, trải nghiệm điều khiển chính xác cho dân văn phòng chuyên sâu.', @BrandLogitech, @CatMouse, 2690000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'logitech-mx-master-3s-2.png', N'Available', GETDATE()),
	(N'Laptop Razer Blade 14 (Bản Mercury)', N'Thiết kế Mercury tinh tế, hiệu suất mạnh mẽ cho cả gaming và công việc sáng tạo.', @BrandRazer, @CatLaptop, 50990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'razer-blade-14-2.png', N'Available', GETDATE()),
	(N'Laptop Dell XPS 13 (Bản màn hình OLED)', N'Màn hình OLED sống động, hiển thị đẹp cho nhu cầu văn phòng và giải trí cao cấp.', @BrandDell, @CatLaptop, 38990000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-xps-13-2.png', N'Available', GETDATE()),
	(N'Balo Dell Premier (Bản chống nước)', N'Balo chống nước và chống sốc, bảo vệ thiết bị an toàn trong mọi điều kiện di chuyển.', @BrandDell, @CatBag, 1490000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'dell-premier-bag-2.png', N'Available', GETDATE()),
	(N'Tai nghe Sony WH-1000XM5 (Silver)', N'Phiên bản màu bạc thanh lịch, chống ồn mạnh mẽ cho làm việc tập trung và giải trí.', @BrandSony, @CatHeadset, 9190000, ABS(CHECKSUM(NEWID())) % 46 + 5, N'sony-wh-1000xm5-2.png', N'Available', GETDATE());

	/* =========================
	   PRODUCT DETAILS
	   ========================= */
	INSERT INTO [dbo].[ProductDetails]
	(
		[ProductID], [CPU], [RAM], [GPU], [Display], [Storage], [Battery], [Weight], [OS], [Extra]
	)
	SELECT
		p.[ProductID],
		CASE WHEN c.[Slug] = N'laptop' THEN N'Intel Core i7 / Apple M3 (tuỳ phiên bản)' ELSE N'N/A' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'16GB' ELSE N'N/A' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'RTX / Integrated (tuỳ phiên bản)' ELSE N'N/A' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'14-16 inch, độ phân giải cao' ELSE N'N/A' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'512GB SSD' ELSE N'N/A' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'Pin dung lượng lớn, sạc nhanh' ELSE N'N/A' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'1.3kg - 2.4kg' ELSE N'Nhẹ gọn' END,
		CASE WHEN c.[Slug] = N'laptop' THEN N'Windows 11 / macOS' ELSE N'N/A' END,
		N'Sản phẩm mẫu seed từ danh sách ảnh thực tế trong thư mục wwwroot/img.'
	FROM [dbo].[Products] p
	INNER JOIN [dbo].[Categories] c ON c.[CategoryId] = p.[CategoryID];

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION;
	THROW;
END CATCH;
GO
