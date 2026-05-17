#  Simulador de Física — Cinemática & Dinâmica

> Projeto académico desenvolvido no âmbito das unidades curriculares de **Física** e **Programação e Algoritmos**  
> Licenciatura em Engenharia Informática — IADE, 2025/2026

---

##  Descrição

Aplicação de consola desenvolvida em **C#** que simula movimentos físicos num espaço bidimensional (x, y).  
Suporta simulações de **Cinemática** (MRU, MRUV, Lançamento de Projéteis, Queda de Graves) e **Dinâmica** (Forças resultantes via 2ª Lei de Newton), com campo gravítico opcional de 9,80 m/s².

---

##  Arquitetura — Padrão MVC

O projeto segue estritamente o padrão **Model-View-Controller**, com separação total entre dados, lógica e apresentação.

```
SimuladorFisica/
├── Models/
│   ├── Particle.cs            → Entidade partícula (posição, velocidade, aceleração, massa, forças)
│   ├── Force.cs               → Entidade força (Fx, Fy)
│   └── SimulationProject.cs   → Entidade projeto (nome, estado, gravidade, partículas)
│
├── Data/
│   └── ProjectRepository.cs   → Repositório de projetos (camada de dados)
│
├── Controllers/
│   ├── ProjectController.cs       → Lógica dos comandos RPJ, LPJ, SPJ
│   ├── ParticleController.cs      → Lógica dos comandos RP, RF, LP, TG
│   └── SimulationController.cs    → Lógica física dos comandos SMC e SMD
│
├── Views/
│   ├── ProjectView.cs         → Output relacionado com projetos
│   ├── ParticleView.cs        → Output relacionado com partículas
│   └── SimulationView.cs      → Output das simulações
│
└── Program.cs                 → Ponto de entrada — dispatcher de comandos
```

### Responsabilidades por camada

| Camada | Responsabilidade |
|---|---|
| **Models** | Guardam os dados. Sem lógica nem output. |
| **Data** | Único ponto de acesso e armazenamento dos projetos. |
| **Controllers** | Validam inputs, executam lógica, coordenam Models e Views. |
| **Views** | Apenas fazem `Console.WriteLine`. Não tomam decisões. |
| **Program.cs** | Lê comandos, divide por tokens, despacha para o controller correto. |

---

##  Decisões Técnicas

### Estruturas de Dados

- **`Dictionary<string, SimulationProject>`** — acesso a projetos por nome em **O(1)**
- **`Dictionary<string, Particle>`** — acesso a partículas por nome em **O(1)**
- **`List<string>`** auxiliar no repositório para preservar a **ordem de inserção** (listagem de projetos)
- **`List<Force>`** em cada partícula para suportar zero ou múltiplas forças

### Complexidade

| Operação | Complexidade |
|---|---|
| Registar/Selecionar projeto | O(1) |
| Registar partícula | O(1) |
| Registar força | O(1) |
| Listar partículas (ordenado) | O(n log n) |
| Simulação cinemática | O(p × i) — p partículas, i iterações |
| Simulação dinâmica | O(f + i) — f forças, i iterações |

---

##  Física Implementada

### Simulação Cinemática (SMC)

Aplica as equações cinemáticas clássicas para cada instante de tempo `t`:

```
x(t) = x₀ + vx₀·t + ½·ax·t²
y(t) = y₀ + vy₀·t + ½·ay·t²

vx(t) = vx₀ + ax·t
vy(t) = vy₀ + ay·t
```

- A aceleração efetiva em y inclui `-9,80 m/s²` se a gravidade estiver ativa
- O deslocamento em cada intervalo é calculado como a distância euclidiana entre a posição atual e a posição no passo anterior
- Todas as partículas do projeto são simuladas, ordenadas alfabeticamente

### Simulação Dinâmica (SMD)

Aplica a **2ª Lei de Newton** para determinar a aceleração a partir das forças:

```
Fres = F₁ + F₂ + ... + Fₙ  [+ Fg = m·(-9,80) se gravidade ativa]

a = Fres / m
```

A aceleração resultante é então usada nas mesmas equações cinemáticas do SMC.

---

##  Comandos Disponíveis

| Comando | Descrição |
|---|---|
| `RPJ <nome>` | Registar novo projeto |
| `LPJ` | Listar todos os projetos |
| `SPJ <nome>` | Selecionar projeto ativo |
| `RP <nome> px py vx vy ax ay massa` | Registar partícula |
| `RF <nome> fx fy` | Associar força a uma partícula |
| `LP` | Listar partículas do projeto ativo |
| `TG ON\|OFF` | Ativar/desativar campo gravítico |
| `SMC <duração> <passo>` | Executar simulação cinemática |
| `SMD <partícula> <duração> <passo>` | Executar simulação dinâmica |
| `Exit` | Terminar o programa |

---

##  Como Executar

### Pré-requisitos
- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) ou superior

### Passos

```bash
# Clonar o repositório
git clone https://github.com/utilizador/SimuladorFisica.git

# Entrar na pasta do projeto
cd SimuladorFisica/SimuladorFisica

# Compilar e executar
dotnet run
```

### Exemplo de sessão

```
RPJ ProjetoA
Projeto registado com sucesso.

SPJ ProjetoA
Projeto ProjetoA selecionado com sucesso.

RP p1 0 0 10 5 0 0 2
Partícula p1 registada com sucesso.

TG ON
Gravidade ativada (g = 9.80 m/s^2).

SMC 1.0 0.5
Simulação cinemática iniciada.
Tempo total: 1.00s
Passo: 0.50s
Número de iterações: 2
...

Exit
Programa terminado com sucesso!
```

---

##  Fluxo de um Comando (exemplo: `RP p1 0 0 10 5 0 0 2`)

```
Program.cs          →  divide a string em tokens ["RP", "p1", "0", "0", ...]
                    →  switch "RP" → particleController.RegisterParticle(tokens)

ParticleController  →  valida número de argumentos (9 obrigatórios)
                    →  verifica projeto ativo no repositório
                    →  verifica nome duplicado
                    →  faz parse dos doubles (InvariantCulture)
                    →  valida massa > 0
                    →  cria new Particle(...) e adiciona ao Dictionary

ParticleView        →  Console.WriteLine("Partícula p1 registada com sucesso.")
```

---

##  Bibliografia

**Programação e Algoritmos**
- Cormen, T., & Leiserson, C. (2009). *Introduction to Algorithms* (3rd ed.). MIT Press.
- Rocha, A. (2014). *Análise da Complexidade de Algoritmos*. FCA.

**Física**
- Halliday, D., Resnick, R., & Walker, J. (2022). *Fundamentals of Physics* (12th ed.). Wiley.
- Tipler, P., Mosca, G. (2009). *Física*, vol. I, II, 6ª Ed. LTC.

---

##  Grupo de Trabalho

Projeto realizado no 2º semestre de 2025/2026 — grupo de 1 elemento.

---

*IADE — Creating Creators*
