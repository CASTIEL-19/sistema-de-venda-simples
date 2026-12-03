# 🥪🥤 Barraca do Chaves — Sistema de Vendas Simples

## Descrição
Aplicação de console desenvolvida em **C#** aplicando os princípios de **Programação Orientada a Objetos (POO)**. O sistema simula a operação de uma barraca de lanches ("Barraca do Chaves"), permitindo gerenciar o catálogo de produtos, registrar vendas e manter os dados salvos localmente em arquivos de texto.

## Funcionalidades
- **Gestão de Produtos:** Cadastro, listagem e atualização de estoque de itens.
- **Registro de Vendas:** Seleção de produtos, cálculo automático de totais e baixa no estoque.
- **Persistência em Arquivo:** Leitura e gravação automática dos registros em `produtos.txt` e `vendas.txt`.
- **Testes Automatizados:** Suíte com **14 testes unitários** validando regras de negócio, cálculos e pagamentos.

## Estrutura do Projeto
- **Menu & Persistência:** Interface via console e manipulação dos arquivos `.txt`.
- **Módulo de Vendas & Pagamentos:** Regras de fechamento de pedido e validação de valores.
- **Testes Unitários:** Cobertura dos cenários principais de venda e estoque.

## Tecnologias Utilizadas
- **Linguagem:** C# (.NET)
- **Paradigma:** Programação Orientada a Objetos (POO)
- **Armazenamento:** Arquivos planos (`produtos.txt` e `vendas.txt`)
- **Qualidade:** Testes Unitários Automatizados

## Contexto Acadêmico
Projeto desenvolvido em dupla durante a graduação em **Análise e Desenvolvimento de Sistemas**, com divisão modular de responsabilidades (menu/persistência de dados e módulo de vendas/testes de pagamento).
