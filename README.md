# TransactionStats

API REST desenvolvida em **C# com .NET** para recebimento de transações financeiras e cálculo de estatísticas em memória, conforme especificação de desafio técnico.

## Objetivo

A API permite:

- Receber transações financeiras contendo valor e data/hora
- Armazenar os dados exclusivamente em memória (sem uso de banco de dados)
- Calcular estatísticas em tempo real considerando apenas os últimos 60 segundos

## Funcionalidades

- Registro de transações válidas
- Remoção completa das transações armazenadas
- Cálculo das seguintes estatísticas:
  - Quantidade de transações (count)
  - Soma total dos valores (sum)
  - Média dos valores (avg)
  - Menor valor (min)
  - Maior valor (max)

## Regras de Negócio

As transações recebidas devem atender aos seguintes critérios:

- Possuir os campos `valor` e `dataHora`
- O valor deve ser maior ou igual a zero
- A data da transação não pode estar no futuro
- Apenas transações ocorridas no passado são aceitas

## Armazenamento

- Todas as transações são mantidas em memória
- Não há utilização de banco de dados ou mecanismos de cache

## Cálculo das Estatísticas

- Considera apenas transações realizadas nos últimos 60 segundos
- Caso não existam transações no período, todos os valores retornados são `0`
- Os valores monetários são arredondados para duas casas decimais utilizando:
  - `Math.Round`
  - `MidpointRounding.AwayFromZero`

## Endpoints

### POST /transacao

Recebe uma nova transação.

**Respostas:**
- `201 Created` – Transação aceita
- `422 Unprocessable Entity` – Dados inválidos
- `400 Bad Request` – JSON inválido

---

### DELETE /transacao

Remove todas as transações armazenadas.

**Resposta:**
- `200 OK`

---

### GET /estatistica

Retorna estatísticas das transações dos últimos 60 segundos.

**Resposta:**
```json
{
  "count": 0,
  "sum": 0,
  "avg": 0,
  "min": 0,
  "max": 0
}