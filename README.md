# Sistema de Expedição de Cargas

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![C#](https://img.shields.io/badge/C%23-ASP.NET%20Core-239120)
![Testes](https://img.shields.io/badge/testes-31%20xUnit-brightgreen)

Estudo de caso das disciplinas **Clean Code** e **Padrões de Projeto** da Pós-graduação em Engenharia de
Software do Instituto Infnet. Autor: **Bruno Santana**.

O projeto roda em qualquer máquina com o .NET 10 instalado, **sem nenhuma configuração, chave ou conta
externa**. Os dados ficam em memória, e o login com Google e a notificação push têm um modo simulado que
entra sozinho (veja [Abordagem adotada no estudo de caso](#abordagem-adotada-no-estudo-de-caso)).

## Sumário

- [Sobre o sistema](#sobre-o-sistema)
- [Abordagem adotada no estudo de caso](#abordagem-adotada-no-estudo-de-caso)
- [Pré-requisitos](#pré-requisitos)
- [Como executar](#como-executar)
- [Acesso ao sistema](#acesso-ao-sistema)
- [Roteiro de teste](#roteiro-de-teste)
- [Testes automatizados](#testes-automatizados)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Clean Code, SOLID e padrões de projeto](#clean-code-solid-e-padrões-de-projeto)
- [API](#api)
- [Configurações opcionais: Google e Firebase reais](#configurações-opcionais-google-e-firebase-reais)
- [Decisões e limitações](#decisões-e-limitações)
- [Solução de problemas](#solução-de-problemas)

## Sobre o sistema

Uma rede de lojas franqueadas é abastecida por um único centro de distribuição, o **hub**. Hoje a
expedição é controlada em planilha e por telefone: o caminhão sai sem que a ocupação seja conferida, e a
loja só sabe que a carga chegou quando o caminhão encosta na porta.

O sistema resolve isso assim:

1. O **operador** do hub cadastra os pedidos já aprovados das lojas.
2. O operador **monta a carga** escolhendo um caminhão e um critério de alocação. O sistema só coloca na
   carga os pedidos que cabem no caminhão, e recusa um caminhão que ainda esteja em outra carga.
3. O operador **despacha** a carga.
4. O **motorista** confirma a entrega em **cada loja** de destino.
5. A cada mudança, a **loja recebe uma notificação push**: pedido alocado, carga saiu para entrega e
   entrega confirmada.

A carga passa pelas situações **Criada → Alocada → Em Trânsito → Entregue**. Ela só fica Entregue quando
todas as lojas da carga foram atendidas.

Controle de estoque, compra de produtos e cálculo de frete estão **fora** do escopo.

## Abordagem adotada no estudo de caso

O objetivo deste estudo de caso é **apresentar código que respeite o Clean Code, os princípios SOLID e a
aplicação de padrões de projeto GoF**. Para manter o foco nisso, três partes do sistema foram resolvidas
de forma simplificada, **de propósito**, apenas no nível necessário para satisfazer o escopo do estudo de
caso:

| Parte | O que foi feito | O que não foi feito |
|---|---|---|
| **Persistência** | Os dados ficam **em memória**, em repositórios que implementam as interfaces da camada de Aplicação | Não há banco de dados nem persistência entre execuções |
| **Login com Google** | **Simulado** por padrão, com uma conta de demonstração para cada perfil. O login real pelo Google OAuth também foi implementado, por um Adapter, e é ligado por configuração | O login real não vem ativado, porque exige credenciais que não podem ser publicadas |
| **Notificação push** | **Simulada** por padrão: os avisos aparecem na aba Notificações do operador. O envio real pelo Firebase Cloud Messaging também foi implementado, por um Adapter, e é ligado por configuração | O aplicativo da loja que recebe o push não faz parte do projeto |

Essas simplificações **não afetam o que está sendo avaliado** e mostram justamente o benefício dos
princípios aplicados:

- **Trocar a memória por um banco de dados** exigiria só novas classes na Infraestrutura, implementando
  as mesmas interfaces (`IRepositorioDeCargas`, `IRepositorioDePedidos` etc.). O Domínio, os casos de uso
  e a API não mudariam, pelo Princípio da Inversão de Dependência.
- **Trocar o simulado pelo real**, no login e no push, já é possível sem alterar nenhuma linha de código:
  o sistema escolhe a implementação pela configuração, porque os dois modos implementam a mesma interface
  (Adapter).
- Em troca, o projeto **roda em qualquer máquina sem configurar nada**, o que facilita a avaliação.

## Pré-requisitos

| Requisito | Observação |
|---|---|
| [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) | Confira com `dotnet --version`, que deve mostrar 10.x |
| Navegador | Qualquer navegador atual |
| IDE (opcional) | Visual Studio 2022 (17.14 ou mais novo), Visual Studio 2026, Rider ou VS Code com C# Dev Kit. A solução usa o formato `.slnx` |

Não é preciso banco de dados, Docker, conta Google nem conta Firebase.

## Como executar

### Pelo terminal

```bash
git clone https://github.com/brunosantanadasilva/brunosantana-cleancode-padroesdeprojeto.git
cd brunosantana-cleancode-padroesdeprojeto
dotnet run --project src/Expedicao.Web
```

Se preferir não usar o Git, baixe o ZIP pelo botão **Code → Download ZIP** do GitHub, extraia e rode o
`dotnet run` dentro da pasta extraída.

Quando o terminal mostrar `Now listening on: http://localhost:5263`, abra
**http://localhost:5263** no navegador.

Para parar, pressione `Ctrl+C` no terminal.

### Pelo Visual Studio

1. Abra o arquivo `Expedicao.slnx`.
2. Defina `Expedicao.Web` como projeto de inicialização.
3. Escolha o perfil **http** na barra de ferramentas e pressione `F5`. O navegador abre sozinho.

> **Use o perfil `http`.** O perfil `https` também funciona, mas abre em `https://localhost:7096` e
> exige o certificado de desenvolvimento do .NET (veja [Solução de problemas](#solução-de-problemas)).

## Acesso ao sistema

### Perfis

A tela inicial pergunta **"Como você quer entrar?"** e oferece dois botões. O perfil escolhido define o
que a pessoa pode fazer:

| Perfil | Área | O que faz |
|---|---|---|
| **Operador** | Central de Expedição | Cadastra pedidos aprovados, monta e despacha cargas, registra veículos e vê as notificações enviadas às lojas |
| **Motorista** | Área do Motorista | Vê as cargas em trânsito e confirma a entrega em cada loja |

A separação é garantida **na API**, e não só na tela:

| Situação | Resposta |
|---|---|
| Sem login | `401 Unauthorized` |
| Perfil tentando usar a área do outro (por exemplo, o operador confirmando entrega) | `403 Forbidden` |

Para trocar de perfil, clique em **Sair** e entre pelo outro botão.

### Login com Google: real ou simulado

O sistema escolhe o modo de login sozinho, ao iniciar:

| Situação | Modo | O que acontece ao clicar em "Entrar como …" |
|---|---|---|
| **Sem** credenciais do Google configuradas (o padrão de quem baixa o projeto) | **Simulado** | Entra direto no perfil escolhido, sem ir ao Google |
| **Com** `ClientId` e `ClientSecret` configurados | **Real** | Redireciona para a página de login do Google; a pessoa entra com a própria conta, e o perfil escolhido fica gravado junto com a identidade |

> **No modo simulado não existe usuário nem senha.** Basta clicar em **Entrar como Operador** ou
> **Entrar como Motorista**. O sistema cria a sessão na hora, com uma identidade fictícia fixa no código
> (`LoginGoogleSimulado`), só para a tela ter um nome para mostrar e para imitar o que o login real do
> Google entrega:
>
> | Perfil | Nome exibido | E-mail (fictício) |
> |---|---|---|
> | Operador | Operador de expedição (demonstração) | operador@example.com |
> | Motorista | Motorista (demonstração) | motorista@example.com |
>
> Esses e-mails usam o domínio `example.com`, reservado para exemplos. Não são contas reais, ninguém
> faz login com eles, e o sistema nunca envia nada para eles.

As credenciais do Google do autor **não estão no repositório**, porque são segredos. Por isso quem baixa o
projeto sempre começa no modo simulado. O login real foi implementado e testado na máquina do autor; para
ativá-lo em outra máquina, veja [Configurações opcionais](#configurações-opcionais-google-e-firebase-reais).

### Notificação push: real ou simulada

| Situação | Modo | Onde aparecem os avisos |
|---|---|---|
| **Sem** credencial do Firebase (o padrão) | **Simulado** | Na aba **Notificações** do operador, com filtro por loja, e no log do terminal |
| **Com** a credencial do Firebase configurada | **Real** | No aparelho registrado de cada loja, pelo Firebase Cloud Messaging |

### Particularidades do estudo de caso

- **A loja não é usuária do sistema.** No estudo de caso aprovado, quem usa o sistema são os operadores e
  os motoristas; a loja só **recebe** o push. Por isso não existe login de loja: no modo simulado, a aba
  Notificações do operador funciona como uma "caixa de saída" que mostra o que cada loja receberia.
- **Não há cadastro de usuários.** O perfil é escolhido na entrada, pelo botão. Cadastrar usuários foge
  do escopo de logística do estudo de caso.
- **O motorista vê todas as cargas em trânsito**, e não apenas as suas, porque não há cadastro de
  motoristas.
- **Os dados ficam em memória.** Cada execução começa com os mesmos dados de exemplo, e tudo o que for
  feito se perde ao parar o sistema.

### Dados de exemplo

| Tipo | Dados |
|---|---|
| Lojas | Loja Centro (prioridade Alta), Loja Zona Norte (Média), Loja Zona Sul (Baixa) |
| Veículos | RJB4E21, caminhão grande (14.000 kg); RJP7C03, caminhão pequeno (3.500 kg) |
| Pedidos aprovados | Centro: 1.200 kg e 400 kg · Zona Norte: 800 kg e 3.100 kg · Zona Sul: 2.500 kg e 950 kg |

## Roteiro de teste

Um roteiro curto que passa por todas as regras.

**1. Entre como Operador.**

- Em **Pedidos**, cadastre um pedido, por exemplo de 700 kg para a Loja Zona Norte. Ele entra como
  **Aprovado**.
- Em **Cargas**, escolha o **caminhão pequeno** e o critério **Lojas prioritárias primeiro**, e clique em
  **Montar e alocar**. Entram primeiro os pedidos da Loja Centro, depois os da Zona Norte, até o limite de
  3.500 kg; o que não cabe continua Aprovado para a próxima carga. A carga fica **Alocada**.
- Em **Veículos**, o caminhão pequeno aparece **Em uso**. Na aba Cargas, ele aparece desabilitado na
  escolha do caminhão.
- Em **Notificações**, cada loja da carga recebeu "Seu pedido foi alocado na carga …", um aviso por loja.
- Em **Cargas**, clique em **Despachar**. A carga fica **Em Trânsito**, e as lojas recebem "A carga … saiu
  para entrega".
- Clique em **Sair**.

**2. Entre como Motorista.**

- Em **Entregas**, aparece a carga com uma linha por loja. Clique em **Confirmar entrega** na primeira
  loja: a loja fica Entregue, mas a carga **continua Em Trânsito**, porque falta outra loja.
- Confirme a última loja. A carga sai da lista.
- Clique em **Sair**.

**3. Entre de novo como Operador.**

- Em **Cargas**, a carga está **Entregue**.
- Em **Veículos**, o caminhão pequeno voltou a ficar **Livre**.
- Em **Notificações**, cada loja recebeu "O motorista confirmou a entrega da carga …".

**Regras que dá para provocar:**

| Tente | Resultado |
|---|---|
| Montar outra carga com um caminhão Em uso (pela API) | Recusado: "O veículo … já está em uma carga que ainda não foi entregue." |
| Montar uma carga quando nenhum pedido aprovado cabe no caminhão | Recusado: "Não há pedidos disponíveis que caibam no veículo escolhido." |
| Cadastrar pedido com peso zero ou negativo | Recusado |
| Registrar veículo sem placa | Recusado |
| Como operador, chamar `POST /api/entregas/...` | `403 Forbidden` |

## Testes automatizados

```bash
dotnet test
```

São 31 testes xUnit, todos passando:

| Arquivo | Testes | O que prova |
|---|---|---|
| `FabricaDeVeiculoTestes` | 4 | Cada fábrica cria o caminhão certo, com a capacidade certa; a placa é obrigatória |
| `CargaTestes` | 16 | As situações de Criada a Entregue; a carga só fica Entregue quando todas as lojas foram atendidas; entregas inválidas são recusadas; a capacidade é respeitada; o caminhão fica em uso até a última entrega |
| `AlocacaoTestes` | 5 | Cada estratégia ordena do seu jeito; o critério muda a carga montada; caminhão em uso é recusado sem reservar pedidos |
| `RepositorioDeCargasComAvisoTestes` | 6 | Cada loja é avisada ao alocar, ao despachar e na sua entrega, uma vez só e sem repetir |

## Estrutura do projeto

```text
Expedicao.slnx
├── src/
│   ├── Compartilhado/              Núcleo comum: IEntidade e exceções base
│   ├── Expedicao.Dominio/          Regras de negócio: Carga, Pedido, Loja, Veículo, estados, estratégias
│   ├── Expedicao.Aplicacao/        Casos de uso, portas (interfaces) e aviso às lojas
│   ├── Expedicao.Infraestrutura/   Repositórios em memória e notificadores (Firebase e simulado)
│   └── Expedicao.Web/              API, tela (wwwroot), login, perfis e composição
└── tests/
    └── Expedicao.Testes/           Testes xUnit
```

As referências entre os projetos vão num só sentido, e o compilador impede o caminho inverso:

```text
Expedicao.Web ──► Expedicao.Aplicacao ──► Expedicao.Dominio ──► Compartilhado
      │                    ▲
      └──► Expedicao.Infraestrutura (implementa as portas da Aplicação)
```

O Domínio não conhece nenhum pacote externo. Os SDKs do Firebase e do Google só aparecem na
Infraestrutura e na Web.

## Clean Code, SOLID e padrões de projeto

### Padrões GoF aplicados

| Padrão | Tipo | Onde | Para quê |
|---|---|---|---|
| Factory Method | Criacional | `Dominio/Veiculos/FabricaDeVeiculo.cs` | Cada fábrica cria o seu caminhão; o caso de uso nunca escreve `new CaminhaoGrande` |
| Adapter | Estrutural | `Infraestrutura/Notificacoes/NotificadorFirebase.cs`, `Web/Login/Operadores.cs` | Traduz "avisar a loja" para o SDK do Firebase, e o usuário do Google para `IOperadorAtual` |
| Decorator | Estrutural | `Aplicacao/Avisos/RepositorioDeCargasComAviso.cs` | Acrescenta o aviso às lojas ao salvar a carga, sem alterar os casos de uso |
| State | Comportamental | `Dominio/Cargas/Estados/` | Cada situação da carga só permite o que lhe cabe |
| Strategy | Comportamental | `Dominio/Alocacao/` | Critério de alocação escolhido pelo operador: por peso ou por prioridade da loja |
| Template Method | Comportamental | `Aplicacao/CasosDeUso/MovimentacaoDeCarga.cs`, `Web/Login/ModoDeLogin.cs` | Roteiro comum de despachar e confirmar entrega; os dois modos de login |

### Regras de Clean Code seguidas no código

- Nomes do domínio, em português, com a unidade no nome (`PesoKg`, `CapacidadeKg`).
- Métodos curtos: o maior tem 11 linhas.
- No máximo 2 parâmetros por método. Quando são necessários mais dados, eles viajam num objeto de
  parâmetro (`SolicitacaoDeMontagem`, `ConfirmacaoDeEntrega`).
- No máximo um nível de aninhamento.
- Nenhum comentário no código-fonte: os nomes explicam a intenção.
- `switch` por tipo trocado por dicionários e polimorfismo (catálogo de fábricas, catálogo de
  estratégias, tabela de avisos).
- Refatoração "substituir código de tipo por classe" (Fowler) em `SituacaoDoPedido`.

## API

Todas as rotas ficam sob `/api` e exigem login. A tela usa essa mesma API.

### Login

| Método | Rota | Descrição |
|---|---|---|
| GET | `/login?perfil=Operador` ou `/login?perfil=Motorista` | Entra com o perfil (simulado ou Google) |
| GET | `/logout` | Sai |
| GET | `/api/operador` | Nome, e-mail e perfil de quem está logado |

### Perfil Operador

| Método | Rota | Corpo | Descrição |
|---|---|---|---|
| GET | `/api/lojas` | | Lista as lojas |
| PUT | `/api/lojas/{lojaId}/dispositivo` | `{ "identificador": "..." }` | Registra o aparelho da loja para o push real |
| GET | `/api/pedidos` | | Lista os pedidos |
| POST | `/api/pedidos` | `{ "lojaId": "...", "pesoKg": 700 }` | Cadastra um pedido aprovado |
| GET | `/api/veiculos` | | Lista os veículos, com `emUso` |
| POST | `/api/veiculos` | `{ "tipo": "CaminhaoGrande", "placa": "ABC1D23" }` | Registra um veículo (`CaminhaoGrande` ou `CaminhaoPequeno`) |
| GET | `/api/cargas` | | Lista as cargas |
| GET | `/api/cargas/{cargaId}` | | Detalha uma carga, com o histórico de situações |
| POST | `/api/cargas` | `{ "veiculoId": "...", "criterio": "PorPeso" }` | Monta e aloca uma carga (`PorPeso` ou `PorPrioridadeDaLoja`) |
| POST | `/api/cargas/{cargaId}/despacho` | | Despacha a carga |
| GET | `/api/avisos` | | Avisos do push simulado |

### Perfil Motorista

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/entregas` | Cargas em trânsito, com as paradas e o que já foi entregue |
| POST | `/api/entregas/{cargaId}/lojas/{lojaId}` | Confirma a entrega naquela loja |

As regras de negócio violadas respondem `422`, com a mensagem no campo `detail`. Um recurso
inexistente responde `404`.

## Configurações opcionais: Google e Firebase reais

Nada disto é necessário para executar e avaliar o projeto. As credenciais ficam **fora do código**, no
`user-secrets` do .NET, que é lido quando o sistema roda em ambiente **Development** (o padrão do
`dotnet run` e do Visual Studio).

### Login real com Google

1. No [Google Cloud Console](https://console.cloud.google.com/), crie um projeto e configure a **tela de
   consentimento OAuth**. Em modo "Testando", adicione como **usuários de teste** as contas Google que
   vão entrar.
2. Crie um **ID do cliente OAuth** do tipo **Aplicativo da Web**, com o URI de redirecionamento
   autorizado `http://localhost:5263/signin-google`.
3. Grave as duas credenciais, na pasta do repositório:

   ```bash
   dotnet user-secrets set "Autenticacao:Google:ClientId" "<client-id>" --project src/Expedicao.Web
   dotnet user-secrets set "Autenticacao:Google:ClientSecret" "<client-secret>" --project src/Expedicao.Web
   ```

4. Rode de novo. Os botões de entrada passam a levar para o Google.

O modo real só é ligado quando **as duas** credenciais estão preenchidas; com uma só, o sistema continua
no simulado. Para voltar ao simulado, use `dotnet user-secrets clear --project src/Expedicao.Web`.

### Push real com Firebase

1. No [console do Firebase](https://console.firebase.google.com/), crie um projeto e baixe a chave da
   **conta de serviço** (arquivo JSON), em Configurações do projeto → Contas de serviço.
2. Aponte para o arquivo:

   ```bash
   dotnet user-secrets set "Push:Firebase:ArquivoDeCredencial" "C:\caminho\chave-firebase.json" --project src/Expedicao.Web
   ```

3. Registre o identificador do aparelho de cada loja com `PUT /api/lojas/{lojaId}/dispositivo`.

Com o Firebase ativo, os avisos vão para os aparelhos, e por isso a aba **Notificações** do operador fica
vazia: ela só mostra os avisos simulados.

## Decisões e limitações

| Ponto | Situação |
|---|---|
| Dados em memória | Escolha consciente, por se tratar de um estudo de caso focado em Clean Code, SOLID e padrões (veja [Abordagem adotada](#abordagem-adotada-no-estudo-de-caso)). Trocar por um banco exigiria só novas classes na Infraestrutura |
| Login Google | Real implementado e testado na máquina do autor; simulado nas demais, porque a chave secreta não é publicada |
| Push Firebase | Envio pelo servidor implementado. O aplicativo da loja que registra o aparelho no Firebase não faz parte do projeto, e o push real não foi testado com um aparelho |
| Perfis | Escolhidos na entrada, sem cadastro de usuários; não há controle de quem pode escolher cada perfil |

## Solução de problemas

| Problema | Solução |
|---|---|
| `dotnet` não é reconhecido, ou o erro `NETSDK1045` sobre .NET 10 | Instale o [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) e abra um novo terminal |
| A porta 5263 já está em uso | Rode em outra porta: `dotnet run --project src/Expedicao.Web --urls http://localhost:5080`. Com o login Google real, a porta precisa ser a 5263, a do URI cadastrado no Google |
| Aviso de certificado no perfil `https` | Use o perfil `http`, ou confie no certificado de desenvolvimento com `dotnet dev-certs https --trust` |
| A tela mostra uma versão antiga depois de atualizar o código | Recarregue sem cache: `Ctrl+F5` |
| O Google mostra "Acesso bloqueado" ou `redirect_uri_mismatch` | Confira se a conta está nos usuários de teste e se o URI de redirecionamento é exatamente `http://localhost:5263/signin-google` |
| Os dados sumiram | É o esperado: os dados ficam em memória e voltam ao exemplo a cada execução |
