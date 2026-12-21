# SAF-T: строгост на изискванията и разширяемост на библиотеката

Ресърч бележки от преглед на кодовата база (юли 2026), отговарящи на два въпроса: доколко файловете,
подавани към НАП, могат да са generic, и доколко самата имплементация на `Saft.Bg` е подготвена да
поема бъдещи промени в изискванията.

## 1. Файловете към НАП — строго специфични, не generic

Строгостта е на три отделни нива едновременно:

### Структурно (XSD ниво)

Схемата (`spec/official-V_1.0.2/.../BG_SAFT_Schema_V_1.0.2.xsd`) е много стриктна — 1198 дефиниции на
елементи/типове, `targetNamespace=mf:nra:dgti:dxxxx:declaration:v1`, версия `1.0.2`. Повечето елементи
имат `minOccurs=1` (задължителни), дори където празна стойност е позволена. Генерираните C#
`[Required]` анотации в [Generated/Saft.Bg.Schema.cs](../src/Saft.Bg/Generated/Saft.Bg.Schema.cs)
подценяват това — **самият XSD validator е единственият достоверен източник**, не C# атрибутите.

Схемата съдържа и `xs:choice` групи (напр. дебит/кредит баланс, `Name` vs `NameLatin`, IBAN vs
`AccountNumber`+`SortCode`), където трябва да се избере точно една конкретна форма — не могат да се
смесват свободно полета от двете разклонения.

### Съдържателно (затворени номенклатури на НАП)

Много полета не приемат свободен текст, а само кодове от фиксирани, публикувани от НАП списъци:

| Поле | Файл | Допустими стойности |
|---|---|---|
| `GroupingCode` на сметка | [NraAccounts.cs](../src/Saft.Bg/Nomenclatures/NraAccounts.cs) | 360 кода от сметкоплан-таксономията (embedded CSV) |
| `InvoiceType` | [NraInvoiceTypes.cs](../src/Saft.Bg/Nomenclatures/NraInvoiceTypes.cs) | 01/02/03/04/05/07/09 |
| `TaxType` (ДДС режим) | [NraVatTaxTypes.cs](../src/Saft.Bg/Nomenclatures/NraVatTaxTypes.cs) | 100010/100020/100030 |
| `PaymentMethod` | [NraPaymentMethods.cs](../src/Saft.Bg/Nomenclatures/NraPaymentMethods.cs) | 01/02/03 |

Подаване на непознат код се отхвърля от `IsKnown(code)` проверките в builder-а.

### Бизнес правила извън XSD

[BusinessRulesSaftValidator.cs](../src/Saft.Bg/Validation/BusinessRules/BusinessRulesSaftValidator.cs)
проверява неща, които XSD не може да изрази: двустранно счетоводно балансиране на всяка транзакция и
съвпадение на контролни суми (`NumberOfEntries`, `TotalDebit`/`TotalCredit`) с реалните данни.

### Извод

Генеричен/свободен XML не минава — файлът трябва едновременно да е структурно валиден спрямо
конкретната версия на XSD *и* да ползва точните НАП кодове за сметки, типове фактури, ДДС режими и
начини на плащане. Номенклатурите не са описани в самата схема — те идват от отделните документи на НАП и
библиотеката ги вгражда.

## 2. Разширяемост на имплементацията към бъдещи изисквания

Оценка: архитектурата е добре подготвена за **разширяване** (нови секции, нови валидатори), но **не и
за версиониране** на самата схема на НАП.

### Къде вече е генерично (добри extension points)

- **`ISaftValidator` + `CompositeSaftValidator`**
  ([CompositeSaftValidator.cs](../src/Saft.Bg/Validation/CompositeSaftValidator.cs)) — Open/Closed по
  дизайн; нова валидационна стратегия (напр. нови бизнес правила за следваща версия) се добавя без да
  се пипат съществуващите.
- **`ISaftReader`/`ISaftWriter`** — сериализацията е зад порт; различен writer/reader утре не чупи
  consumer кода.
- **`SaftDocumentBuilder`** декуплира консуматора от генерирания schema модел — vendor кодът пипа
  `SaftAccount`, `SaftInvoice` и т.н., не директно генерираните типове (`GeneralLedgerAccountsAccount`
  и т.н.). При леки промени в схемата (преименуван елемент, нов optional field) само mapping методите
  вътре в builder-а се пипат, публичното API не се чупи.
- **`NraAccounts`** е data-driven (embedded CSV, зареждан runtime) — при обновяване на 360-те кода в
  таксономията, само подмяна на CSV файла, без recompile на логика.

### Къде НЕ е генерично (реален риск при бъдеща версия на SAF-T)

- **`Generated/Saft.Bg.Schema.cs`** е еднократен snapshot от XSD V_1.0.2 (генериран с xscgen), 9668
  реда. Няма версионна стратегия — само една версия на схемата съществува в кода. НАП вече е сменяла
  схемата 3 пъти за ~7 месеца (виж [spec/README.md](../spec/README.md)); при breaking change трябва
  ръчно: regenerate целия файл + преглед/поправка на всеки mapping метод в `SaftDocumentBuilder`. Няма
  side-by-side поддръжка на две версии едновременно.
- **Хардкоднати header допускания** в `SaftDocumentBuilder.MapHeader` — `DefaultCurrencyCode = Eur`,
  `TaxAccountingBasis = A` са фиксирани константи, не конфигурируеми от consumer-а.
- **Несъответствие в номенклатурите**: `NraInvoiceTypes`, `NraVatTaxTypes`, `NraPaymentMethods` са
  хардкоднати C# constants (за разлика от `NraAccounts`, който е CSV-driven). Нов код за фактура/плащане
  изисква промяна в кода + recompile, не просто ъпдейт на данни.
- **`XsdSaftValidator.FromSchemaFile`** приема произволен XSD път — структурната валидация технически
  може да сочи към нова схема без recompile, но `XmlSaftSerializer` е фиксиран на `typeof(AuditFile)`
  (генерирания тип), така че (de)serialize пак се чупи ако новата схема промени формата — validator и
  serializer не са независимо версионируеми.
- **`BusinessRulesSaftValidator`** е един монолитен метод (`CheckGeneralLedgerEntries`), не структуриран
  като регистър от правила — растежът на бизнес правилата за нови версии вероятно ще стане по-труден за
  поддръжка без рефакторинг към списък от именувани rule-checkers.

### Препоръка (ако се очакват чести промени от НАП)

Инвестиция си струва в: версиониран namespace за `Generated/` (напр. `Schema.V1_0_2`,
`Schema.V1_1`), избор на builder/mapper по версия, преместване на инвойс/ДДС/плащане номенклатурите
към data-driven формат като `NraAccounts`, и pipeline за автоматично регенериране при нова XSD от НАП.
