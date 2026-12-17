# Instruções do repositório Saldo

## Contexto

Leia [`.agents/project-context.md`](.agents/project-context.md) antes de propor mudanças que afetem arquitetura, modelo financeiro ou escopo do produto.

Este repositório contém a API backend do Saldo. O frontend será uma aplicação separada em Next.js, React e TypeScript; a comunicação entre os projetos será feita por REST.

## Tecnologias confirmadas

- ASP.NET Core Web API em .NET 10.
- Nullable reference types e implicit usings habilitados.
- PostgreSQL é o banco definido para o produto.
- Entity Framework Core está referenciado no projeto.
- As regras de negócio e validações financeiras pertencem ao backend.

Não presuma que o provedor PostgreSQL, autenticação, biblioteca de validação, estilo arquitetural ou ferramenta de testes já foram escolhidos. Confira o projeto e as dependências antes de sugerir ou adicionar tecnologia.

## Diretrizes de implementação

- Preserve o isolamento dos dados por usuário em consultas, comandos e relacionamentos.
- Use `decimal` para valores monetários; não use `float` ou `double` para cálculos financeiros.
- Trate datas e horários de acordo com o fuso do usuário quando essa configuração for implementada. Não aplique conversões implícitas sem uma regra definida.
- Movimentações canceladas não entram nos totais. Mantenha distintos os estados efetivado, pendente e previsto.
- Evite duplicidade ao gerar ocorrências recorrentes; operações de geração devem ser seguras para repetição.
- Preserve o histórico financeiro. Prefira desativação ou cancelamento quando exclusão física puder apagar contexto ou quebrar referências.
- Transferências entre contas próprias e pagamento de fatura não devem ser contabilizados como novas receitas ou despesas de consumo.
- Valide compatibilidade entre tipo da categoria e tipo da movimentação, além da propriedade dos registros relacionados.
- Implemente o produto de forma incremental, priorizando o MVP descrito no contexto do projeto.
- Mantenha mudanças focadas no backend e não crie dependências ou convenções sem necessidade demonstrável.

## Ao trabalhar neste repositório

- Inspecione os arquivos existentes antes de editar e preserve configurações locais relevantes.
- Não inclua segredos, credenciais ou dados financeiros reais em código, exemplos ou arquivos versionáveis.
- Não presuma que a solução contém o frontend; ele é um projeto independente.
- Não execute testes ou comandos de build automaticamente; faça isso quando o usuário pedir verificação.
- Se um requisito financeiro tiver interpretações plausíveis diferentes, registre a dúvida antes de codificar a regra.
