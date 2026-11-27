
# TechMart — C# və OOP Layihəsi

TechMart C# və .NET istifadə edilərək hazırlanmış konsol tətbiqidir. Layihə Software Village Backend Development təcrübə proqramı çərçivəsində hazırlanıb.

Layihənin məqsədi məhsulların idarə edilməsi, stok əməliyyatlarının həyata keçirilməsi və obyekt yönümlü proqramlaşdırma (OOP) prinsiplərinin praktik tətbiqidir.

Layihə dörd mərhələdən ibarətdir:

- BE-CS-001: C# əsasları, OOP prinsipləri və ilk sinif
- BE-CS-002: Kolleksiyalar, axın idarəetməsi və stok sistemi
- BE-CS-003: Varislik, abstraksiya və polimorfizm
- BE-CS-004: İnterfeyslər, kompozisiya və generiklər — Sifariş və ödəniş sistemi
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

Dördüncü mərhələdə isə interfeyslər, kompozisiya, generik repository və enum istifadə edərək müştəri, sifariş və ödəniş sistemini yaratdım. Müxtəlif ödəniş üsullarını tətbiq etdim və sifarişlərin həyat dövrünü idarə edən funksiyalar hazırladım.

Bu layihə mənə C# dilində kodu daha düzgün strukturlaşdırmağı, təkrarlanan kodu azaltmağı və gələcəkdə genişləndirilə bilən tətbiqlər hazırlamağın əsaslarını öyrətdi.



---

# BE-CS-004: İnterfeyslər, Kompozisiya və Generiklər — Sifariş və Ödəniş Sistemi

## Hissə 1: Nəzəri Araşdırma

### 1. İnterfeys nədir? Abstract sinifdən fərqi nədir?

İnterfeys (interface) bir sinfin hansı funksiyaları yerinə yetirməli olduğunu müəyyən edən müqavilədir. İnterfeysi implement edən konkret sinif tələb olunan üzvləri həyata keçirməlidir.

Abstract sinif isə digər siniflər üçün ümumi struktur yaradır. Abstract sinifdə ortaq xüsusiyyətlər, field-lər, constructor və metodlar saxlamaq mümkündür.

İnterfeys və abstract sinifdən birbaşa obyekt yaratmaq mümkün deyil. Bir sinif bir neçə interfeysi implement edə bilər, lakin yalnız bir əsas sinifdən varis ala bilər.

Abstract sinif əsasən "is-a" münasibətini ifadə edir. Məsələn, ElectronicProduct bir Product növüdür.

İnterfeys isə "can-do" münasibətini ifadə edə bilər. Məsələn, CardPayment ödəniş həyata keçirə bilir.

TechMart layihəsində məhsulların ortaq xüsusiyyətlərini saxlamaq üçün Product abstract sinfindən istifadə edilir. Ödəniş üsullarının ümumi funksiyalarını müəyyən etmək üçün isə IPaymentMethod interfeysi yaradılacaq.

CashPayment, CardPayment və BonusPayment sinifləri bu interfeysi implement edəcək. Hər sinif ödənişi öz qaydalarına uyğun həyata keçirəcək.


### 2. Bir sinif neçə interfeysi implement edə bilər, neçə sinifdən varis ala bilər?

C# dilində bir sinif yalnız bir əsas sinifdən varis ala bilər. C# çoxsaylı sinif varisliyini dəstəkləmir. Lakin bir sinif eyni zamanda bir neçə interfeysi implement edə bilər.

Bir sinfin həm başqa sinifdən miras alması, həm də bir neçə interfeysi implement etməsi mümkündür. Bu zaman əsas sinfin adı birinci, interfeyslərin adları isə ondan sonra yazılır.

Məsələn, ElectronicProduct sinfi Product sinfindən miras ala və əlavə interfeysləri implement edə bilər.

İnterfeyslər sinfə müxtəlif funksiyaları yerinə yetirmək imkanı verir. Bu yanaşma kodun daha çevik olmasına və siniflər arasında lazımsız asılılığın azalmasına kömək edir.

TechMart layihəsində ödəniş sinifləri IPaymentMethod interfeysini implement edəcək. Məhsul, müştəri və sifariş siniflərində isə IEntity interfeysindən istifadə olunacaq.



### 3. Kompozisiya (Composition), has-a münasibəti və varislik əvəzinə kompozisiya

Kompozisiya obyekt yönümlü proqramlaşdırmada bir sinfin öz daxilində başqa sinfin obyektlərindən istifadə etməsidir. Bu yanaşma vasitəsilə siniflər arasında əlaqə yaratmaq üçün mütləq varislikdən istifadə etməyə ehtiyac qalmır.

Has-a münasibəti bir obyektin başqa obyektə sahib olduğunu və ya onu öz daxilində saxladığını bildirir. Məsələn, TechMart layihəsində Order sinfinin daxilində Customer obyekti və OrderItem obyektlərinin siyahısı olacaq. Sifarişin müştərisi və məhsul sətirləri var.

Varislik is-a münasibətini, kompozisiya isə has-a münasibətini ifadə edir. Məsələn, ElectronicProduct bir Product növüdür, lakin Order bir Customer növü deyil. Order sadəcə Customer obyektindən istifadə edir.

Favor Composition Over Inheritance prinsipi lazımsız varislik əvəzinə kompozisiyaya üstünlük vermək deməkdir. Bu yanaşma siniflər arasında güclü asılılığı azaltmağa, kodun dəyişdirilməsini və genişləndirilməsini asanlaşdırmağa kömək edir.

TechMart layihəsində Order sinfi öz OrderItem obyektlərini saxlayaraq kompozisiya prinsipindən istifadə edəcək. Customer və Product obyektləri isə sifarişdən müstəqil olaraq mövcud ola bilər.

Kompozisiya varisliyi tamamilə əvəz etmir. Siniflər arasında həqiqi is-a münasibəti olduqda varislikdən, has-a münasibəti olduqda isə obyektlər arasında uyğun əlaqədən istifadə etmək daha məqsədəuyğundur.


### 4. Generic nədir? List<T> və where T məhdudiyyəti

Generic C# dilində eyni sinfin, metodun və ya interfeysin müxtəlif məlumat tipləri ilə işləməsinə imkan verən mexanizmdir. Generic vasitəsilə kodu bir dəfə yazıb müxtəlif məlumat tipləri üçün istifadə etmək mümkündür.

List<T> ifadəsində T tip parametridir və konkret məlumat tipinin yerini tutur. Məsələn, List<int> tam ədədləri, List<string> mətnləri, List<Product> isə məhsulları saxlamaq üçün istifadə olunur. List sinfinin daxili əməliyyatları generik tip parametrinə əsasən yazıldığı üçün hər məlumat tipi üçün ayrıca List sinfi yaratmağa ehtiyac yoxdur.

Generic-in əsas üstünlükləri kod təkrarının azalması, kodun təkrar istifadə edilməsi və tip uyğunsuzluqlarının kompilyasiya zamanı müəyyən edilməsidir.

C# dilində where T məhdudiyyəti generik tipin hansı şərtlərə uyğun olmalı olduğunu müəyyən edir. Məsələn, where T : IEntity yazıldıqda generik tip IEntity interfeysinə uyğun olmalıdır.

TechMart layihəsində Product, Customer və Order obyektlərini saxlamaq üçün generik Repository yaradılacaq. Hər obyekt növü üçün ayrıca əlavə etmə, axtarış və silmə metodları yazmaq əvəzinə ümumi IRepository<T> interfeysindən və generik Repository implementasiyasından istifadə ediləcək.

IEntity interfeysi obyektlərin Id xüsusiyyətinə sahib olmasını təmin edəcək. where T : IEntity məhdudiyyəti sayəsində Repository obyektlərin Id xüsusiyyətinə müraciət edə və onları ID vasitəsilə axtara biləcək.

Bu yanaşma kod təkrarını azaldır və layihənin gələcəkdə genişləndirilməsini asanlaşdırır.



### 5. Enum nədir və niyə sifariş statusu üçün string-dən daha yaxşıdır?

Enum (Enumeration) C# dilində əvvəlcədən müəyyən edilmiş sabit dəyərləri ifadə edən məlumat tipidir. Enum müəyyən bir anlayışın mümkün variantlarını göstərmək üçün istifadə olunur.

TechMart layihəsində sifarişlərin statusunu müəyyən etmək üçün OrderStatus adlı enum yaradılacaq. Bu enum üç dəyərdən ibarət olacaq:

- New: Yeni yaradılmış sifariş.
- Paid: Ödənişi tamamlanmış sifariş.
- Cancelled: Ləğv edilmiş sifariş.

Sifariş statusunu string kimi saxladıqda yanlış və ya mövcud olmayan statusların daxil edilməsi mümkündür. Məsələn, Paid əvəzinə Piad yazıldıqda proqram bunu adi string kimi qəbul edə bilər.

Enum istifadə etdikdə isə mövcud olmayan enum üzvünə müraciət kompilyasiya xətası yaradır. Bu yanaşma tip təhlükəsizliyini artırır, yazı səhvlərini azaldır və kodun oxunaqlılığını yaxşılaşdırır.

TechMart layihəsində yeni sifarişin ilkin statusu New olacaq. Ödəniş uğurlu olduqda status Paid olaraq dəyişəcək. Ödəniş uğursuz olduqda status New olaraq qalacaq. Ödənilmiş sifariş ləğv edildikdə isə status Cancelled olacaq.

Sifarişin statusları arasındakı keçidlər Order sinfində müəyyən edilmiş qaydalar vasitəsilə idarə olunacaq.

Bu səbəbdən sifariş statusu üçün string əvəzinə enum istifadə etmək daha məqsədəuyğundur.



### 6. Pul hesablamalarında decimal və Math.Round() niyə vacibdir?

C# dilində pul məbləğlərinin saxlanılması və hesablanması üçün decimal məlumat tipindən istifadə etmək daha məqsədəuyğundur. Çünki float və double məlumat tipləri bəzi onluq ədədləri tam dəqiqliklə saxlaya bilmir. Bu isə maliyyə hesablamalarında kiçik dəqiqlik xətalarının yaranmasına səbəb ola bilər.

Decimal onluq ədədlərlə daha dəqiq işləməyə imkan verir və maliyyə əməliyyatları üçün daha uyğundur.

Math.Round() metodu ədədləri müəyyən dəqiqliyə qədər yuvarlaqlaşdırmaq üçün istifadə olunur. Pul hesablamalarında adətən vergüldən sonra iki rəqəm saxlanılır, çünki 1 AZN 100 qəpikdən ibarətdir.

TechMart layihəsində məhsul qiymətləri, sifariş məbləğləri, bonus balansı və kart komissiyası decimal tipində saxlanılacaq.

Məsələn, sifarişin məbləği 149.99 AZN olarsa, kartla ödəniş zamanı 2% komissiya hesablanacaq.

149.99 × 0.02 = 2.9998 AZN

Math.Round() vasitəsilə komissiya 3.00 AZN olaraq yuvarlaqlaşdırılacaq. Nəticədə müştərinin ödəyəcəyi yekun məbləğ 152.99 AZN olacaq.

Yuvarlaqlaşdırma zamanı MidpointRounding.AwayFromZero qaydasından istifadə edilə bilər. Bu qayda iki mümkün dəyərin tam ortasında yerləşən ədədlərin sıfırdan uzaq istiqamətdə yuvarlaqlaşdırılmasını təmin edir.

Decimal və Math.Round() metodunun birlikdə istifadəsi maliyyə hesablamalarında dəqiqlik xətalarını azaltmağa və ödəniş məbləğlərinin düzgün hesablanmasına kömək edir.


---

## Hissə 2: Yeni Siniflərin Yaradılması

Bu mərhələdə TechMart layihəsinə müştəri, sifariş və ödəniş sistemini əlavə etdim. Əvvəlki mərhələlərdə mağazada yalnız məhsulların və stokun idarə edilməsi mümkün idi. Yeni sistem vasitəsilə müştəri qeydiyyatdan keçə, məhsul seçə, sifariş yarada və müxtəlif üsullarla ödəniş edə bilir.

### 1. Customer sinfi

Customer sinfi mağazanın müştərilərini təmsil edir.

Bu sinifdə aşağıdakı property-lər mövcuddur:

- Id: Müştərinin unikal identifikasiya nömrəsi.
- FullName: Müştərinin adı və soyadı.
- Email: Müştərinin elektron poçt ünvanı.
- BonusBalance: Müştərinin mövcud bonus balansı.

Müştəri yaradılarkən adı, email ünvanı və bonus balansı yoxlanılır. Müştərinin adı boş ola bilməz, email düzgün formatda olmalıdır və bonus balansı mənfi ola bilməz.

Müştərilərə avtomatik ID vermək üçün static sayğacdan istifadə etdim.

Customer sinfinin əsas metodları:

- AddBonus(): Müştərinin bonus balansını artırır.
- DeductBonus(): Bonus balansından müəyyən məbləği çıxır.
- ToString(): Müştərinin məlumatlarını mətn şəklində qaytarır.

DeductBonus() metodu balansın kifayət edib-etmədiyini yoxlayır. Balans kifayət etmədikdə əməliyyat həyata keçirilmir və false qaytarılır.

### 2. OrderItem sinfi

OrderItem sinfi sifariş daxilindəki bir məhsul sətrini təmsil edir.

Bu sinifdə aşağıdakı property-lər mövcuddur:

- Product: Sifarişə əlavə edilmiş məhsul.
- Quantity: Məhsulun sifariş edilən miqdarı.
- UnitPrice: Məhsulun sifarişə əlavə edildiyi andakı vahid qiyməti.
- LineTotal: Məhsul sətrinin ümumi məbləği.

Məhsul sətrinin ümumi məbləği aşağıdakı qayda ilə hesablanır:

LineTotal = UnitPrice × Quantity

Hesablamanın nəticəsi Math.Round() vasitəsilə iki onluq rəqəmə qədər yuvarlaqlaşdırılır.

### Sifariş anındakı qiymətin saxlanılması

OrderItem sinfində məhsulun sifarişə əlavə edildiyi andakı endirimli qiyməti ayrıca saxlanılır.

```csharp
UnitPrice = Math.Round(
    product.FinalPrice,
    2,
    MidpointRounding.AwayFromZero
);
```

Bunun əsas səbəbi məhsulun qiymətinin sonradan dəyişə bilməsidir.

Məsələn, müştəri 100 AZN qiymətində məhsulu sifarişə əlavə edibsə və məhsulun mağazadakı qiyməti sonradan 120 AZN olarsa, mövcud sifarişin qiyməti avtomatik dəyişməməlidir.

Bu yanaşma sifariş məlumatlarının sabit qalmasını təmin edir.

UnitPrice property-sinin yalnız oxuna bilən olması onun sonradan birbaşa dəyişdirilməsinin qarşısını alır.

Eyni məhsul sifarişə təkrar əlavə edildikdə yeni OrderItem yaratmaq əvəzinə mövcud məhsulun miqdarı artırılır. Bu zaman ümumi miqdarın stokdan artıq olmaması yoxlanılır.

### 3. OrderStatus enum

Sifarişlərin vəziyyətini idarə etmək üçün OrderStatus adlı enum yaratdım.

```csharp
public enum OrderStatus
{
    New,
    Paid,
    Cancelled
}
```

Statusların mənası:

- New: Yeni yaradılmış və ödənişi tamamlanmamış sifariş.
- Paid: Ödənişi uğurla tamamlanmış sifariş.
- Cancelled: Ləğv edilmiş sifariş.

Enum istifadəsi statusların mətn şəklində yanlış yazılması riskini azaldır.

### 4. Order sinfi

Order sinfi mağazada yaradılan sifarişləri təmsil edir.

Bu sinifdə aşağıdakı məlumatlar saxlanılır:

- Id: Sifarişin unikal identifikasiya nömrəsi.
- Customer: Sifarişi verən müştəri.
- Items: Sifarişdəki məhsul sətirləri.
- Status: Sifarişin hazırkı vəziyyəti.
- CreatedAt: Sifarişin yaradılma tarixi.

Order sinfində kompozisiya prinsipindən istifadə etdim. Sifariş öz daxilində OrderItem obyektlərinin siyahısını saxlayır.

Order sinfinin əsas metodları:

- AddProduct(): Sifarişə məhsul əlavə edir.
- RemoveProduct(): Sifarişdən məhsul sətrini çıxarır.
- CalculateTotal(): Sifarişin ümumi məbləğini hesablayır.
- ConfirmAndPay(): Sifarişi təsdiqləyir və ödənişi həyata keçirir.
- Cancel(): Ödənilmiş sifarişi ləğv edir.
- EnsureNewOrder(): Sifarişin dəyişdirilə bilən vəziyyətdə olduğunu yoxlayır.

Yalnız New statusunda olan sifarişlərə məhsul əlavə etmək və ya sifarişdən məhsul çıxarmaq mümkündür.

Paid və Cancelled statusunda olan sifarişlərin məhsul siyahısının dəyişdirilməsinə icazə verilmir.

---

## Hissə 3: Ödəniş Üsulları

### 1. IPaymentMethod interfeysi

Müxtəlif ödəniş üsulları üçün ümumi struktur yaratmaq məqsədilə IPaymentMethod interfeysindən istifadə etdim.

```csharp
public interface IPaymentMethod
{
    string Name { get; }
    bool Pay(decimal amount);
}
```

Name ödəniş üsulunun adını bildirir.

Pay() metodu ödəniş məbləğini qəbul edir və əməliyyatın uğurlu olub-olmamasına uyğun olaraq true və ya false qaytarır.

Bu interfeysi üç fərqli sinif implement edir:

- CashPayment
- CardPayment
- BonusPayment

### 2. CashPayment sinfi

CashPayment nağd ödəniş üsulunu təmsil edir.

Nağd ödəniş zamanı əlavə komissiya hesablanmır. Tapşırığın qaydasına əsasən nağd ödəniş həmişə uğurlu hesab olunur.

Məsələn:

- Sifariş məbləği: 200 AZN
- Komissiya: 0 AZN
- Yekun ödəniş: 200 AZN

### 3. CardPayment sinfi

CardPayment kartla ödəniş üsulunu təmsil edir.

Kartla ödəniş zamanı sifariş məbləğinə 2% komissiya əlavə olunur.

Komissiyanın hesablanması:

Commission = Amount × 0.02

Yekun ödəniş:

TotalAmount = Amount + Commission

Komissiya Math.Round() vasitəsilə iki onluq rəqəmə qədər yuvarlaqlaşdırılır.

Kartla bir ödəniş üçün maksimum limit 5000 AZN-dir. Layihədə bu limit komissiya daxil olmaqla yekun ödəniş məbləğinə tətbiq edilir.

Əgər yekun məbləğ 5000 AZN-dən böyükdürsə, ödəniş rədd edilir.

Məsələn:

- Sifariş məbləği: 3420 AZN
- Komissiya: 68.40 AZN
- Yekun ödəniş: 3488.40 AZN

Bu ödəniş limitdən aşağı olduğu üçün uğurlu hesab olunur.

### 4. BonusPayment sinfi

BonusPayment müştərinin bonus balansı vasitəsilə ödəniş etməsinə imkan verir.

Bu sinif ödəniş edən müştərinin Customer obyektindən istifadə edir.

Əvvəlcə müştərinin bonus balansı yoxlanılır. Balans kifayət edirsə, sifarişin məbləği bonus balansından çıxılır.

Məsələn:

- İlkin bonus balansı: 100 AZN
- Sifariş məbləği: 35 AZN
- Qalan bonus balansı: 65 AZN

Əgər müştərinin bonus balansı kifayət etmirsə, ödəniş rədd edilir və balans dəyişmir.

### 5. Order sinfi niyə yalnız IPaymentMethod-u tanıyır?

Order sinfində ödəniş metodu aşağıdakı formada müəyyən edilir:

```csharp
public bool ConfirmAndPay(IPaymentMethod paymentMethod)
```

Order sinfi CashPayment, CardPayment və BonusPayment siniflərindən birbaşa asılı deyil.

O yalnız IPaymentMethod interfeysi vasitəsilə ödəniş əməliyyatını çağırır.

```csharp
paymentMethod.Pay(total);
```

Bu yanaşma polimorfizm və abstraksiya prinsiplərinin tətbiqidir.

Əgər gələcəkdə mağazaya yeni ödəniş üsulu əlavə etmək lazım olsa, IPaymentMethod interfeysini implement edən yeni sinif yaratmaq kifayətdir. Order sinfinin əsas ödəniş məntiqini dəyişdirməyə ehtiyac qalmır.

Yeni ödəniş üsulunun istifadəçi tərəfindən seçilməsi üçün ConsoleMenu sinfinə uyğun seçim əlavə edilməlidir.

Bu yanaşma Open/Closed Principle prinsipinə uyğundur. Yəni mövcud kodu dəyişdirmədən yeni funksionallıq əlavə etmək mümkündür.

Qeyd: Hazırkı ödəniş sistemi simulyasiyadır. Real bank və ödəniş sistemləri ilə inteqrasiya edilməyib.

---

## Hissə 4: Sifarişin Həyat Dövrü

### 1. Yeni sifarişin yaradılması

Yeni sifariş yaradıldıqda onun statusu New olaraq təyin edilir.

Bu mərhələdə sifarişə məhsul əlavə etmək və məhsul çıxarmaq mümkündür.

Məhsul sifarişə əlavə edilərkən stokun kifayət edib-etmədiyi yoxlanılır, lakin stok dərhal azaldılmır.

### 2. Sifarişin təsdiqlənməsi

Sifariş təsdiqlənərkən aşağıdakı əməliyyatlar həyata keçirilir:

1. Sifarişin New statusunda olması yoxlanılır.
2. Sifarişin boş olmaması yoxlanılır.
3. Məhsulların satışa uyğunluğu yoxlanılır.
4. Stok miqdarının kifayət etməsi yenidən yoxlanılır.
5. Sifarişin ümumi məbləği hesablanır.
6. Seçilmiş ödəniş üsulu çağırılır.
7. Ödəniş uğurlu olarsa stok azaldılır.
8. Sifarişin statusu Paid olaraq dəyişdirilir.

Ödəniş uğursuz olarsa stok dəyişmir və sifariş New statusunda qalır.

Bu yanaşma uğursuz ödəniş zamanı mağazanın stok məlumatlarının yanlış dəyişdirilməsinin qarşısını alır.

### 3. Sifarişin ləğv edilməsi

Yalnız Paid statusunda olan sifarişlər ləğv edilə bilər.

Sifariş ləğv edildikdə sifarişdəki məhsulların miqdarı yenidən stoka əlavə olunur.

Bundan sonra sifarişin statusu Cancelled olaraq dəyişdirilir.

Artıq Cancelled statusunda olan sifarişin təkrar ləğv edilməsinə icazə verilmir.

Əks halda eyni məhsullar bir neçə dəfə stoka qaytarıla və stok məlumatlarında yanlışlıq yarana bilər.

Hazırkı tapşırıqda ləğv zamanı yalnız stokun geri qaytarılması implementasiya edilib. Ödənişin və ya bonus məbləğinin geri qaytarılması nəzərdə tutulmayıb.

### 4. Statuslar arasındakı keçid

New → Paid → Cancelled

Uğursuz ödəniş:

New → New

Təkrar ləğv cəhdi:

Cancelled → Əməliyyat rədd edilir

---

## Hissə 5: Generik Repository

### 1. Repository nədir?

Repository obyektlərin saxlanılması, axtarılması, əlavə edilməsi və silinməsi üçün istifadə olunan yanaşmadır.

TechMart layihəsində Product, Customer və Order obyektləri üçün ayrı-ayrı kolleksiya idarəetmə kodları yazmaq əvəzinə generik repository yaratdım.

Bu yanaşma kod təkrarını azaldır və məlumatların idarə edilməsini asanlaşdırır.

### 2. IEntity interfeysi

IEntity interfeysi repository-də saxlanılan obyektlərin Id property-sinə sahib olmasını təmin edir.

```csharp
public interface IEntity
{
    int Id { get; }
}
```

Bu interfeysi aşağıdakı siniflər implement edir:

- Product
- Customer
- Order

### 3. IRepository<T> interfeysi

Repository-nin əsas funksiyalarını müəyyən etmək üçün generik IRepository<T> interfeysi yaratdım.

```csharp
public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);

    List<T> GetAll();

    T? GetById(int id);

    bool Remove(int id);
}
```

where T : class, IEntity məhdudiyyəti generik tipin istinad tipi olmasını və IEntity interfeysinə uyğun olmasını tələb edir.

Bu məhdudiyyət sayəsində repository daxilində obyektlərin Id property-sinə müraciət etmək mümkündür.

### 4. InMemoryRepository<T> sinfi

InMemoryRepository<T> sinfi IRepository<T> interfeysini implement edir.

Məlumatları saxlamaq üçün generik List<T> kolleksiyasından istifadə edilir.

Əsas metodlar:

- Add(): Yeni obyekt əlavə edir.
- GetAll(): Bütün obyektlərin siyahısını qaytarır.
- GetById(): Obyekti ID vasitəsilə tapır.
- Remove(): Obyekti ID vasitəsilə silir.

Add() metodu null obyektlərin və təkrarlanan ID-lərin əlavə edilməsinin qarşısını alır.

GetAll() metodu daxili siyahının özünü deyil, onun yeni siyahı şəklində surətini qaytarır. Bununla repository-nin daxili kolleksiyasına birbaşa element əlavə edilməsinin və ya silinməsinin qarşısı alınır.

Siyahıdakı obyektlərin özləri isə kopyalanmır.

InMemoryRepository məlumatları operativ yaddaşda saxlayır. Buna görə proqram bağlandıqda yeni əlavə edilmiş məlumatlar itirilir.

### 5. Repository-nin üç fərqli obyekt üçün istifadəsi

Məhsullar üçün:

```csharp
IRepository<Product> productRepository =
    new InMemoryRepository<Product>();
```

Müştərilər üçün:

```csharp
IRepository<Customer> customerRepository =
    new InMemoryRepository<Customer>();
```

Sifarişlər üçün:

```csharp
IRepository<Order> orderRepository =
    new InMemoryRepository<Order>();
```

Hər üç repository eyni generik sinifdən yaradılır, lakin fərqli obyekt növlərini saxlayır.

### 6. Inventory sinfinin yenilənməsi

Əvvəlki mərhələdə Inventory sinfi məhsulları birbaşa List<Product> kolleksiyasında saxlayırdı.

Bu mərhələdə məhsulların saxlanılması üçün IRepository<Product> istifadə etdim.

SKU ilə sürətli axtarış üçün əvvəlki Dictionary<string, Product> strukturu qorundu.

Məhsul əlavə edilərkən həm repository-yə, həm də SKU Dictionary-sinə əlavə olunur.

Məhsul silinərkən hər iki strukturdan çıxarılır.

Beləliklə, əvvəlki stok idarəetmə funksiyaları qorunaraq generik repository sisteminə keçid edildi.

---

## Hissə 6: ConsoleMenu Yenilikləri

Bu mərhələdə əvvəlki məhsul idarəetmə menyusunu genişləndirdim.

Yeni menyu üç əsas bölmədən ibarətdir:

### Product Management

1. Show all products
2. Add product
3. Search product
4. Increase stock
5. Decrease stock
6. Low stock products

### Customer Management

7. Register customer
8. Show all customers

### Order Management

9. Create new order
10. Add product to order
11. Remove product from order
12. Confirm and pay order
13. Cancel order
14. Show all orders

0. Exit

İstifadəçi əvvəlcə müştəri qeydiyyatı aparır. Daha sonra həmin müştərinin ID-si vasitəsilə yeni sifariş yaradır.

Sifarişə məhsul əlavə etmək üçün məhsulun ID-si və miqdarı daxil edilir.

Ödəniş zamanı istifadəçi üç ödəniş üsulundan birini seçir:

- Cash
- Card
- Bonus

Ödəniş uğurlu olduqda sifarişin statusu Paid olaraq dəyişdirilir və stok azalır.

ConsoleMenu sinfində hər əməliyyat üçün ayrıca metod yaratdım. Bu yanaşma Run() metodunun daha sadə və oxunaqlı olmasını təmin edir.

Yanlış daxiletmələri idarə etmək üçün ReadInt(), ReadDecimal() və ReadText() metodlarından istifadə etdim.

TryParse və try-catch vasitəsilə gözlənilən daxiletmə və validasiya xətaları idarə olunur.

---

## Hissə 7: BE-CS-004 Test Nəticələri

Layihənin yeni funksiyalarını həm OrderTests sinfi, həm də konsol menyusu vasitəsilə yoxladım.

### Test 1: Müştəri qeydiyyatı

Müştəri məlumatları:

- FullName: Ali Aliyev
- Email: ali@example.com
- BonusBalance: 100 AZN

Müştəri uğurla qeydiyyatdan keçdi və müştərilərin siyahısında göstərildi.

### Test 2: Yeni sifarişin yaradılması

Qeydiyyatdan keçmiş müştəri üçün yeni sifariş yaradıldı.

Sifarişin ilkin statusu New, ümumi məbləği isə 0 AZN oldu.

Nəticə: Uğurlu.

### Test 3: Sifarişə məhsul əlavə edilməsi

Sifarişə iPhone 16 məhsulu əlavə edildi.

- İlkin qiymət: 1800 AZN
- Endirim: 5%
- Vahid qiymət: 1710 AZN
- Miqdar: 2
- Ümumi məbləğ: 3420 AZN

Eyni məhsul təkrar əlavə edildikdə ayrıca məhsul sətri yaranmadı. Mövcud məhsulun miqdarı artırıldı.

Ödənişdən əvvəl stok 12 olaraq qaldı.

Nəticə: Uğurlu.

### Test 4: Uğursuz bonus ödənişi

- Müştərinin bonus balansı: 100 AZN
- Sifariş məbləği: 3420 AZN

Bonus balansı kifayət etmədiyi üçün ödəniş rədd edildi.

Sifarişin statusu New, stok 12, bonus balansı isə 100 AZN olaraq qaldı.

Nəticə: Uğurlu.

### Test 5: Uğurlu kart ödənişi

- Sifariş məbləği: 3420 AZN
- Kart komissiyası: 68.40 AZN
- Yekun ödəniş: 3488.40 AZN

Ödəniş uğurla tamamlandı.

Sifarişin statusu Paid oldu və məhsulun stoku 12-dən 10-a düşdü.

Nəticə: Uğurlu.

### Test 6: Kart limitinin yoxlanılması

6000 AZN məbləğində sifarişi kartla ödəməyə çalışdım.

Məbləğ kart ödənişi üçün müəyyən edilmiş 5000 AZN limitini aşdığı üçün ödəniş rədd edildi.

Sifarişin statusu New olaraq qaldı və stok dəyişmədi.

Nəticə: Uğurlu.

### Test 7: Uğurlu nağd ödəniş

Nağd ödəniş zamanı komissiya əlavə edilmədi.

Ödəniş uğurla tamamlandı, sifarişin statusu Paid oldu və stok azaldıldı.

Nəticə: Uğurlu.

### Test 8: Uğurlu bonus ödənişi

- İlkin bonus balansı: 100 AZN
- Sifariş məbləği: 35 AZN
- Qalan bonus balansı: 65 AZN

Ödəniş uğurla tamamlandı və məhsulun stoku azaldıldı.

Nəticə: Uğurlu.

### Test 9: Sifarişin ləğv edilməsi

Paid statusunda olan sifariş ləğv edildi.

iPhone 16 məhsulunun stoku 10-dan yenidən 12-yə qalxdı.

Sifarişin statusu Cancelled oldu.

Nəticə: Uğurlu.

### Test 10: Təkrar ləğv əməliyyatı

Artıq Cancelled statusunda olan sifarişi yenidən ləğv etməyə çalışdım.

Əməliyyat rədd edildi və stok dəyişmədi.

Nəticə: Uğurlu.

### Test 11: Yanlış menyu seçimi

Menyuya abc və 99 kimi yanlış dəyərlər daxil etdim.

Proqram uyğun xəta mesajı göstərdi və işləməyə davam etdi.

Nəticə: Uğurlu.

### Ümumi test nəticələri

| № | Test ssenarisi | Nəticə |
|---|---|---|
| 1 | Müştəri qeydiyyatı | Uğurlu |
| 2 | Yeni sifarişin yaradılması | Uğurlu |
| 3 | Məhsul əlavə edilməsi və miqdarın artırılması | Uğurlu |
| 4 | Uğursuz bonus ödənişi | Uğurlu |
| 5 | Kart ödənişi və komissiya | Uğurlu |
| 6 | Kart ödənişi limitinin yoxlanılması | Uğurlu |
| 7 | Nağd ödəniş | Uğurlu |
| 8 | Bonus balansının azalması | Uğurlu |
| 9 | Sifarişin ləğvi və stokun qaytarılması | Uğurlu |
| 10 | Təkrar ləğvin bloklanması | Uğurlu |
| 11 | Yanlış menyu daxiletməsi | Uğurlu |

Məhsulun qiymətinin sonradan dəyişdirilməsi zamanı sifariş qiymətinin sabit qalması OrderItem sinfində implementasiya edilib, lakin ayrıca test ssenarisi ilə yoxlanılmayıb.

---

## Hissə 8: BE-CS-004 Ümumi Nəticə

Bu mərhələdə TechMart layihəsinə müştəri qeydiyyatı, sifariş idarəetməsi və müxtəlif ödəniş üsullarını əlavə etdim.

İnterfeyslər vasitəsilə fərqli ödəniş üsulları üçün ümumi struktur yaratdım. Order sinfinin konkret ödəniş siniflərindən asılı olmamasını təmin etdim.

Kompozisiya prinsipindən istifadə edərək sifariş daxilində məhsul sətirlərini idarə etdim.

Generik repository vasitəsilə məhsul, müştəri və sifariş obyektlərinin saxlanılması üçün təkrarlanan kodu azaltdım.

Enum vasitəsilə sifariş statuslarını idarə etdim. Decimal və Math.Round() istifadə edərək maliyyə hesablamalarında uyğun dəqiqliyi təmin etdim.

Bu mərhələ mənə daha çevik, oxunaqlı, təkrar istifadə edilə bilən və gələcəkdə genişləndirilə bilən proqramların hazırlanmasının əsaslarını öyrətdi.

---

## İstinad Mənbələri

1. Microsoft Learn — Interfaces
   https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces

2. Microsoft Learn — Abstract and Sealed Classes and Class Members
   https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members

3. Microsoft Learn — Inheritance
   https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/inheritance

4. Microsoft Learn — Generics
   https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics

5. Microsoft Learn — Constraints on Type Parameters
   https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters

6. Microsoft Learn — Enumeration Types
   https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum

7. Microsoft Learn — Floating-Point Numeric Types
   https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types

8. Microsoft Learn — Math.Round Method
   https://learn.microsoft.com/en-us/dotnet/api/system.math.round

9. Microsoft Learn — List<T> Class
   https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1

10. Microsoft Learn — Repository Pattern
    https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design

11. Refactoring Guru — Strategy Design Pattern
    https://refactoring.guru/design-patterns/strategy