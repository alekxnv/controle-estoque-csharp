# 📦 Sistema de Controle de Estoque em C#

Projeto desenvolvido em **C#**, com foco em **programação orientada a objetos**, **organização de código** e **persistência de dados em arquivos CSV**, utilizando uma aplicação de console.

---

## 📌 Sobre o Projeto

O **Sistema de Controle de Estoque** permite o gerenciamento de produtos e o registro de movimentações de entrada e saída, simulando um controle de estoque utilizado em sistemas reais.

O projeto foi desenvolvido com o objetivo de aplicar conceitos fundamentais da programação, como:

- Programação Orientada a Objetos (POO)  
- Manipulação de arquivos CSV  
- Organização do sistema em camadas  
- Validação de dados  
- Uso de listas em memória  

---

## 🎯 Funcionalidades

- Cadastro, edição e remoção de produtos  
- Controle de estoque mínimo  
- Registro de entradas e saídas de produtos  
- Geração de extrato de movimentações por produto  
- Relatório de produtos abaixo do estoque mínimo  
- Persistência dos dados em arquivos CSV  

---

## 🧠 Organização e Funcionamento

O sistema carrega os dados dos arquivos CSV ao iniciar a aplicação, mantendo as informações em listas em memória durante a execução.  
As movimentações de entrada e saída atualizam o saldo dos produtos e são registradas para consulta posterior.

Ao salvar os dados, as informações são gravadas novamente nos arquivos CSV, garantindo a persistência entre execuções.

Essa abordagem facilita o controle do fluxo do sistema e mantém o código organizado e de fácil manutenção.

---

## 🛠️ Tecnologias Utilizadas

- **Linguagem:** C#  
- **Plataforma:** .NET (Console Application)  
- **IDE:** Visual Studio  
- **Armazenamento:** Arquivos CSV  

---

## ▶️ Como Executar

1. Abra o projeto no **Visual Studio**  
2. Execute a aplicação com `F5` ou `Ctrl + F5`  
3. Utilize o menu exibido no console para interagir com o sistema  

---

## 📂 Estrutura do Projeto

```text
EstoqueConsole/
├── data/
│   ├── produtos.csv
│   └── movimentos.csv
├── src/
│   ├── Program.cs
│   ├── Modelo/
│   │   ├── Produto.cs
│   │   └── Movimento.cs
│   └── Servico/
│       ├── InventarioServico.cs
│       └── CsvArmazenamento.cs
└── README.md
```
> A pasta `data/` pode conter arquivos CSV de exemplo para facilitar a execução inicial do sistema.
Caso não exista, ela é criada automaticamente na primeira execução.

---

## 👤 Autor

Projeto acadêmico desenvolvido por:

- Alexsander Neneve