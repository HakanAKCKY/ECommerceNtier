# ECommerce NTier Mimari

Northwind veritabanýný model olarak kullanarak bir eticaret projesi oluþturulmasý hedeflenmektedir. Bu hedef doðrultusunda Ntier katmaný mimari kullanýlacaktýr. Katmanlar aþaðýda listelenmiþtir:

	- ECommerceNtier
		- MODEL: Projede kullanýlacak olan varlýklarýmýzý (entity) temsil eden katmandýr. Ýçerisinde soyut ya da somut entityleri doðrudan barýndýrýr. Amacý ise ilerleyen zamanlarda farklý bir model kullanýlmak istendiðinde moduler olarak ve herhangi bir sýkýntý çýkarmadan deðiþikliði gerçekleþtirebilmesidir.
			- Entities: veritabanýnda tablo haline gelecek varlýklar
				- IEntity<T>: Baseentity'e öncülük eder.
				-BaseEntity: Entity'lere öncülük eder.
					- Category
					- Product
					- Supplier
			
		- DAL :
			- Kütüphaneler:
				- Microsoft.EntityFrameworkCore.SqlServer
				- Microsoft.EntityFrameworkCore.Tools
				- Microsoft.AspNetCore.Identity.EntityFrameworkCore

			- Context: Veritbaný nesnelerini bünyesinde barýndýrarak dýþarýdan iletmiþ olduðumuz veritabaný yönetim sistemine doðrudan dahil eder.
			- AppUsers: IdentityUser özelleþtirmeleri için kullanýcýlara dair custom nesneleri barýndýrýr.
			- Migrations: varlýklarýn veritabanýna nasýl taþýnmasý gerekliliðini tanýmlayan nesneleri barýndrýr.


			
		- BLL:
		- UI: 