# Little Busters! English Edition (Steam) — Tradução PT-BR

![Edição](https://img.shields.io/badge/Edi%C3%A7%C3%A3o-Steam%20Completa%20(Todas%20as%20Rotas%20%2B%20Refrain%20%2B%20EX)-1b2838?style=flat-square&logo=steam)
![Idioma](https://img.shields.io/badge/Idioma-Portugu%C3%AAs%20(BR)-009c3b?style=flat-square)
![Progresso](https://img.shields.io/badge/Roteiros-102.600%2F102.600%20(100.0%25)-brightgreen?style=flat-square)
![Plataforma](https://img.shields.io/badge/Plataforma-Windows-0078d6?style=flat-square)

Patch de tradução feita por fãs para **Português do Brasil (PT-BR)** da edição **Steam** de ***Little Busters! English Edition*** (Key / VisualArt's — motor LucaSystem).

---

## O que está traduzido (e o que não está)

| Parte do jogo | Status | Detalhes |
| :--- | :---: | :--- |
| **História principal, todas as rotas, Refrain e rotas EX** | ✅ **100%** | Todas as **102.600 linhas** de todos os **110 roteiros** traduzidas com contexto, gênero correto dos personagens e honoríficos. |
| **Escolhas (SELECT) e diálogos dos minigames** | ✅ **100%** | Todas as escolhas de rota, eventos de beisebol e diálogos de batalha incluídos. |
| **Acentos e `ç` no jogo** | ✅ **Nativos** | O `FONT.PAK` original do jogo já possui nativamente **23 dos 24 acentos do português e `ç`** (`á à â ã é ê í ó ô õ ç Á À Â Ã É Ê Í Ó Ô Õ Ú Ç ― …`); apenas o `ú` minúsculo é exibido como `u` para não precisar modificar o `FONT.PAK`. |
| **Menus, configurações e interface** | ❌ **Em inglês** | Os textos das telas de configuração ficam compilados dentro de `LITBUS_WIN32.exe` e os botões da tela inicial são imagens (`PARTS.PAK` / `SYSCG.PAK`), mantidos originais por segurança. |

---

## Como instalar (passo a passo)

### Pré-requisitos
1. Possuir uma cópia original de ***Little Busters! English Edition*** instalada pela **Steam** (Windows).
2. Ter o **[Node.js](https://nodejs.org/)** instalado (versão **18 ou superior** — baixe a versão **LTS**).

### Instalação fácil (1 clique no Windows)

1. Baixe a versão mais recente na aba **[Releases](../../releases)** (ou clique em **`<> Code` → `Download ZIP`**) e extraia em qualquer pasta.
2. **Feche o jogo** caso esteja aberto.
3. Dê um **duplo clique** em **`Instalar-Traducao.bat`**.
4. Aguarde a mensagem **`Instalação concluída com sucesso!`** e pressione qualquer tecla.
5. Abra o jogo normalmente pela **Steam** (certifique-se de que o idioma no menu esteja em **English**).

> O instalador detecta automaticamente a pasta da Steam, valida o SHA-256 original, faz **backup automático** de `files\SCRIPT.PAK` em `.ptbr-steam-backup` e recalcula todos os **38.167 saltos de bytecode** sem modificar `LITBUS_WIN32.exe` nem `FONT.PAK`.

### Instalação manual (pasta personalizada)

```powershell
node install.mjs install --game "E:\SteamLibrary\steamapps\common\Little Busters! English Edition"
```

Outros comandos:
```powershell
node install.mjs verify   # Verifica integridade da instalação
node install.mjs restore  # Restaura 100% o SCRIPT.PAK original da Steam
```

---

## Como desinstalar / voltar ao original

- **Opção 1 (1 clique):** Feche o jogo e dê duplo clique em **`Restaurar-Original.bat`**.
- **Opção 2 (pela Steam):** Botão direito no jogo → **Propriedades** → **Arquivos Instalados** → **Verificar integridade dos arquivos**.

---

## Contribuições e Aviso Legal

Todos os roteiros traduzidos (EN + PT-BR, com acentuação completa em UTF-8) estão em [`translations/`](./translations/) e o glossário em [`glossary.json`](./glossary.json). Pull Requests e revisões são muito bem-vindos!

Projeto de fãs sem fins lucrativos. **Nenhum executável, áudio, imagem ou arquivo original protegido do jogo é distribuído neste repositório.** Todos os direitos sobre *Little Busters!* pertencem à **Key / VisualArt's / Prototype**.
