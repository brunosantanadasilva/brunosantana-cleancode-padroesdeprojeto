const INTERVALO_DE_ATUALIZACAO_MS = 3000;

const acoesDaCarga = {
  "Alocada": { rotulo: "Despachar", caminho: "despacho" }
};

const elemento = (id) => document.getElementById(id);

async function chamarApi(caminho, opcoes = {}) {
  const resposta = await fetch(`/api/${caminho}`, {
    headers: { "Content-Type": "application/json" },
    ...opcoes
  });
  if (resposta.status === 401) throw new Error("NAO_AUTENTICADO");
  if (!resposta.ok) throw new Error((await resposta.json()).detail);
  return resposta.json();
}

const enviar = (caminho, corpo) =>
  chamarApi(caminho, { method: "POST", body: JSON.stringify(corpo) });

function mostrarErro(mensagem) {
  const aviso = elemento("erro");
  aviso.textContent = mensagem;
  aviso.hidden = !mensagem;
}

const linha = (...celulas) => `<tr>${celulas.map((celula) => `<td>${celula}</td>`).join("")}</tr>`;

function botaoDaCarga(carga) {
  const acao = acoesDaCarga[carga.situacao];
  return acao ? `<button data-id="${carga.id}" data-acao="${acao.caminho}">${acao.rotulo}</button>` : "";
}

function mostrarContador(id, total) {
  const contador = elemento(id);
  contador.textContent = total;
  contador.hidden = total === 0;
}

async function carregarLojas() {
  const lojas = await chamarApi("lojas");
  elemento("lojas").innerHTML = lojas
    .map((loja) => `<option value="${loja.id}">${loja.nome} (prioridade ${loja.prioridade})</option>`)
    .join("");
  elemento("filtro-de-loja").innerHTML += lojas
    .map((loja) => `<option value="${loja.id}">${loja.nome}</option>`)
    .join("");
}

async function carregarPedidos() {
  const pedidos = await chamarApi("pedidos");
  elemento("pedidos").innerHTML = pedidos
    .map((pedido) => linha(pedido.loja, pedido.pesoKg, pedido.situacao))
    .join("");
}

async function carregarCargas() {
  const cargas = await chamarApi("cargas");
  elemento("cargas").innerHTML = cargas
    .map((carga) => linha(
      carga.codigo,
      carga.veiculo?.placa ?? "-",
      `${carga.pesoTotalKg} / ${carga.veiculo?.capacidadeKg ?? "-"} kg`,
      carga.situacao,
      botaoDaCarga(carga)))
    .join("");
}

const situacaoDoVeiculo = (veiculo) => (veiculo.emUso ? "Em uso" : "Livre");

const opcaoDeVeiculo = (veiculo) =>
  `<option value="${veiculo.id}" ${veiculo.emUso ? "disabled" : ""}>` +
  `${veiculo.placa} - ${veiculo.modelo} (${situacaoDoVeiculo(veiculo).toLowerCase()})</option>`;

const primeiraOpcaoLivre = (lista) => [...lista.options].findIndex((opcao) => !opcao.disabled);

function preencherMantendoAEscolha(lista, opcoes) {
  const escolhido = lista.value;
  lista.innerHTML = opcoes;
  lista.value = escolhido;
  if (lista.selectedOptions[0]?.disabled ?? true) lista.selectedIndex = primeiraOpcaoLivre(lista);
}

async function carregarVeiculos() {
  const veiculos = await chamarApi("veiculos");
  elemento("veiculos").innerHTML = veiculos
    .map((veiculo) => linha(veiculo.placa, veiculo.modelo, veiculo.capacidadeKg, situacaoDoVeiculo(veiculo)))
    .join("");
  preencherMantendoAEscolha(elemento("opcoes-de-veiculo"), veiculos.map(opcaoDeVeiculo).join(""));
}

function daLojaFiltrada(aviso) {
  const lojaFiltrada = elemento("filtro-de-loja").value;
  return !lojaFiltrada || aviso.lojaId === lojaFiltrada;
}

async function carregarAvisos() {
  const avisos = (await chamarApi("avisos")).filter(daLojaFiltrada);
  elemento("avisos").innerHTML = avisos
    .map((aviso) => `<li><strong>${aviso.loja}</strong> - ${aviso.mensagem}</li>`)
    .join("");
  mostrarContador("total-de-avisos", avisos.length);
}

function paradaDaEntrega(carga, parada) {
  const acao = parada.entregue
    ? "Entregue"
    : `<button data-carga="${carga.id}" data-loja="${parada.lojaId}">Confirmar entrega</button>`;
  return linha(parada.loja, acao);
}

function cartaoDaEntrega(carga) {
  const paradas = carga.paradas.map((parada) => paradaDaEntrega(carga, parada)).join("");
  return `<article class="entrega">
    <h3>Carga ${carga.codigo} · ${carga.veiculo.placa}</h3>
    <table><thead><tr><th>Loja</th><th></th></tr></thead><tbody>${paradas}</tbody></table>
  </article>`;
}

async function carregarEntregas() {
  const cargas = await chamarApi("entregas");
  elemento("entregas").innerHTML = cargas.length
    ? cargas.map(cartaoDaEntrega).join("")
    : `<p class="nota">Nenhuma carga em trânsito no momento.</p>`;
}

const perfis = {
  "Operador": {
    area: "Central de Expedição",
    preparar: carregarLojas,
    atualizar: () => Promise.all([carregarPedidos(), carregarCargas(), carregarVeiculos(), carregarAvisos()])
  },
  "Motorista": {
    area: "Área do Motorista",
    preparar: async () => {},
    atualizar: carregarEntregas
  }
};

let perfilAtual;

const atualizarPainel = () => perfilAtual.atualizar();

async function executar(acao) {
  mostrarErro("");
  await acao().catch((erro) => mostrarErro(erro.message));
  await atualizarPainel().catch((erro) => mostrarErro(erro.message));
}

function abrirAba(botaoDaAba) {
  document.querySelectorAll(".abas button").forEach((botao) => {
    const estaAtiva = botao === botaoDaAba;
    botao.classList.toggle("ativa", estaAtiva);
    elemento(botao.dataset.aba).hidden = !estaAtiva;
  });
}

function ligarAbas() {
  document.querySelectorAll(".abas button").forEach((botao) =>
    botao.addEventListener("click", () => abrirAba(botao)));
}

function ligarFormulario(id, aoEnviar) {
  elemento(id).addEventListener("submit", (evento) => {
    evento.preventDefault();
    executar(() => aoEnviar(Object.fromEntries(new FormData(evento.target))));
  });
}

function ligarEventos() {
  ligarAbas();
  elemento("filtro-de-loja").addEventListener("change", () => carregarAvisos());

  ligarFormulario("form-pedido", (dados) => enviar("pedidos", { ...dados, pesoKg: Number(dados.pesoKg) }));
  ligarFormulario("form-carga", (dados) => enviar("cargas", dados));
  ligarFormulario("form-veiculo", (dados) => enviar("veiculos", dados));

  elemento("cargas").addEventListener("click", (evento) => {
    const { id, acao } = evento.target.dataset;
    if (id) executar(() => enviar(`cargas/${id}/${acao}`, {}));
  });

  elemento("entregas").addEventListener("click", (evento) => {
    const { carga, loja } = evento.target.dataset;
    if (carga) executar(() => enviar(`entregas/${carga}/lojas/${loja}`, {}));
  });
}

function mostrarSomenteOPerfil(perfil) {
  document.querySelectorAll("[data-modulo]").forEach((item) => {
    item.hidden = item.dataset.modulo !== perfil;
  });
  abrirAba(document.querySelector(`.abas button[data-modulo="${perfil}"]`));
}

function mostrarArea(area) {
  elemento("area").textContent = `· ${area}`;
  elemento("area").hidden = false;
  document.title = `${area} · Expedição de Cargas`;
}

function mostrarOperador(operador) {
  mostrarArea(perfilAtual.area);
  elemento("operador").innerHTML = `${operador.nome} <a href="/logout">Sair</a>`;
  elemento("painel").hidden = false;
  mostrarSomenteOPerfil(operador.perfil);
}

function pedirEntrada() {
  elemento("entrada").hidden = false;
}

async function entrarNoPerfil(operador) {
  perfilAtual = perfis[operador.perfil];
  if (!perfilAtual) return pedirEntrada();

  mostrarOperador(operador);
  ligarEventos();
  await perfilAtual.preparar();
  await atualizarPainel();
  setInterval(atualizarPainel, INTERVALO_DE_ATUALIZACAO_MS);
}

async function iniciar() {
  try {
    await entrarNoPerfil(await chamarApi("operador"));
  } catch (erro) {
    erro.message === "NAO_AUTENTICADO" ? pedirEntrada() : mostrarErro(erro.message);
  }
}

iniciar();
