# WinQEMU — Vision du projet

**Version :** 1.0  
**Statut :** Validé par le mainteneur ; version initiale

## 1. Raison d'être

WinQEMU est né de la volonté de démocratiser l'utilisation de QEMU sous Windows, où son adoption reste marginale selon le constat à l'origine du projet, malgré ses nombreuses capacités techniques.

Le projet vise à rendre la virtualisation et l'émulation accessibles sans nécessiter une maîtrise préalable de QEMU et de ses mécanismes internes.

WinQEMU défend l'idée qu'une solution de virtualisation complète, performante et accessible peut être entièrement gratuite et open source.

## 2. Ambition

WinQEMU ambitionne de devenir une alternative crédible aux principales solutions de virtualisation sous Windows, notamment VMware Workstation, Microsoft Hyper-V et Oracle VirtualBox.

WinQEMU ne se limite pas à fournir une interface graphique à QEMU. Il vise à offrir une expérience complète de création, de configuration, de gestion et d'utilisation des machines virtuelles.

## 3. Public cible

WinQEMU s'adresse à toute personne intéressée par la virtualisation, indépendamment de son niveau de connaissances techniques :

- Utilisateurs débutants.
- Passionnés d'informatique.
- Étudiants et enseignants.
- Ingénieurs systèmes et administrateurs.
- Développeurs.
- Professionnels de la cybersécurité.
- Entreprises et organisations.

Aucune expertise préalable en virtualisation ou en utilisation de QEMU ne doit être nécessaire pour commencer à utiliser l'application.

## 4. Philosophie

**Simple pour les débutants, puissant pour les experts.**

WinQEMU doit permettre aux utilisateurs débutants de créer et d'utiliser des machines virtuelles sans être confrontés inutilement à la complexité technique de QEMU.

Les utilisateurs expérimentés doivent disposer d'un niveau de contrôle suffisamment avancé pour répondre à leurs besoins.

La simplicité d'utilisation ne doit pas être obtenue au détriment des capacités techniques, et la richesse fonctionnelle ne doit pas rendre l'application inaccessible aux débutants.

## 5. Valeurs fondamentales

### Open source

Le code source de WinQEMU doit rester accessible, auditable et ouvert aux contributions.

### Gratuité

L'utilisation de WinQEMU et de l'ensemble de ses fonctionnalités ne doit pas nécessiter de licence payante. Aucune fonctionnalité ne doit être réservée à une édition payante.

### Accessibilité

La complexité technique de QEMU ne doit pas constituer un obstacle à son adoption.

### Indépendance

WinQEMU doit proposer une alternative fondée sur un écosystème de virtualisation ouvert.

### Souci du détail

Le projet accorde une importance particulière aux fonctionnalités et aux améliorations ergonomiques qui facilitent concrètement l'expérience quotidienne des utilisateurs.

### Écoute de la communauté

Les retours, les besoins et les propositions des utilisateurs constituent des moteurs de l'évolution du projet.

### Fiabilité

La confiance des utilisateurs repose sur la sécurité, la stabilité et l'intégrité de leurs données.

### Confidentialité

WinQEMU n'intègre aucun mécanisme de télémétrie, même facultatif. Les diagnostics locaux et leur partage volontaire restent possibles. Cette politique concerne WinQEMU et les composants intégrés sous son contrôle, et ne constitue pas une garantie relative à la télémétrie propre à Windows, au Microsoft Store ou aux systèmes invités.

### Pérennité

Le projet doit pouvoir évoluer durablement grâce à la collaboration et à la transmission des connaissances.

## 6. Positionnement technologique

WinQEMU est une solution de virtualisation fondée sur QEMU.

QEMU constitue le moteur central de virtualisation et d'émulation de l'application. WinQEMU s'appuie sur ses capacités et les complète par ses propres fonctionnalités lorsque cela est nécessaire.

WinQEMU a pour vocation de :

- Exploiter les capacités natives de QEMU.
- Simplifier leur configuration et leur utilisation.
- Assurer leur intégration dans l'environnement Windows.
- Développer des fonctionnalités complémentaires.
- Proposer une expérience utilisateur cohérente et complète.

Le développement d'un moteur de virtualisation indépendant ne fait pas partie des objectifs du projet.

WinQEMU privilégie la réutilisation des technologies existantes plutôt que leur réimplémentation sans nécessité technique ou fonctionnelle.

## 7. Différenciation

WinQEMU cherche à se distinguer par sa richesse fonctionnelle, son ergonomie et la qualité de son expérience utilisateur.

Le projet accorde une importance particulière aux fonctionnalités qui simplifient les opérations quotidiennes, même lorsque celles-ci peuvent paraître secondaires.

Cette ambition se traduit notamment par :

- Une représentation claire et intuitive de l'arborescence des instantanés.
- La possibilité de saisir directement le contenu textuel du presse-papiers dans la console d'une machine virtuelle.
- Des outils intégrés de capture d'écran des machines virtuelles.
- La réduction des manipulations manuelles et répétitives.
- Une attention portée à la lisibilité et à la compréhension des opérations.
- L'exploitation des capacités de virtualisation et d'émulation de QEMU.

WinQEMU ne cherche pas simplement à reproduire les fonctionnalités des solutions concurrentes, mais à identifier les possibilités d'améliorer l'expérience de la virtualisation.

L'innovation peut résulter aussi bien de fonctionnalités majeures que d'améliorations modestes répondant à des besoins concrets.

## 8. Dimension communautaire

WinQEMU a vocation à être un projet ouvert à sa communauté.

Les utilisateurs doivent pouvoir participer à son évolution en :

- Signalant des anomalies.
- Proposant de nouvelles fonctionnalités.
- Suggérant des améliorations ergonomiques.
- Partageant leurs expériences et leurs cas d'utilisation.
- Contribuant au code, à la documentation et aux tests.
- Apportant leur expertise technique.

Les contributions sont bienvenues indépendamment du niveau d'expérience, du diplôme, du statut professionnel ou de la taille de la contribution. Les étudiants, développeurs juniors et utilisateurs non développeurs sont les bienvenus au même titre que les développeurs expérimentés.

Les propositions doivent être évaluées sur leur pertinence, leur qualité et leur valeur pour le projet, dans le respect de sa vision, de ses valeurs et de ses principes fondamentaux.

## 9. Périmètre du produit

### 9.1. Virtualisation locale

La virtualisation et l'émulation locales sur Windows constituent le cœur du projet WinQEMU.

La fiabilité, la sécurité, les performances, la richesse fonctionnelle et l'expérience utilisateur de la virtualisation locale constituent les priorités du développement.

### 9.2. Administration distante

L'administration de machines virtuelles exécutées sur des systèmes distants constitue une évolution potentielle du projet.

Cette évolution ne représente toutefois pas une priorité actuelle et ne constitue pas un engagement de développement.

Elle ne pourra être envisagée qu'après avoir atteint un niveau de maturité satisfaisant dans la virtualisation locale.

### 9.3. Infrastructure de virtualisation

WinQEMU n'a pas vocation à devenir une plateforme d'infrastructure de virtualisation comparable à Proxmox VE ou VMware vSphere.

Des solutions spécialisées, notamment fondées sur KVM et QEMU, répondent déjà à ces besoins.

WinQEMU privilégie son positionnement en tant qu'application de virtualisation destinée à l'environnement Windows.

### 9.4. Maîtrise du périmètre

WinQEMU encourage l'innovation, l'enrichissement fonctionnel et l'exploration de nouvelles possibilités.

Les évolutions du produit doivent toutefois rester cohérentes avec sa raison d'être, son positionnement et ses valeurs fondamentales.

Toute extension significative du périmètre doit être évaluée au regard de sa valeur pour les utilisateurs, de sa complexité, de ses implications en matière de sécurité et de sa maintenabilité à long terme.

Une fonctionnalité pertinente peut être reportée lorsque la maturité du projet ne permet pas encore de l'intégrer dans de bonnes conditions.

Le périmètre du projet n'est pas figé et peut évoluer à la suite d'une décision explicite et documentée.

### 9.5. Exclusions volontaires du périmètre

WinQEMU concentre son développement sur la virtualisation et l'émulation de machines virtuelles dans l'environnement Windows.

Le projet n'a pas vocation à couvrir les domaines suivants :

- La création, la gestion et l'orchestration native de conteneurs (Docker, Podman, WSL Containers, etc.).
- Le portage de WinQEMU vers Linux ou d'autres systèmes d'exploitation hôtes.
- La gestion d'infrastructures de virtualisation et de centres de données.
- La gestion de clusters de virtualisation.
- La haute disponibilité des machines virtuelles.
- La migration à chaud de machines virtuelles entre plusieurs hôtes.
- Le développement d'un moteur de virtualisation indépendant de QEMU.

Ces exclusions résultent d'un choix stratégique visant à concentrer les efforts de développement sur la raison d'être du projet.

Des solutions spécialisées telles que WSL Containers, virt-manager et Proxmox VE répondent déjà à ces différents besoins.

WinQEMU privilégie la complémentarité avec les projets existants plutôt que leur duplication lorsqu'elle n'apporte pas de valeur supplémentaire à sa mission.

Ces exclusions ne remettent pas en question la prise en charge de Linux ou d'autres systèmes d'exploitation en tant que systèmes invités.

L'administration de machines virtuelles distantes reste une évolution envisageable à long terme, sous réserve d'une maturité suffisante de la virtualisation locale.

## 10. Qualité et fiabilité

WinQEMU adopte une approche équilibrée entre innovation, richesse fonctionnelle, sécurité, stabilité et fiabilité.

Le développement de nouvelles fonctionnalités doit pouvoir se poursuivre parallèlement à l'amélioration de l'existant.

Toutefois, aucune publication ne doit intervenir lorsqu'un défaut critique connu compromet la sécurité, l'intégrité des données ou le fonctionnement essentiel de l'application.

La présence d'anomalies mineures ne doit pas systématiquement empêcher la publication d'une nouvelle version.

WinQEMU s'inscrit dans une démarche d'amélioration continue, fondée sur :

- Les tests automatisés.
- Les validations fonctionnelles.
- Les retours des utilisateurs.
- La maîtrise progressive de la dette technique.
- L'amélioration continue de la sécurité.
- La documentation et les spécifications.

## 11. Gouvernance et pérennité

WinQEMU a vocation à devenir un projet open source communautaire, pérenne et ouvert à la collaboration.

Son fondateur souhaite rester activement impliqué dans sa direction et son développement aussi longtemps que possible.

Le projet encourage la participation de contributeurs de tous niveaux disposant de compétences complémentaires, notamment dans les domaines du développement logiciel, de l'architecture, de la virtualisation, de la cybersécurité et de l'expérience utilisateur.

Les décisions techniques doivent pouvoir être discutées, remises en question et améliorées collectivement. Les responsabilités et certains pouvoirs de décision peuvent être progressivement délégués à des contributeurs de confiance.

L'utilisation d'agents d'intelligence artificielle constitue un moyen de développement, et non une finalité ou une dépendance indispensable à la poursuite du projet.

La documentation, les spécifications, les décisions architecturales et les tests doivent favoriser la transmission des connaissances et permettre à de nouveaux contributeurs de s'impliquer durablement.

Si son fondateur n'est plus en mesure d'assurer la direction du projet, WinQEMU doit pouvoir continuer à évoluer sous la responsabilité d'autres mainteneurs, dans le respect de ses valeurs fondamentales.

## 12. Définition de la réussite

La réussite de WinQEMU ne se mesure pas exclusivement au nombre de téléchargements, d'utilisateurs, de contributions ou d'étoiles sur GitHub.

L'objectif principal est que WinQEMU acquière une réputation et une légitimité comparables à celles des principales solutions de virtualisation sous Windows.

Le projet aura atteint son ambition lorsque WinQEMU sera naturellement reconnu et cité comme une solution de virtualisation crédible aux côtés de VMware Workstation, Microsoft Hyper-V et VirtualBox.

Cette reconnaissance devra reposer sur les qualités propres du logiciel, sa richesse fonctionnelle, son ergonomie et sa fiabilité, et non uniquement sur sa gratuité ou son caractère open source.

À travers cette reconnaissance, WinQEMU contribuera à démocratiser durablement l'utilisation de QEMU sous Windows.

---

**WinQEMU — Simple pour les débutants, puissant pour les experts.**
