![BoTech_Logo](https://assets.botech.dev/Logos/BoTechLogoCompleteWithSlogan.png "The official Logo of BoTech with the slogan.")
# BoTech.XmlParser

+ This Xml Parser is a custom xml Parser that supports generics, interfaces and abstract classes.
+ The Xml Parser uses internal XmlProperties to achieve this. `_gt` for generics and `_nsp` for specific namespaces.

## Versions
| Version      | Status                                                                    |
|--------------|---------------------------------------------------------------------------|
| v1.2.0.x.LTS | Not started yet. I will begin when it becomes clear that important features are missing. |
| v1.1.0.1.STS | Standard Term support until v1.2 is release. Since v1.2 is not planned at the moment, this version will be supported in the long term. As soon as bugs are reported, they will be fixed.  |

## Installation
+ Just install the following package:
```
dotnet add package BoTech.XmlParser
```
## Examples usage:
### Serialization
```csharp
// Add missing usings here.
namespace TestSerialization
{
  public class Program
  {
    public static void Main(string[] args)
    {
        string xml = new XmlSerializer().Serialize<Employee<int>>(new Employee<int>("First Name, Last Name", 3000));
        Console.WriteLine(xml);   
    }
  }
  [XmlName("Employee")]
  public class Employee<T>(string name, int salary)
  {
     public string Name {get; set;} = name;
     public T Salary {get; set;} = salary;
  } 
}
```
#### Result
```xml
<?xml version="1.0" encoding="UTF-8"?>
<Employee Name="First Name, Last Name" Salary="3000" _gt="(_tId:1;_aTId:-1;_tn:Employee`1;_nsp:BoTech.XmlParser.Tests),(_tId:2;_aTId:1;_tn:Int32;_nsp:System)"/>
```

### Deserialization
#### Xml to deserialize

```xml
<?xml version="1.0" encoding="UTF-8"?>
<Employee Name="First Name, Last Name" Salary="3000" _gt="(_tId:1;_aTId:-1;_tn:Employee`1;_nsp:BoTech.XmlParser.Tests),(_tId:2;_aTId:1;_tn:Int32;_nsp:System)"/>
```
#### Code:
```csharp
// Add missing usings here.
namespace TestSerialization
{
  public class Program
  {
    public static void Main(string[] args)
    {
        Employee<int>? employee = new XmlDeserializer().Deserialize<Employee<int>>("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<Employee Name=\"First Name, Last Name\" Salary=\"3000\" _gt=\"(_tId:1;_aTId:-1;_tn:Employee`1;_nsp:BoTech.XmlParser.Tests),(_tId:2;_aTId:1;_tn:Int32;_nsp:System)\"/>");
        Console.WriteLine(employee.Salary); 
    }
  }
  [XmlName("Employee")]
  public class Employee<T>
  {
     public string Name {get; set;}
     public T Salary {get; set;}
  } 
}
```
[![Sponsor BoTech-Development](https://assets.botech.dev/Logos/SponsorBoTechButton.png)](https://github.com/sponsors/BoTech-Development)
