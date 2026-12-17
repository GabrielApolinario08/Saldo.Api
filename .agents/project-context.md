# Saldo — contexto do projeto

**Versão dos requisitos:** 1.0
**Status:** requisitos iniciais definidos

## Produto

Saldo é uma aplicação web de gestão financeira pessoal, planejada como PWA para uso em computadores e dispositivos móveis. O backend deste repositório expõe uma API REST; o frontend será desenvolvido como aplicação independente em Next.js, React e TypeScript.

O backend concentra regras de negócio e validações. PostgreSQL é o banco definido. O desenvolvimento deve ser incremental e organizado por domínios e responsabilidades.

## Escopo funcional previsto

O produto pretende permitir:

- Cadastro e consulta de receitas e despesas, com categoria, data, meio de pagamento, conta ou cartão, observações e estado pendente, efetivado ou cancelado.
- Categorias de receita e despesa personalizadas, com desativação e preservação de histórico.
- Movimentações recorrentes com ocorrências individuais, sem duplicidade, com possibilidade de pausa, cancelamento e ajustes futuros.
- Contas e carteiras, transferências internas e acompanhamento de saldos.
- Cartões, faturas, compras parceladas e liquidação de faturas sem duplicar despesas nos relatórios.
- Limites mensais por categoria e alertas de consumo.
- Dashboard, previsões e exportação CSV.

Metas financeiras, calendário, notificações e previsão de saldo fazem parte do planejamento do produto. Open Finance, importação de extratos, categorização automática, investimentos e análises avançadas são possibilidades futuras.

## Prioridade do MVP

1. Estrutura inicial e autenticação.
2. Receitas e despesas.
3. Categorias.
4. Contas e cartões.
5. Recorrências.
6. Limites e alertas.
7. Parcelamento e faturas.
8. Dashboard.

A lista indica prioridade de produto, não implica que os itens anteriores já estejam implementados ou que a ordem técnica esteja definida.

## Regras financeiras confirmadas

- Os dados devem ser isolados por usuário.
- Valores monetários devem usar representação decimal com precisão adequada.
- Datas devem respeitar o fuso configurado pelo usuário.
- Movimentações canceladas não compõem indicadores; dashboards devem distinguir efetivado, pendente e previsto.
- O histórico de movimentações efetivadas deve ser preservado.
- Categorias precisam ser compatíveis com o tipo da movimentação.
- Transferências entre contas próprias são movimentos internos, não receita nem despesa.
- Pagamento de fatura liquida uma obrigação e não deve gerar nova despesa de consumo.
- Ocorrências de recorrência não podem ser duplicadas; cada ocorrência deve referenciar sua origem.
- Consistência entre contas, cartões, faturas, parcelas e movimentações deve ser mantida.

## Estado técnico observado na criação deste contexto

- Solução: `Saldo.Api.slnx`.
- Projeto: `Saldo.Api/Saldo.Api.csproj`, ASP.NET Core Web API em `net10.0`.
- `Nullable` e `ImplicitUsings` estão habilitados.
- `Microsoft.EntityFrameworkCore` e `Microsoft.AspNetCore.OpenApi` estão referenciados.
- O projeto contém configuração inicial de controllers e OpenAPI.
- Ainda não foi identificada configuração de provedor PostgreSQL, autenticação ou modelo de domínio financeiro.

Esse retrato é inicial e deve ser atualizado ao evoluir o código.

## Decisões técnicas ainda em aberto

Não inventar como requisitos decisões sobre:

- Provedor PostgreSQL/versões e estratégia de migrações.
- Provedor e fluxo de autenticação, autorização e identidade do usuário.
- Organização arquitetural interna, convenções de endpoints e versionamento da API.
- Bibliotecas de validação, mapeamento, logging, observabilidade e testes.
- Política de exclusão e retenção além da preservação do histórico financeiro.
- Semântica exata de datas de competência, fechamento de fatura, arredondamento e periodicidade nos casos de borda.

Quando uma dessas escolhas for necessária para implementar um requisito, apresente a decisão e suas implicações ao responsável pelo projeto, ou escolha uma solução pequena e reversível apenas quando o contexto autorizar.
