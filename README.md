# XDEvolution

Sistema de Controle de Vídeo Locadora - Trabalho de Conclusão de Curso do **Curso Técnico em Informática** da **ETEC Fernando Prestes** (Sorocaba), apresentado em 29/11/2010. **Nota final: 10/10.**

Projeto **Grupo SoftWar**:

- Andressa Camila Campos Soares
- Bruna Cristina Berges
- Bruno Cezar Schio
- Guilherme Marques de Queiroz
- Lelis Alves da Silva
- Rodrigo Vieira da Silva

Orientadores: Neucy D. Xavier Pinto e Neusa Camargo · Coordenação do curso: Renata Alves L. Brosco.

Todos os integrantes concordaram com a publicação do projeto e do código.

## O Projeto

XDEvolution é um sistema desktop em **C# (.NET Framework 3.5)** para administrar uma vídeo locadora: cadastro de filmes, clientes e usuários, locações, devoluções, prazos e relatórios, com persistência em **SQL Server** e instalador próprio do banco.

```
XDEvolution/
├── XDEvolution/              # aplicação principal (WinForms + componente WPF)
│   ├── Administracao/        # usuários e configurações
│   ├── Cliente/  DVD/  Locacao/
│   ├── Dados/                # DataSets do banco
│   ├── Relatorios/           # relatórios
│   └── Script DB VideoLocadora.txt   # script do banco
├── FlowComponent/            # componente WPF de fluxo/thumbnails
├── InstaladorSQLSERVER/      # instalador do banco de dados
└── Documentação/             # documento do TCC e manual do usuário
```

## Como Rodar

O projeto original foi feito para o Visual Studio da época (.NET Framework 3.5) com SQL Server:

1. Execute o script `XDEvolution/Script DB VideoLocadora.txt` em um SQL Server.
2. Preencha as strings de conexão em `XDEvolution/app.config` (os valores do repositório são placeholders `CHANGE_ME`).
3. Abra `XDEvolution/XDEvolution.sln` no Visual Studio e compile.

## Mídia

As capturas de tela e o GIF da splash em `media/` são gerados a partir do documento original do TCC:

```bash
./scripts/generate-media.sh   # ou: mise run media
```

Requer `libreoffice`, `imagemagick` e `python3`. O GIF é uma reconstrução da animação original (a janela desliza 12 px por tick), não uma gravação de tela.

## Documentação

Além dos `.doc` originais, a pasta `Documentação/` guarda as versões em Markdown (`PRINCIPAL.md`, `Manual_Usuário.md`), geradas por:

```bash
./scripts/doc-to-md.sh   # ou: mise run docs
```

As imagens embutidas nos documentos continuam nos `.md` como data URIs, então cada arquivo é autocontido.

## English Summary

XDEvolution is a 2010 final-year project for the Computer Technician course at ETEC Fernando Prestes: a C#/.NET 3.5 desktop application to manage a video rental store (movies, customers, rentals, returns, reports) backed by SQL Server, built by the six-person SoftWar group. It was graded **10/10**. Connection strings are sanitized placeholders.

## Licença

Trabalho acadêmico de 2010, publicado para registro histórico. Salvo indicação em contrário na `LICENSE` original do projeto, compartilhe apenas com atribuição ao Grupo SoftWar.
