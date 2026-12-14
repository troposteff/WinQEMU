[English](README.md) · **Français**

# WinQEMU

Interface graphique Windows (WinUI 3) au-dessus de [QEMU](https://www.qemu.org/), qui vise le confort de VMware
Workstation ou d'Hyper-V. On crée, lance et pilote ses machines virtuelles sans écrire de ligne de commande, avec
l'accélération matérielle de la plateforme d'hyperviseur Windows (WHPX).

![Le résumé d'une machine, avec ses graphiques de ressources](docs/images/summary-fr.png)

![La console intégrée](docs/images/console-fr.png)

> WinQEMU est une interface indépendante et non officielle : il n'est ni affilié au projet QEMU, ni approuvé par lui.
> QEMU est une marque de Fabrice Bellard. Ce projet n'a pas non plus de lien avec l'ancien portage de QEMU vers
> Visual C++ également nommé WinQEMU (SourceForge, 2009), abandonné depuis.

## Fonctionnalités

### Machines virtuelles

- **Bibliothèque** :
  - chaque machine est un dossier autonome (descripteur `.wqvm`, disques, NVRAM UEFI), déplaçable tel quel ;
  - les machines se rangent dans des dossiers imbriqués, avec tri et recherche ;
  - un dossier entier se démarre, s'arrête, se met en pause ou reprend en un clic, comme les « teams » de VMware : ses
    machines démarrent l'une après l'autre, chacune après son propre délai.
- **Assistant de création** :
  - profils de systèmes invités ;
  - mémoire, processeurs, disques, ISO, micrologiciel BIOS ou UEFI.
- **Installation automatique** de Windows 10/11, d'Ubuntu, de Debian, de Fedora et d'openSUSE :
  - compte utilisateur, langue, clavier et fuseau horaire repris de ce PC, nom de l'ordinateur au choix ;
  - Debian, Fedora et openSUSE avec le bureau de votre choix (GNOME, KDE Plasma, Xfce, Cinnamon, MATE, LXQt), ou en
    console avec SSH ;
  - outils invités installés d'office.

  ![L'assistant de création : une installation automatique, avec le choix du bureau](docs/images/wizard-fr.png)
- **Invités Windows 11** : les contrôles du TPM et du Secure Boot, impossibles sous WHPX, sont levés à l'installation.
- **Import** depuis VMware (`.vmx`), VirtualBox (`.vbox`), Hyper-V (`.vhdx`/`.vhd`) et OVF/OVA :
  - les disques sont convertis en qcow2 ;
  - la machine source n'est que lue.
- **Export** en OVA, lisible par VMware et VirtualBox.
- **Clones**, en copie complète ou en clones liés qui partagent les disques de l'original.
- **Modèles** : une machine gardée pour être déployée en nouveaux clones liés en quelques secondes.
- **Démarrage automatique** avec WinQEMU, à l'ouverture de session Windows si on le souhaite, chaque machine après son propre délai.
- **Fonctionnement en arrière-plan** :
  - fermer la fenêtre laisse les machines tourner, derrière une icône dans la zone de notification ;
  - l'arrêt ou la déconnexion de Windows attend que les invités s'éteignent.

### Console

- **Console intégrée**, ou plein écran avec une barre flottante.
- **Mise à l'échelle** : ajustée à la fenêtre ou en taille réelle. La résolution de l'invité suit la fenêtre, invités Windows compris.
- **Clavier** transmis en scancodes, AltGr compris : l'invité garde sa propre disposition.
- **Pointeur** : précis même quand l'image est mise à l'échelle.
- **Presse-papiers partagé** (texte) avec les invités équipés de `spice-vdagent`.
- **Taper le presse-papiers** dans un invité sans presse-papiers partagé : console texte, installateur, écran du micrologiciel.
- **Capture d'écran** en PNG, à la résolution de l'invité, copiée aussi dans le presse-papiers.
- **Fichiers** :
  - fichiers et dossiers déposés sur la console sont copiés sur le Bureau de l'invité ;
  - on récupère des fichiers de l'invité en parcourant ses dossiers ;
  - des fichiers glissés hors de la console sont déposés sur ce PC, dans l'Explorateur ou toute autre fenêtre qui prend des fichiers (invités Windows, et invités Linux avec un bureau, Wayland ou X11).
- **Son** :
  - volume et coupure par machine ;
  - micro sur demande ;
  - choix de la sortie audio.
- Ctrl+Alt+Suppr, et changement d'ISO machine en marche.

### Instantanés

- **Trois formes**, proposées seulement quand l'état de la machine les permet :
  - hors ligne (machine arrêtée) ;
  - à chaud sur les disques (machine en marche) ;
  - à chaud avec la mémoire (sous émulation TCG seulement).
- **Arborescence des instantanés**, dessinée de haut en bas comme celle des fichiers, clones liés déployés compris.

  ![L'arborescence des instantanés](docs/images/snapshots-fr.png)

- **Instantanés automatiques** au démarrage, selon un intervalle, en ne gardant que les plus récents.

### Disques

- **Opérations sur les disques** : créer, attacher, agrandir et convertir les disques ; régler l'ordre de démarrage.
- **Compactage** : rend la place des fichiers supprimés dans l'invité, après un TRIM envoyé par l'agent invité.
- **Chiffrement** (LUKS, AES-256) :
  - mot de passe demandé à chaque démarrage, ou mémorisé dans le Gestionnaire d'identification de Windows ;
  - jamais passé en ligne de commande.

### Réseau et périphériques

- **NAT**, avec redirection de ports.
- **Réseaux virtuels**, comme dans VMware et Hyper-V :
  - **privé** (les machines seules) ;
  - **interne** (les machines et ce PC, par une carte TAP-Windows) ;
  - **externe** (le réseau physique, par Npcap, Wi-Fi compris).
- **Accès depuis le réseau** : SSH, Bureau à distance, HTTP… ouverts en un clic, avec l'adresse à taper depuis un autre appareil.
- **Câble réseau** branché ou débranché machine en marche.
- **Dossiers partagés** :
  - servis par WinQEMU lui-même, ajoutés et retirés machine en marche ;
  - montés dans `~/Partages` dans un invité Linux (9P) et en lecteur dans un invité Windows (WebDAV).
- **Périphériques USB** de ce PC connectés à un invité, tout de suite ou à chaque démarrage, pour les périphériques sur le pilote WinUSB.
- **Outils invités** (agent invité QEMU, spice-vdagent, pilotes virtio-win) vérifiés à chaque démarrage, et installés depuis WinQEMU.
- **Graphiques de ressources** : processeur, mémoire, disque et réseau sur les deux dernières minutes.

### Ligne de commande

La commande `winqemu` pilote le WinQEMU en cours, en le démarrant dans la zone de notification au besoin : une machine
démarrée depuis un terminal est celle que montre la fenêtre.

```text
winqemu list [--folder <dossier>] [--json]
winqemu status <machine>
winqemu start <machine> [--wait] [--password-stdin]
winqemu stop <machine> [--wait] [--timeout <secondes>]
winqemu poweroff <machine>
winqemu pause <machine> | resume <machine>
winqemu start|stop|pause|resume --folder <dossier>
winqemu snapshot list|create|restore|delete <machine> [<nom>]
winqemu show [<machine>]
```

### Interface

- **Langue** : anglais ou français, celle de Windows par défaut, changée instantanément.
- **Thème** : clair, sombre, ou celui de Windows.
- **Mise en page** : adaptée jusqu'à une fenêtre de 800 pixels de large.

## Prérequis

- Windows 10 1809 ou plus récent (Windows 11 recommandé), x64.
- **QEMU pour Windows**, installé séparément : WinQEMU ne l'embarque ni ne le télécharge.
  - Il retrouve seul les installations courantes : installateur de [qemu.weilnetz.de](https://qemu.weilnetz.de/w64/), `winget install SoftwareFreedomConservancy.QEMU`, Chocolatey, Scoop, MSYS2, `PATH`.
  - Sinon, on lui désigne le dossier.
  - Développé avec QEMU 11.1.
- Pour l'accélération, la fonctionnalité Windows **Plateforme de l'hyperviseur Windows**. WinQEMU la vérifie et propose
  de l'activer (une demande de droits d'administrateur, puis un redémarrage) ; à la main, en administrateur :

  ```powershell
  Enable-WindowsOptionalFeature -Online -FeatureName HypervisorPlatform
  ```

  Sans elle, les machines tournent quand même, en émulation, environ dix fois plus lentement.

- Facultatif, selon l'usage :
  - [Npcap](https://npcap.com/) pour les réseaux virtuels externes ;
  - le pilote WinUSB (par exemple avec [Zadig](https://zadig.akeo.ie/)) pour les périphériques USB ;
  - l'ISO [virtio-win](https://github.com/virtio-win/virtio-win-pkg-scripts) pour les pilotes des invités Windows.

## Installation

### Depuis le Microsoft Store (recommandé)

[**Obtenir WinQEMU dans le Microsoft Store**](https://apps.microsoft.com/detail/9NTWD738Z396), ou dans un terminal :

```powershell
winget install 9NTWD738Z396 --source msstore
```

Le Store installe et met à jour WinQEMU tout seul, signé par Microsoft : aucun certificat à approuver, et il démarre sur
les PC où le Contrôle intelligent des applications (Smart App Control) est activé. Un PC qui avait une bêta de WinQEMU
venue de GitHub garde tout : au premier démarrage, la version du Store reprend les réglages (bibliothèque, dossiers,
réseaux virtuels) et propose de désinstaller la version GitHub.

Au premier démarrage, WinQEMU indique si ce PC est prêt à faire tourner des machines (QEMU, accélération matérielle) et
quoi faire sinon. Cette vérification reste accessible dans les paramètres (**Vérifier ce PC…**).

### Depuis GitHub

Chaque [release GitHub](https://github.com/troposteff/WinQEMU/releases) contient le paquet du Store lui-même, signé par
le Microsoft Store, et sa licence hors ligne : `WinQEMU_<version>_x64.msix` et `WinQEMU_<version>_License.xml`, avec leur
empreinte SHA-256 dans `SHA256SUMS.txt`. Dans PowerShell **en administrateur**, depuis le dossier où ils se trouvent :

```powershell
Add-AppxProvisionedPackage -Online -PackagePath .\WinQEMU_<version>_x64.msix -LicensePath .\WinQEMU_<version>_License.xml
```

C'est la même application que celle du Store (aucun certificat à approuver, elle démarre avec le Contrôle intelligent des
applications), installée pour tous les comptes de ce PC.

Le fichier de licence ne sert que sur un Windows sans Microsoft Store (Windows Sandbox, éditions LTSC). Sur un PC qui a le
Store et une connexion à Internet, le paquet seul suffit, sans droits d'administrateur, pour votre compte : Windows obtient
la licence auprès du Store au premier démarrage.

```powershell
Add-AppxPackage .\WinQEMU_<version>_x64.msix
```

Pour vérifier un téléchargement :
`Get-FileHash .\WinQEMU_<version>_x64.msix`, dont la valeur doit être celle de `SHA256SUMS.txt`.

### Mettre à jour

Depuis le Store : rien à faire, le Store met WinQEMU à jour tout seul. Depuis GitHub : relancez la même commande avec les
fichiers de la release plus récente. Dans les deux cas, la mise à jour se fait sur place : les paramètres, la
bibliothèque et les machines virtuelles sont conservés.

### Désinstaller

Désinstallez WinQEMU depuis Paramètres, Applications (ou `Get-AppxPackage troposteff.WinQEMU | Remove-AppxPackage` pour la
version du Store, `Get-AppxPackage *cfde84db* | Remove-AppxPackage` pour une bêta de GitHub). Cela retire l'application et
ses paramètres ; **les machines virtuelles restent** dans leur dossier (`Documents\WinQEMU VMs` par défaut, ou celui choisi
dans les paramètres), et une nouvelle installation les retrouve une fois ce dossier indiqué. Le certificat d'une bêta
GitHub se retire dans `certlm.msc`, Personnes autorisées.

Installé depuis une release GitHub, WinQEMU est aussi prévu pour les futurs comptes du PC ; pour le retirer aussi, en
administrateur :

```powershell
Get-AppxProvisionedPackage -Online | Where-Object DisplayName -eq troposteff.WinQEMU | Remove-AppxProvisionedPackage -Online
```

## Compiler depuis les sources

Il faut le SDK .NET 8.

```powershell
dotnet test WinQEMU.Core.Tests
dotnet build WinQEMU\WinQEMU.csproj -c Debug -p:Platform=x64 -p:RuntimeIdentifier=win-x64
```

Les tests ont besoin de QEMU, Perl, Python et `sh`, et échouent sans eux ; [CONTRIBUTING.md](CONTRIBUTING.md) dit
comment s'en passer.

L'application est un paquet MSIX : `WinQEMU.exe` lancé directement ne démarre pas. On enregistre le paquet sur le
dossier de compilation une seule fois (les compilations suivantes sont prises en compte sans réenregistrement), puis on
le lance depuis le menu Démarrer :

```powershell
Add-AppxPackage -Register WinQEMU\bin\x64\Debug\net8.0-windows10.0.19041.0\win-x64\AppxManifest.xml
```

WinQEMU ouvert verrouille ses fichiers : le fermer avant de recompiler. `tools/Build-Package.ps1` construit le paquet
signé, installable ; [`docs/distribution.md`](docs/distribution.md) décrit l'empaquetage, la signature et les publications
(en anglais).

## Limites connues sous WHPX

Elles viennent de l'hyperviseur, pas de QEMU ni de WinQEMU :

- **Pas d'instantané mémoire** d'une machine accélérée : seuls les disques sont capturés. Les instantanés avec mémoire
  exigent l'émulation TCG.
- **Pas de Secure Boot ni de TPM** : les invités Windows 11 s'installent avec le contrôle matériel levé.
- Un redémarrage de l'invité sous UEFI relance QEMU à froid (redémarrage à chaud impossible).

## Structure

| Projet | Rôle |
|---|---|
| `WinQEMU.Core` | Modèles, ligne de commande QEMU, cycle de vie des VM, QMP, `qemu-img`, détection de QEMU, import et export, réseaux, partage. |
| `WinQEMU` | L'application WinUI 3 : fenêtre principale, dialogues, console intégrée. |
| `WinQEMU.Cli` | La commande `winqemu`. |
| `WinQEMU.Core.Tests` | Tests xUnit du cœur ; ceux qui font tourner le vrai QEMU, Perl, Python ou `sh` échouent s'il manque, sauf demande de les ignorer ([CONTRIBUTING.md](CONTRIBUTING.md)). |

Les choix d'architecture et les pièges de plateforme rencontrés sont détaillés dans [`CLAUDE.md`](CLAUDE.md).

## Vision, principes et modèle de menace

WinQEMU suit une démarche pilotée par les spécifications (*Spec-Driven Development*) : une nouvelle fonctionnalité ou
un changement de comportement est d'abord décrit et validé, puis réalisé, et le code comme ses tests sont vérifiés par
rapport à cette description. Trois documents fondateurs encadrent chaque modification, qu'elle soit faite par une
personne ou avec un agent d'IA :

- [Vision](docs/VISION.fr.md) : pourquoi WinQEMU existe, à qui il s'adresse, ses valeurs, son périmètre et ce qu'il
  laisse volontairement de côté.
- [Principes fondamentaux](docs/PRINCIPLES.fr.md) : 105 principes sur l'intégrité des données, la sécurité,
  l'expérience utilisateur, la compatibilité, les tests, l'architecture, le processus de développement, les
  spécifications, l'usage des agents d'IA et la gouvernance, chacun avec un identifiant comme `P-DATA-001`.
- [Modèle de menace](docs/THREAT-MODEL.fr.md) : les frontières de confiance, les actifs à protéger, les menaces prises
  en compte et les limites de ce que WinQEMU peut garantir.

Ils passent, dans cet ordre, avant les spécifications ([`docs/specs/`](docs/specs/)), les décisions d'architecture
([`docs/adr/`](docs/adr/)) et le code (P-SPEC-002). Ils décrivent les garanties visées par le projet, et non
l'affirmation que la version actuelle les remplit toutes : les écarts connus figurent dans le
[registre des écarts](docs/GAP-REGISTER.md) (en anglais). Ils existent aussi en anglais (`docs/*.md`) ; en cas de
divergence, la version française fait foi (P-SPEC-012).

La façon dont les modifications sont validées (tests automatisés, intégration continue, essais dans l'application,
revue indépendante, correctifs de sécurité, étapes avant une publication) est fixée par la
[stratégie de validation](docs/TESTING.fr.md), qui applique ces documents sans les remplacer. Elle aussi décrit les
garanties attendues, mises en place progressivement. L'[architecture cible](docs/ARCHITECTURE.fr.md) décrit
l'organisation visée du code, atteinte de la même façon : progressivement, sans réécriture.

Pour signaler une vulnérabilité, n'ouvrez pas de ticket public : voir [`SECURITY.md`](SECURITY.md). Les agents d'IA
qui travaillent sur le code partent de [`AGENTS.md`](AGENTS.md).

## Comment WinQEMU est développé

WinQEMU est écrit avec un agent de programmation, [Claude Code](https://claude.com/claude-code), qui écrit la quasi
totalité du code. Cette section dit clairement qui est derrière et comment le code est vérifié.

**L'auteur.** Je travaille dans l'informatique et l'administration de systèmes depuis bientôt neuf ans, avec des
hyperviseurs (VMware, Hyper-V, QEMU) au quotidien. Je ne suis pas développeur de métier : avant WinQEMU, j'avais
quelques connaissances théoriques de C# et .NET, sans pratique, et aucune de WinUI 3. J'ai lancé WinQEMU par
conviction : Windows mérite une application de virtualisation libre aussi confortable que les commerciales, et QEMU
mérite d'y être mieux connu. Rien de ce que j'avais trouvé jusqu'ici ne me satisfaisait.

**Qui décide quoi.** Je décide de ce que fait WinQEMU et de son comportement : les fonctionnalités, leurs limites, les
choix d'architecture (console intégrée, canal du presse-papiers, Store comme canal de distribution…) et ce qui n'est
pas fait (QEMU jamais embarqué ni téléchargé, aucun pilote dans la version du Store). L'agent propose, explique ses
raisons et réalise ; les choix sont consignés dans [`CLAUDE.md`](CLAUDE.md), chacun avec sa raison.

**Comment le code est vérifié.** Je ne relis pas le code ligne à ligne. Il est jugé sur son comportement, vérifié de
plusieurs façons (la [stratégie de validation](docs/TESTING.fr.md) fixe ce qui est attendu, et le
[registre des écarts](docs/GAP-REGISTER.md) ce qui n'est pas encore en place) :

- **Tests automatiques** : plus de 900 cas de test xUnit du cœur (`WinQEMU.Core.Tests`), dont certains contre le vrai
  `qemu-img` et `qemu-io` (chaînes d'instantanés, clones liés, chiffrement, sûreté de l'import). La CI installe QEMU et
  les exécute tous : un passage où un test est ignoré, ou qui en compte moins, échoue. Toute correction de la ligne de
  commande de QEMU s'accompagne d'un test.
- **Essais dans la vraie application, sur de vrais invités** : chaque fonctionnalité est essayée dans WinQEMU même, sur
  des invités Ubuntu, Debian, Fedora, openSUSE et Windows 11, avant d'être considérée comme faite. Les copies sont
  comparées par SHA-256, les installations automatiques menées du début à la fin, l'état du clavier et de la souris
  relu dans l'invité. Ce qui n'a pas pu être vérifié est écrit comme tel.
- **Relectures de tout le code** : le code est relu régulièrement dans son ensemble, à la recherche de problèmes de
  sécurité (ce qu'un invité ou un fichier importé peut atteindre sur ce PC), de pertes de données (coupure de courant,
  opération interrompue, modifications simultanées) et de défauts de concurrence. Les relectures de novembre 2026 ont
  par exemple retiré tous les canaux entre WinQEMU et QEMU de l'adresse qu'un invité peut joindre, et rendu
  l'écriture des descripteurs et des réglages sûre en cas de coupure de courant.
- **Contrôles de publication** : un workflow GitHub compile et teste chaque étiquette de version ; Microsoft certifie
  chaque version du Store ; le paquet publié est essayé dans Windows Sandbox avant sa release GitHub.

**Maintenance.** Chaque choix de conception, et chaque piège rencontré (avec le symptôme qui l'a révélé), est consigné
dans [`CLAUDE.md`](CLAUDE.md), pour qu'une correction ne soit pas défaite plus tard, par une personne ou par un agent.
Les commentaires du code expliquent *pourquoi* plutôt que *quoi*. WinQEMU est un logiciel libre sous GPL : relectures,
signalements et contributions sont les bienvenus, et sont le meilleur moyen de le faire durer.
[`CONTRIBUTING.md`](CONTRIBUTING.md) (en anglais) explique comment compiler, tester et proposer une modification.

## Licence

Copyright © 2026 troposteff.

WinQEMU est un logiciel libre, distribué sous la [licence publique générale GNU, version 3](LICENSE) (GPL-3.0) :
vous pouvez le redistribuer et le modifier selon ses termes. Il est fourni sans aucune garantie.

Le pilote TAP-Windows embarqué ([`WinQEMU/Assets/Drivers`](WinQEMU/Assets/Drivers/README.txt)) est l'œuvre
d'OpenVPN Inc. et reste sous sa propre licence, la GPL version 2.
