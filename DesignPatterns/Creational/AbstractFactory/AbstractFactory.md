# Abstract Factory - Guia para iniciantes

## Objetivo do padrão
O Abstract Factory encapsula famílias de objetos relacionados, garantindo que clientes criem produtos compatíveis sem conhecer suas classes concretas. Em `Criational`, isso aparece tanto no atendimento automotivo (`AbstractFactory`) quanto em meios de pagamento (`AbstractFactoryPayment`), permitindo alternar implementações específicas (porte do veículo ou método de pagamento) apenas trocando a fábrica concreta.

## Componentes principais (Auto Socorro)
- Fábrica abstrata: [`DesignPatterns.Creational.AbstractFactory.AutoSocorroFactory`](DesignPatterns/Criational/AbstractFactory/AutoSocorroFactory.cs) define `CriarGuincho` e `CriarVeiculo`.
- Fábricas concretas: [`DesignPatterns.Criacional.AbstractFactory.SocorroVeiculoPequenoFactory`](DesignPatterns/Criational/AbstractFactory/SocorroVeiculoPequenoFactory.cs), [`...SocorroVeiculoMedioFactory`](DesignPatterns/Criacional/AbstractFactory/SocorroVeiculoMedioFactory.cs) e [`...SocorroVeiculoGrandeFactory`](DesignPatterns/Criacional/AbstractFactory/SocorroVeiculoGrandeFactory.cs) instanciam pares compatíveis de [`Guincho`](DesignPatterns/Criacional/AbstractFactory/Guincho.cs) e [`Veiculo`](DesignPatterns/Criacional/AbstractFactory/Veiculo.cs) conforme o [`Porte`](DesignPatterns/Criacional/AbstractFactory/Porte.cs).
- Cliente: [`DesignPatterns.Criacional.AbstractFactory.AutoSocorro`](DesignPatterns/Criacional/AbstractFactory/AutoSocorro.cs) recebe a fábrica, cria os produtos e executa `RealizarAtendimento`. O fluxo completo é demonstrado em [`DesignPatterns.Criacional.AbstractFactory.ExecucaoAbstractyFactory`](DesignPatterns/Criacional/AbstractFactory/ExecucaoAbstractyFactory.cs).

## Componentes principais (Pagamentos)
- Fábrica abstrata: [`DesignPatterns.Criacional.AbstractFactory.Payment.Abstracts.PaymentAbstractFactory`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/PaymentAbstractFactory.cs) obriga a criação de `PaymentProcessorAbstract` e `ReceiptGeneratorAbstract`, compartilhando `_environment`.
- Produtos abstratos: [`PaymentProcessorAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/PaymentAbstractFactory.cs) concentra validações e processamento; [`ReceiptGeneratorAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/PaymentAbstractFactory.cs) padroniza cabeçalho/rodapé de recibos.
- Fábricas concretas: [`CardPaymentFactoryAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/CardPaymentFactoryAbstract.cs) + [`CardProcessorPaymentAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/CardProcessorPaymentAbstract.cs) + [`CardReceiptAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/CardReceiptAbstract.cs) e [`PixPaymentFactoryAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/PixPaymentFactoryAbstract.cs) + [`PixProcessorPaymentAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/PixProcessorPaymentAbstract.cs) + [`PixReceiptAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/PixReceiptAbstract.cs).
- Cliente abstrato: [`DesignPatterns.Criacional.AbstractFactory.Payment.Abstracts.ClientePaymentAbstract`](DesignPatterns/Criacional/AbstractFactoryPayment/Abstracts/ClientePaymentAbstract.cs) mostra o uso genérico da fábrica; a versão com interfaces (`Interfaces/ClientePaymentInterface.cs`) ilustra como trocar [`PixPaymentFactoryInterface`](DesignPatterns/Criacional/AbstractFactoryPayment/Interfaces/PixPaymentFactoryInterface.cs) ou [`CardPaymentFactoryInterface`](DesignPatterns/Criacional/AbstractFactoryPayment/Interfaces/CardPaymentFactoryInterface.cs) mantendo a mesma orquestração.

## Fluxo resumido
1. Escolha da família: ex.: porte do veículo em [`AutoSocorro.CriarAutoSocorro`](DesignPatterns/Criacional/AbstractFactory/AutoSocorro.cs) ou método em [`ClientePaymentInterface.Execute`](DesignPatterns/Criacional/AbstractFactoryPayment/Interfaces/ClientePaymentInterface.cs).
2. Instancia-se a fábrica concreta adequada.
3. O cliente solicita produtos (`Guincho` + `Veiculo` ou `Processor` + `Receipt`) apenas via interfaces abstratas.
4. Produtos colaboram de forma coerente: `Guincho.Socorrer` aciona o veículo compatível; `PaymentProcessor` retorna `PaymentResult` usado pelo `ReceiptGenerator`.

## Diagramas UML

### Atendimento veicular
```mermaid
classDiagram
    class AutoSocorroFactory {
        <<abstract>>
        +CriarGuincho()
        +CriarVeiculo(modelo, porte)
    }
    class SocorroVeiculoPequenoFactory
    class SocorroVeiculoMedioFactory
    class SocorroVeiculoGrandeFactory
    class Guincho {
        <<abstract>>
        +Socorrer(Veiculo)
    }
    class GuinchoPequeno
    class GuinchoMedio
    class GuinchoGrande
    class Veiculo
    class AutoSocorro {
        -Veiculo _veiculo
        -Guincho _guincho
        +RealizarAtendimento()
    }

    AutoSocorroFactory <|-- SocorroVeiculoPequenoFactory
    AutoSocorroFactory <|-- SocorroVeiculoMedioFactory
    AutoSocorroFactory <|-- SocorroVeiculoGrandeFactory
    Guincho <|-- GuinchoPequeno
    Guincho <|-- GuinchoMedio
    Guincho <|-- GuinchoGrande
    AutoSocorro --> AutoSocorroFactory
    AutoSocorro --> Guincho
    AutoSocorro --> Veiculo
```

### Pagamentos
```mermaid
classDiagram
    class PaymentAbstractFactory {
        <<abstract>>
        +CreatePaymentProcessor()
        +CreateReceiptGenerator()
    }
    class CardPaymentFactoryAbstract
    class PixPaymentFactoryAbstract
    class PaymentProcessorAbstract {
        <<abstract>>
        +ProcessAsync(Payment)
    }
    class CardProcessorPaymentAbstract
    class PixProcessorPaymentAbstract
    class ReceiptGeneratorAbstract {
        <<abstract>>
        +Generate(Payment, PaymentResult)
    }
    class CardReceiptAbstract
    class PixReceiptAbstract
    class ClientePaymentAbstract {
        +Execute()
    }

    PaymentAbstractFactory <|-- CardPaymentFactoryAbstract
    PaymentAbstractFactory <|-- PixPaymentFactoryAbstract
    PaymentProcessorAbstract <|-- CardProcessorPaymentAbstract
    PaymentProcessorAbstract <|-- PixProcessorPaymentAbstract
    ReceiptGeneratorAbstract <|-- CardReceiptAbstract
    ReceiptGeneratorAbstract <|-- PixReceiptAbstract
    ClientePaymentAbstract --> PaymentAbstractFactory
    CardPaymentFactoryAbstract --> CardProcessorPaymentAbstract
    CardPaymentFactoryAbstract --> CardReceiptAbstract
    PixPaymentFactoryAbstract --> PixProcessorPaymentAbstract
    PixPaymentFactoryAbstract --> PixReceiptAbstract
```

## Boas práticas e próximos passos
- Centralize decisões de ambiente/método nas fábricas (`_environment` em `PaymentAbstractFactory`) para manter clientes simples.
- Reaproveite criadores auxiliares como [`GuinchoCreator`](DesignPatterns/Criacional/AbstractFactory/Guincho.cs) e `VeiculoCreator` para evitar condicionais duplicadas.
- Implemente `CardPaymentFactoryInterface` e `PixPaymentFactory` (interfaces) seguindo o padrão das versões abstratas, garantindo simetria entre exemplos.