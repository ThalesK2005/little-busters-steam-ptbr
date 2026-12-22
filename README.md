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

## Como instalar (super simples — não precisa instalar nada extra!)

### Pré-requisitos
- Possuir uma cópia original de ***Little Busters! English Edition*** instalada pela **Steam** (Windows 10/11).
- **Não precisa instalar Node.js, Python nem nenhum programa extra!**

### Passo a passo (Instalador gráfico `.exe`)

1. Vá na aba **[Releases](../../releases)** à direita (ou clique na versão mais recente) e baixe o arquivo **`.zip`**.
2. Extraia **todo o conteúdo do `.zip`** para qualquer pasta do seu PC (por exemplo, Área de Trabalho ou Downloads).
3. **Feche o jogo** caso ele esteja aberto.
4. Dê um **duplo clique** em **`Instalar-LittleBusters-PTBR.exe`**.
   - *(Se o Windows SmartScreen mostrar aviso por ser um executável de fãs sem assinatura paga, clique em **"Mais informações"** → **"Executar assim mesmo"**. O código-fonte completo está aberto em [`installer-src/Installer.cs`](./installer-src/Installer.cs) para conferência!)*
5. O instalador já **detecta sua pasta da Steam automaticamente** (se estiver em outro lugar, clique em **"Procurar..."**).
6. Clique no botão azul **"Instalar Tradução PT-BR"**, aguarde concluir e abra o jogo normalmente pela **Steam** (mantenha o idioma do jogo em **English**).

> O instalador valida o SHA-256 original, faz **backup automático** de `files\SCRIPT.PAK` em `.ptbr-steam-backup` e recalcula todos os **38.167 saltos de bytecode** sem modificar `LITBUS_WIN32.exe` nem `FONT.PAK`.

---

## Como desinstalar / voltar ao original

- **Opção 1 (pelo instalador):** Abra **`Instalar-LittleBusters-PTBR.exe`** e clique em **"Restaurar Original"**.
- **Opção 2 (pela Steam):** Botão direito no jogo → **Propriedades** → **Arquivos Instalados** → **Verificar integridade dos arquivos**.

<details>
<summary>Alternativa avançada via linha de comando (Node.js)</summary>

```powershell
node install.mjs install --game "E:\SteamLibrary\steamapps\common\Little Busters! English Edition"
node install.mjs verify
node install.mjs restore
```
</details>

---

## Contribuições e Aviso Legal

Todos os roteiros traduzidos (EN + PT-BR, com acentuação completa em UTF-8) estão em [`translations/`](./translations/) e o glossário em [`glossary.json`](./glossary.json). Pull Requests e revisões são muito bem-vindos!

Projeto de fãs sem fins lucrativos. **Nenhum executável, áudio, imagem ou arquivo original protegido do jogo é distribuído neste repositório.** Todos os direitos sobre *Little Busters!* pertencem à **Key / VisualArt's / Prototype**.
