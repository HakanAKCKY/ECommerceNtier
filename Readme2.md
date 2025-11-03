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
			- Configuration: Entity'ler içerisinde bulunan özellikleri özelleþtirmek için BaseConfiguration tanýmlandý ve bütün entityler bu class'dan miras alýnarak ortak özellikleri yapýlandýýrýldý.
			- Repositories: Repository pattern oluþturuldu. Yani servisler bu pattern içinde tanýmlý olan metotlara client taraftan gelen istekleri göndermek ile sorumlu olacak.


			
		- BLL: Business Logic Layer, Ýþ mantýðý katmaný olarak tanýmlanan bu alan sunum katmaný ile DAL katmaný arasýnda veri alýþveriþi ile sorumlu olacaktýr. Bu sebepten dolayý aþaðýdaki nesneleri barýndýrýr

			- Services: 
			 - ICategoryService: Bu interface MVC'de tanýmlý olan program.cs içerisinde bulunan BaseRepository baz larak içerisinde tanýmlý olan metotlara istekleri servis etmek ile sorumlu interface. 
			    - CategoryService: ICategoryService'den türetilen somut servis.
			 Not: yukarýda tanýmlý olan servisler incelendiðinde içerisinde baðlý bulunan metotlar aslýnda her bir entity için gerçekleþtirelecek eylemelri temsil ettiklerini görebilmekteyiz. Bu yüzden sistemi daha generic bir yapý haline getirmek için aþaðýdaki alternatif servisler oluþturuldu.
		    - IServiceManager: Bu interface'in görevi aslýnda DAL katmaný içerisinde bulunan BaseRepository ile doðrudan iletiþim kurmaktýr. Çünkü bütün entitylere madem ki ayný eylemler (metot)i göndereceðiz o halde bu eylemleri de tek bir çatý altýna alabilmek için tanýmlandý.
			- ServiceManager: IServiceManager'ýn somut nesnesi olarak kullanýlýyor.,

			 Not: Amacýmýz özü BaseEntity olan varlýklara ait soyut metotlarý tek bir yapý altýnda toplamaktýr.

		- UI: 