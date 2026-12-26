# SSPIW
## Save System Player.json Info.json World.json (пожалуйста не называйте его как SSPI Wrapper)
### Предисловие
> [!NOTE]
> Библиотека не созданна для больших и серьёзных проектов, она созданна для облегчения жизни мелких проектов людей которые только учат C# и другие .NET языки

### Установка
#### Скачивание из Nuget
```bash
dotnet add package SSPIW
```
#### Сборка из исходников
```bash
git clone https://github.com/KestorLab/SSPIW.git && cd SSPIW && dotnet build -c Release
```
= "<имя нового файла>";
### Быстрый старт
#### Выбор вывода ошибок
```csharp
using SSPIW;
SSPIW.OutputMode = (byte)SSPIW.OutputType.None; // Для отсутствия вывода ошибок
SSPIW.OutputMode = (byte)SSPIW.OutputType.List; // Вывод ошибок в SSPIW.last_errors_code 
SSPIW.OutputMode = (byte)SSPIW.OutputType.ConsoleAndList; // Вывод ошибок в SSPIW.last_errors_code и в консоль
// По умолчанию (byte)OutputType.None
```
.
#### Сохранение int
```csharp
using SSPIW;
int data = 123456;  // Данные
string path = "<путь>"; // путь к новому файлу
string fileName = "<имя нового файла>"; 
SSPIW.Save(fileName, data, path);
```
#### Загрузка int 
```csharp
using SSPIW;
string path = "<путь>";
string fileName = "<имя файла>"
int data = SSPIW.Load<int>(path, fileName)
```
