
# TechMart — C# və OOP Layihəsi

TechMart C# və .NET istifadə edilərək hazırlanmış konsol tətbiqidir. Layihə Software Village Backend Development təcrübə proqramı çərçivəsində hazırlanıb.

Layihənin məqsədi məhsulların idarə edilməsi, stok əməliyyatlarının həyata keçirilməsi və obyekt yönümlü proqramlaşdırma (OOP) prinsiplərinin praktik tətbiqidir.

Layihə üç mərhələdən ibarətdir:

- BE-CS-001: C# əsasları, OOP prinsipləri və ilk sinif
- BE-CS-002: Kolleksiyalar, axın idarəetməsi və stok sistemi
- BE-CS-003: Varislik, abstraksiya və polimorfizm

---

# BE-CS-001: C# Əsasları və OOP Prinsipləri

## Hissə 1: C# və .NET

### 1. C# nədir və .NET platforması ilə nə əlaqəsi var?

C# Microsoft tərəfindən yaradılmış proqramlaşdırma dilidir. Backend, veb, desktop və digər tətbiqlərin hazırlanmasında istifadə olunur.

.NET isə proqramların yaradılması və işlədilməsi üçün platformadır. C# proqramlaşdırma dili, .NET isə həmin dildə yazılmış proqramları inkişaf etdirmək və işlətmək üçün istifadə olunan platformadır.

### 2. Konsol tətbiqi nədir? Kompilyasiya və icra prosesi necə işləyir?

Konsol tətbiqi istifadəçi ilə mətn vasitəsilə əlaqə quran proqramdır.

C# proqramı yazıldıqdan sonra kompilyator mənbə kodunu Intermediate Language (IL) adlı aralıq koda çevirir.

Proqram işə salınanda .NET Runtime onun icrasını təmin edir. JIT kompilyatoru IL kodunu maşın koduna çevirir və prosessor həmin kodu icra edir.

### 3. Hansı proqramlaşdırma alətindən istifadə etdim və niyə?

Layihəni Visual Studio Code (VS Code) vasitəsilə hazırladım.

VS Code-u seçməyimin əsas səbəbləri:

- Pulsuz olması
- macOS əməliyyat sistemi ilə uyğunluğu
- C# üçün extension dəstəyi
- Terminaldan istifadə imkanları
- Git və GitHub ilə işləməyin rahatlığı

---

## Hissə 2: Tip Sistemi

### 1. Value Type və Reference Type arasındakı fərq

C# dilində məlumat tipləri əsasən dəyər tiplərinə (Value Types) və istinad tiplərinə (Reference Types) bölünür.

Value Type nümunələri:

- int
- decimal
- double
- bool
- char

Reference Type nümunələri:

- string
- class
- array
- List

Value Type dəyişənləri mənimsədildikdə dəyərin surəti köçürülür.

Məsələn:

```csharp
int a = 30;
int b = a;
b = 50;
```

Bu halda `a` dəyişəni yenə 30 olacaq.

Reference Type dəyişənləri isə eyni obyektə istinad edə bilər.

Məsələn, bir məhsul obyektini başqa dəyişənə mənimsətsək, yeni obyekt yaranmır. Hər iki dəyişən eyni obyektə istinad edir.

String istinad tipi olsa da, immutable xüsusiyyətinə malikdir. Yəni yaradılmış string obyektinin məzmunu dəyişdirilmir.

### 2. Pul məbləğləri üçün decimal, yoxsa double?

Pul məbləğlərini saxlamaq üçün `decimal` istifadə etmək daha düzgündür.

Çünki `double` bəzi onluq ədədləri tam dəqiqliklə təmsil edə bilmir və hesablamalarda kiçik yuvarlaqlaşdırma xətaları yarana bilər.

`decimal` isə onluq ədədlərlə hesablamalar üçün daha uyğundur.

TechMart layihəsində məhsulların qiymətlərini `decimal` tipində saxladım.

### 3. Null nədir və niyə problem yarada bilər?

`null` dəyişənin heç bir obyektə istinad etmədiyini bildirir.

Null nə 0, nə də boş mətn deməkdir.

Məsələn, məhsulun adı null olarsa və onun uzunluğunu yoxlamağa çalışsaq, `NullReferenceException` yarana bilər.

Buna görə istifadəçi tərəfindən daxil edilən məlumatların yoxlanılması vacibdir.

---

## Hissə 3: OOP-nin Dörd Əsas Prinsipi

### 1. Encapsulation

Encapsulation obyektin məlumatlarını qorumaq və onlara girişi nəzarətdə saxlamaq prinsipidir.

Məsələn, TechMart layihəsində məhsulun qiymətinin mənfi olmasına icazə verilmir.

Bu məqsədlə property-lər və validation istifadə olunur.

### 2. Abstraction

Abstraction proqramın daxili mürəkkəbliyini gizlədərək yalnız lazım olan funksiyaları göstərməkdir.

Məsələn, istifadəçi məhsulun stokunu azaltmaq istədikdə stokun necə yoxlanıldığını bilmədən uyğun funksiyanı çağırır.

### 3. Inheritance

Inheritance bir sinfin başqa sinifdən xüsusiyyətləri və metodları miras almasıdır.

Məsələn, ElectronicProduct sinfi Product sinfindən miras alır.

Beləliklə, elektronika məhsulları Name, SKU, Price və StockQuantity kimi ümumi xüsusiyyətlərdən istifadə edə bilir.

### 4. Polymorphism

Polymorphism eyni metodun müxtəlif obyektlərdə fərqli davranış göstərməsidir.

Məsələn, GetDiscountPercentage() metodu:

- Elektronika məhsullarında zəmanət müddətinə
- Ərzaq məhsullarında son istifadə tarixinə
- Geyim məhsullarında sabit endirim qaydasına

əsasən işləyir.

---

## Hissə 4: Sinif Anlayışları

### 1. Class və Object arasındakı fərq

Class obyekt yaratmaq üçün istifadə olunan şablondur.

Object isə həmin sinifdən yaradılmış konkret nümunədir.

Məsələn, ElectronicProduct bir sinifdir, iPhone 16 isə həmin sinifdən yaradılan obyekt ola bilər.

### 2. Field və Property arasındakı fərq

Field sinfin daxilində məlumat saxlayan dəyişəndir.

Property isə həmin məlumatı oxumaq və dəyişmək üçün istifadə olunan üzvdür.

Field-lərə birbaşa giriş vermək həmişə yaxşı deyil. Çünki məlumatlar yoxlanılmadan dəyişdirilə bilər.

Property vasitəsilə validation tətbiq etmək mümkündür.

### 3. Access Modifiers

C# dilində əsas giriş dəyişdiriciləri:

- public: Üzvə əlçatan olduğu yerlərdən müraciət etmək mümkündür.
- private: Üzvə yalnız elan edildiyi tip daxilində müraciət etmək mümkündür.
- protected: Üzvə həmin sinifdən və ondan miras alan siniflərdən müraciət etmək mümkündür.
- internal: Üzvə eyni assembly daxilindən müraciət etmək mümkündür.

### 4. Constructor və this açar sözü

Constructor obyekt yaradılarkən onun ilkin vəziyyətini təyin etmək üçün çağırılan xüsusi üzvdür.

Məsələn, məhsul yaradılarkən adı, qiyməti və stok miqdarı constructor vasitəsilə verilə bilər.

`this` açar sözü hazırkı obyektə müraciət etmək üçün istifadə olunur.

Məsələn:

```csharp
this.Name = name;
```

### 5. Static üzvlər

Static üzvlər sinfin özünə aid olur.

Adi üzvlər isə hər obyektə ayrıca aid olur.

TechMart layihəsində məhsullara avtomatik ID vermək üçün static sayğacdan istifadə etdim.

### 6. ToString() metodunu override etmək

ToString() obyektin mətn şəklində təqdim olunması üçün istifadə edilən metoddur.

Override vasitəsilə onun standart davranışını dəyişmək mümkündür.

TechMart layihəsində ToString() metodundan məhsul məlumatlarının konsolda göstərilməsi üçün istifadə etdim.

---

## BE-CS-001: Praktiki Hissə

İlk mərhələdə Product sinfi yaradaraq məhsulun aşağıdakı məlumatlarını saxladım:

- Id
- Name
- SKU
- Price
- StockQuantity

Məhsulun adı, qiyməti və stok miqdarı üçün validation qaydaları tətbiq etdim.

Məsələn:

- Məhsulun adı boş ola bilməz.
- Məhsulun adı ən azı iki simvoldan ibarət olmalıdır.
- Qiymət sıfırdan böyük olmalıdır.
- Stok miqdarı mənfi ola bilməz.

Yanlış məlumat daxil edildikdə exception yaranır.

### İlk mərhələnin testləri

Test 1: Mənfi qiymət

Qiyməti -500 olan məhsul yaratmağa çalışdım.

Proqram ArgumentOutOfRangeException yaratdı.

Test 2: Boş məhsul adı

Boş adlı məhsul yaratmağa çalışdım.

Proqram ArgumentException yaratdı.

Hər iki halda exception-lar try-catch vasitəsilə idarə olundu.

Qeyd: Layihənin sonrakı mərhələsində Product sinfi abstract edildi və məhsullar konkret törəmə siniflər vasitəsilə yaradıldı.

---

# BE-CS-002: Kolleksiyalar və Stok İdarəetməsi

## Hissə 1: Nəzəri Araşdırma

### 1. Array, List, Dictionary və HashSet

Array eyni tipli elementləri saxlayan və uzunluğu sabit olan kolleksiyadır.

List<T> ölçüsü dəyişə bilən kolleksiyadır. Yeni element əlavə etmək və mövcud elementi silmək mümkündür.

Dictionary<TKey, TValue> məlumatları açar və dəyər şəklində saxlayır. Hər açar unikal olmalıdır.

HashSet<T> təkrarlanmayan elementləri saxlamaq üçün istifadə olunur.

TechMart layihəsində məhsullar List<Product> kolleksiyasında saxlanılır.

SKU ilə məhsul axtarışını sürətləndirmək üçün Dictionary istifadə olunur.

### 2. Generic nədir?

Generic siniflərin və metodların müxtəlif məlumat tipləri ilə təhlükəsiz şəkildə işləməsinə imkan verir.

List<T> ifadəsində T tip parametridir.

Məsələn:

```csharp
List<int> numbers = new List<int>();
List<string> names = new List<string>();
List<Product> products = new List<Product>();
```

List<Product> daxilində Product və ondan miras alan siniflərin obyektlərini saxlamaq mümkündür.

### 3. for, foreach və while dövrləri

for dövrü təkrarların sayını bildiyimizdə və ya indekslə işlədikdə faydalıdır.

foreach kolleksiyadakı elementləri bir-bir oxumaq üçün istifadə olunur.

while isə müəyyən şərt doğru olduğu müddətdə kodu təkrar icra edir.

TechMart layihəsində:

- foreach məhsulları göstərmək üçün istifadə olunur.
- while konsol menyusunun davamlı işləməsinə imkan verir.

### 4. if/else və switch arasındakı fərq

if/else müxtəlif məntiqi şərtləri yoxlamaq üçün istifadə olunur.

switch isə bir ifadənin müxtəlif dəyərlərinə uyğun əməliyyat seçmək üçün istifadə edilir.

TechMart layihəsində switch menyu seçimlərini idarə etmək üçün istifadə olunur.

if/else isə stok və digər şərtlərin yoxlanılması üçün istifadə edilə bilər.

### 5. int.Parse və int.TryParse arasındakı fərq

int.Parse() mətni tam ədədə çevirir.

Əgər daxil edilən məlumat düzgün deyilsə, FormatException yarana bilər.

int.TryParse() isə çevirməyə çalışır və nəticə olaraq true və ya false qaytarır.

Yanlış məlumat daxil edildikdə proqramın dayanmasının qarşısını almaq üçün TryParse istifadə etmək daha məqsədəuyğundur.

TechMart layihəsində istifadəçi məlumatlarının yoxlanılması üçün TryParse metodlarından istifadə etdim.

### 6. String metodları

Trim() mətnin əvvəlindəki və sonundakı artıq boşluqları silir.

ToLower() hərfləri kiçik formaya çevirir.

Contains() bir mətnin daxilində başqa mətnin olub-olmadığını yoxlayır.

Equals() iki mətnin bərabər olub-olmadığını yoxlayır.

StringComparison.OrdinalIgnoreCase böyük və kiçik hərfləri fərqləndirmədən müqayisə aparmağa imkan verir.

TechMart layihəsində məhsulların ad və SKU üzrə axtarışında bu yanaşmalardan istifadə etdim.

---

## BE-CS-002: Praktiki Hissə

Bu mərhələdə Inventory və ConsoleMenu siniflərini yaratdım.

### Inventory sinfi

Inventory sinfi məhsulların saxlanılması və stok əməliyyatlarının idarə edilməsi üçün istifadə olunur.

Əsas funksiyalar:

- AddProduct(): Yeni məhsul əlavə edir.
- GetProductById(): Məhsulu ID ilə tapır.
- GetProductBySku(): Məhsulu SKU ilə tapır.
- SearchByName(): Məhsulu adına görə axtarır.
- IncreaseStock(): Stok miqdarını artırır.
- DecreaseStock(): Stok miqdarını azaldır.
- GetLowStockProducts(): Az stoklu məhsulları göstərir.
- RemoveProduct(): Məhsulu silir.
- GetAllProducts(): Bütün məhsulları qaytarır.

Məhsulların təkrarlanmaması üçün SKU unikallığı yoxlanılır.

### ConsoleMenu sinfi

ConsoleMenu istifadəçinin proqramla əlaqə qurmasını təmin edir.

Əsas menyu seçimləri:

1. Show all products
2. Add product
3. Search product
4. Increase stock
5. Decrease stock
6. Show low-stock products
0. Exit

İstifadəçi bu menyu vasitəsilə məhsulları idarə edə bilir.

---

## BE-CS-002: Test Nəticələri

Bu mərhələdə 15 test ssenarisi yoxlanılmışdır.

| № | Test ssenarisi | Nəticə |
|---|---|---|
| 1 | Bütün məhsulların göstərilməsi | Uğurlu |
| 2 | Yeni məhsul əlavə edilməsi | Uğurlu |
| 3 | Təkrarlanan SKU | Uğurlu |
| 4 | Mənfi qiymət | Uğurlu |
| 5 | Mənfi stok | Uğurlu |
| 6 | ID ilə axtarış | Uğurlu |
| 7 | Kiçik hərflərlə SKU axtarışı | Uğurlu |
| 8 | Adın bir hissəsi ilə axtarış | Uğurlu |
| 9 | Mövcud olmayan ID | Uğurlu |
| 10 | Stokun artırılması | Uğurlu |
| 11 | Stokun azaldılması | Uğurlu |
| 12 | Stokdan artıq məhsul çıxarılması | Uğurlu |
| 13 | Az stoklu məhsullar | Uğurlu |
| 14 | Yanlış menyu seçimi | Uğurlu |
| 15 | Məhsulun silinməsi | Uğurlu |

Ümumi test sayı: 15

Uğurlu testlər: 15

Uğursuz testlər: 0

Bu testlər BE-CS-002 mərhələsində aparılmışdır.

---

# BE-CS-003: Varislik, Abstraksiya və Polimorfizm

## Hissə 1: Nəzəri Araşdırma

### 1. Varislik (Inheritance), is-a və base

Inheritance bir sinfin başqa sinifdən xüsusiyyətləri və metodları miras almasıdır.

Əsas sinif base class, ondan miras alan sinif isə derived class adlanır.

"is-a" münasibəti bir obyektin başqa bir obyekt növünə aid olduğunu bildirir.

Məsələn, ElectronicProduct is a Product. Yəni elektronika məhsulu da məhsuldur.

base açar sözü əsas sinfin constructor-una və ya əlçatan üzvlərinə müraciət etmək üçün istifadə olunur.

Məsələn:

```csharp
public ElectronicProduct(
    string name,
    string sku,
    decimal price,
    int stockQuantity,
    int warrantyMonths
) : base(name, sku, price, stockQuantity)
{
    WarrantyMonths = warrantyMonths;
}
```

Burada base vasitəsilə Product sinfinin constructor-u çağırılır.

### 2. Abstract class nədir?

Abstract class digər siniflər üçün ümumi struktur yaradan sinifdir.

Abstract sinifdən birbaşa obyekt yaratmaq mümkün deyil.

Məsələn:

```csharp
public abstract class Product
{
    public abstract string GetCategory();
}
```

Product sinfi abstract olduğu üçün aşağıdakı kod düzgün deyil:

```csharp
// Product product = new Product();
```

Bunun əvəzinə ElectronicProduct, FoodProduct və ClothingProduct kimi konkret siniflərdən obyekt yaradılır.

Abstract sinif həm adi, həm virtual, həm də abstract metodlara sahib ola bilər.

### 3. Abstract, virtual və override

Abstract metodun gövdəsi olmur.

Konkret törəmə sinif həmin metodu həyata keçirməlidir.

Virtual metodun isə əsas sinifdə hazır gövdəsi olur.

Törəmə sinif istəsə həmin metodu override edə bilər.

Override əsas sinifdən miras alınmış virtual və ya abstract metodun davranışını dəyişmək üçün istifadə olunur.

Məsələn:

```csharp
public virtual decimal GetDiscountPercentage()
{
    return 0m;
}
```

ClothingProduct sinfində:

```csharp
public override decimal GetDiscountPercentage()
{
    return 30m;
}
```

### 4. Polimorfizm və List<Product>

Polimorfizm eyni metodun müxtəlif obyektlərdə fərqli işləməsinə imkan verir.

ElectronicProduct, FoodProduct və ClothingProduct siniflərinin hamısı Product sinfindən miras alır.

Buna görə həmin obyektləri List<Product> daxilində saxlamaq mümkündür.

Məsələn:

```csharp
List<Product> products = new List<Product>();

products.Add(
    new ElectronicProduct("Phone", "PH001", 1000m, 5, 12)
);

products.Add(
    new ClothingProduct("T-Shirt", "TS001", 40m, 10, "M", "Black")
);
```

Məhsulların GetDescription() və GetDiscountPercentage() metodları obyektin real tipinə uyğun işləyir.

Bu səbəbdən Inventory sinfində hər məhsul növü üçün ayrıca if-else yazmağa ehtiyac yoxdur.

### 5. is və as açar sözləri

is açar sözü obyektin müəyyən tipə uyğun olub-olmadığını yoxlayır.

Məsələn:

```csharp
if (product is ElectronicProduct)
{
    Console.WriteLine("Electronic product");
}
```

as açar sözü obyekti uyğun istinad tipinə çevirməyə çalışır.

Əgər çevirmə mümkün deyilsə, null qaytarır.

Məsələn:

```csharp
ElectronicProduct? electronic = product as ElectronicProduct;
```

Bu açar sözlər konkret tipə məxsus xüsusiyyətlərə müraciət etmək lazım olduqda faydalıdır.

Lakin TechMart layihəsində əsas endirim və satış məntiqi üçün polimorfizmdən istifadə edilir.

### 6. sealed və protected

sealed açar sözü sinifdən miras alınmasının qarşısını alır.

Məsələn:

```csharp
public sealed class ExampleProduct
{
}
```

Bu sinifdən yeni törəmə sinif yaratmaq mümkün deyil.

protected açar sözü üzvə əsas sinifdən və ondan miras alan siniflərdən müraciət etməyə imkan verir.

Məsələn, Product sinfinin constructor-u protected ola bilər.

### 7. Overloading və Overriding

Overloading eyni adlı metodun fərqli parametrlərlə bir neçə variantının yaradılmasıdır.

Məsələn:

```csharp
void FindProduct(int id)
{
}

void FindProduct(string sku)
{
}
```

Overriding isə əsas sinifdən miras alınmış virtual və ya abstract metodun törəmə sinifdə yenidən həyata keçirilməsidir.

Məsələn, ClothingProduct sinfi GetDiscountPercentage() metodunu override edir.

Əsas fərq:

- Overloading metodun parametr variantlarını dəyişir.
- Overriding miras alınmış metodun davranışını dəyişir.

### 8. Varisliyin mənfi tərəfləri

Varislik kod təkrarını azaltmağa kömək etsə də, bəzi mənfi tərəfləri var.

Əsas sinifdə edilən dəyişikliklər törəmə siniflərə təsir göstərə bilər.

Dərin varislik zəncirləri kodun başa düşülməsini və test edilməsini çətinləşdirə bilər.

Məsələn:

Product → ElectronicProduct → MobileDevice → Smartphone → AndroidPhone

Belə uzun zəncirlərdə metodların hansı sinifdən gəldiyini müəyyən etmək çətin ola bilər.

Buna görə varislikdən yalnız siniflər arasında həqiqi is-a münasibəti olduqda istifadə etmək məqsədəuyğundur.

Bəzi hallarda composition daha uyğun həll ola bilər.

---

## Hissə 2: Praktiki Tətbiq

### 1. Product sinfinin abstract edilməsi

Bu mərhələdə Product sinfini abstract sinfə çevirdim.

Bütün məhsullar üçün ortaq xüsusiyyətlər burada saxlanılır:

- Id
- Name
- SKU
- Price
- StockQuantity

GetCategory() abstract metoddur.

GetDiscountPercentage() virtual metoddur və standart olaraq 0 qaytarır.

FinalPrice məhsulun endirimdən sonrakı qiymətini hesablayır.

Hesablama qaydası:

FinalPrice = Price × (1 - Discount / 100)

GetDescription() məhsul məlumatlarını mətn şəklində qaytarır.

CanBeSold() metodu məhsulun satıla bilib-bilmədiyini müəyyən edir.

### 2. ElectronicProduct sinfi

ElectronicProduct elektronika məhsullarını təmsil edir.

Bu sinfə WarrantyMonths property-si əlavə edildi.

Endirim qaydaları:

- WarrantyMonths 24-dən böyükdürsə: 0%
- WarrantyMonths 24 və ya daha azdırsa: 5%

GetCategory() metodu Electronics qaytarır.

GetDescription() metodu zəmanət müddətini də göstərir.

### 3. FoodProduct sinfi

FoodProduct ərzaq məhsullarını təmsil edir.

Bu sinfə ExpiryDate property-si əlavə edildi.

Endirim qaydaları:

- Son istifadə tarixinə 0–3 gün qalıbsa: 50%
- Son istifadə tarixinə 3 gündən çox qalıbsa: 0%
- Son istifadə tarixi keçibsə: məhsul satıla bilməz

IsExpired() metodu məhsulun vaxtının keçib-keçmədiyini yoxlayır.

CanBeSold() metodu override edilərək vaxtı keçmiş məhsulların satışına icazə verilmir.

### 4. ClothingProduct sinfi

ClothingProduct geyim məhsullarını təmsil edir.

Bu sinifdə əlavə xüsusiyyətlər:

- Size
- Color

Bütün geyim məhsullarına 30% endirim tətbiq edilir.

GetCategory() metodu Clothing qaytarır.

GetDescription() metodu ölçü və rəng məlumatlarını da göstərir.

---

## Hissə 3: Inventory və Polimorfizm

Inventory sinfində məhsullar List<Product> kolleksiyasında saxlanılır.

Bütün törəmə siniflər Product tipinə uyğun olduğu üçün eyni kolleksiyaya əlavə edilə bilir.

Məhsullar göstərilərkən hər obyektin öz GetDescription() metodu işləyir.

Stokun azaldılması zamanı CanBeSold() metodu çağırılır.

Əgər məhsulun satılmasına icazə verilmirsə, InvalidOperationException yaranır və stok azaldılmır.

Bu yanaşma sayəsində Inventory sinfində hər məhsul növü üçün ayrıca yoxlama yazmağa ehtiyac yoxdur.

---

## Hissə 4: ConsoleMenu Yenilikləri

Yeni məhsul əlavə edərkən istifadəçi əvvəlcə kateqoriyanı seçir.

Kateqoriyalar:

1. Electronics
2. Food
3. Clothing

Bundan sonra ümumi məlumatlar daxil edilir:

- Name
- SKU
- Price
- StockQuantity

Kateqoriyaya uyğun əlavə məlumatlar tələb olunur.

Electronics üçün WarrantyMonths daxil edilir.

Food üçün ExpiryDate daxil edilir.

Clothing üçün Size və Color daxil edilir.

Tarix formatını yoxlamaq üçün DateTime.TryParseExact() istifadə olunur.

---

## Hissə 5: BE-CS-003 Test Nəticələri

### Test 1: Elektronika endirimi

iPhone 16:

- Price: 1800 AZN
- Warranty: 12 months
- Discount: 5%
- Final Price: 1710 AZN

MacBook Air:

- Price: 2500 AZN
- Warranty: 36 months
- Discount: 0%
- Final Price: 2500 AZN

Nəticə: Endirimlər düzgün hesablandı.

### Test 2: Ərzaq endirimi

Milk:

- Price: 4 AZN
- Expiry: 2 gün sonra
- Discount: 50%
- Final Price: 2 AZN

Cheese:

- Price: 8 AZN
- Expiry: 7 gün sonra
- Discount: 0%
- Final Price: 8 AZN

Nəticə: Son istifadə tarixinə əsaslanan endirimlər düzgün hesablandı.

### Test 3: Geyim endirimi

T-Shirt:

- Price: 40 AZN
- Discount: 30%
- Final Price: 28 AZN

Jeans:

- Price: 80 AZN
- Discount: 30%
- Final Price: 56 AZN

Nəticə: Geyim məhsullarına 30% endirim tətbiq edildi.

### Test 4: Vaxtı keçmiş məhsulun satışı

Yogurt məhsulunun son istifadə tarixi keçmişdi.

Məhsuldan 2 ədəd satmağa çalışdım.

Proqram aşağıdakı mesajı göstərdi:

```text
Error: This product cannot be sold because it has expired.
```

Əməliyyat rədd edildi və məhsulun stoku 10 olaraq qaldı.

Nəticə: Vaxtı keçmiş ərzaq məhsulunun satışı bloklandı.

### Test 5: Yeni elektronika məhsulunun əlavə edilməsi

Sony Headphones adlı məhsul əlavə etdim.

- Price: 200 AZN
- Warranty: 12 months
- Discount: 5%
- Final Price: 190 AZN
- Stock: 5

Nəticə: Yeni məhsul uğurla əlavə edildi.

---

## Hissə 6: Yeni Məhsul Növünün Əlavə Edilməsi

### TechMart sabah kitab satmağa başlasa, hansı fayllar dəyişməlidir?

Əgər TechMart gələcəkdə kitab satmağa başlasa, yeni BookProduct sinfi yaradılmalıdır.

Bu sinif Product sinfindən miras alacaq.

Kitaba məxsus əlavə məlumatlar:

- Author
- ISBN

BookProduct sinfində GetCategory() və lazım olan digər metodlar override ediləcək.

İstifadəçinin kitab əlavə edə bilməsi üçün ConsoleMenu.cs faylında yeni kateqoriya seçimi yaradılmalıdır.

Program.cs faylına isə istəyə uyğun nümunə kitablar əlavə edilə bilər.

### Hansı fayllar dəyişməməlidir?

Inventory.cs faylını dəyişməyə ehtiyac yoxdur.

Çünki Inventory List<Product> ilə işləyir və bütün törəmə sinifləri qəbul edə bilir.

Product.cs faylında da dəyişiklik etməyə ehtiyac yoxdur, əgər mövcud ümumi xüsusiyyətlər yeni məhsul növü üçün kifayətdirsə.

Bu, polimorfizmin əsas üstünlüklərindən biridir.

---

# Layihənin İşə Salınması

Layihəni işlətmək üçün .NET SDK quraşdırılmalıdır.

Terminalda layihənin yerləşdiyi qovluğa keçmək lazımdır.

Sonra aşağıdakı əmrlər icra olunur:

```bash
dotnet build
dotnet run
```

dotnet build layihəni kompilyasiya edir.

dotnet run isə konsol tətbiqini işə salır.

---

# Layihədə İstifadə Olunan Texnologiyalar

- C#
- .NET 10
- Visual Studio Code
- Git
- GitHub
- macOS

---

# Ümumi Nəticə

TechMart layihəsi vasitəsilə C# proqramlaşdırma dilinin əsas anlayışlarını və OOP prinsiplərini praktikada tətbiq etdim.

İlk mərhələdə siniflər, obyektlər, property-lər, constructor və exception handling ilə işlədim.

İkinci mərhələdə kolleksiyalar, məhsul axtarışı, stok əməliyyatları və konsol menyusu yaratdım.

Üçüncü mərhələdə isə inheritance, abstraction və polymorphism prinsiplərindən istifadə edərək müxtəlif məhsul növlərini əlavə etdim.

Bu layihə mənə C# dilində kodu daha düzgün strukturlaşdırmağı, təkrarlanan kodu azaltmağı və gələcəkdə genişləndirilə bilən tətbiqlər hazırlamağın əsaslarını öyrətdi.
