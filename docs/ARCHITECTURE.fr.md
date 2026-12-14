# WinQEMU — Architecture

**Version :** 1.0  
**Statut :** Validé par le mainteneur.  
**Langue :** français, version de référence ([English](ARCHITECTURE.md)).

## Préambule

Ce document définit l'architecture cible de WinQEMU. Il applique [VISION](VISION.fr.md), [PRINCIPLES](PRINCIPLES.fr.md) et [THREAT-MODEL](THREAT-MODEL.fr.md), en cohérence avec [TESTING](TESTING.fr.md). Il ne modifie pas la hiérarchie documentaire définie par P-SPEC-002. Les spécifications et les ADR précisent les comportements et les décisions techniques dans ce cadre.

L'architecture cible ne constitue pas une attestation de conformité du logiciel actuel. Les écarts doivent être identifiés et traités progressivement, conformément aux principes du projet. Les écarts non confidentiels sont suivis dans [GAP-REGISTER](GAP-REGISTER.md) ; les vulnérabilités non divulguées relèvent de [SECURITY.md](../SECURITY.md).

## 1. Philosophie architecturale

### 1.1. Modèle architectural

WinQEMU adopte une architecture monolithique modulaire.

L'application constitue un ensemble cohérent, composé de modules internes disposant de responsabilités clairement identifiées.

### 1.2. Simplicité

L'architecture doit privilégier les solutions les plus simples permettant de satisfaire les exigences du projet.

Les abstractions, dépendances et mécanismes complexes doivent répondre à un besoin technique ou fonctionnel réel.

### 1.3. Modularité

Les composants doivent favoriser :

- La séparation des responsabilités.
- La réduction des couplages.
- L'absence de dépendances circulaires.
- La testabilité indépendante.
- La maintenabilité.
- La compréhension du code par les contributeurs humains.

### 1.4. Isolation des composants

L'utilisation de processus ou de services distincts est autorisée lorsqu'elle répond à des exigences justifiées de sécurité, d'isolation, de stabilité ou de fonctionnement.

Elle ne constitue pas le modèle architectural par défaut.

### 1.5. Évolution progressive

L'architecture existante doit évoluer progressivement vers cette organisation.

L'adoption de cette orientation ne justifie pas une réécriture complète du logiciel.

Les modifications architecturales restent soumises aux principes P-ARCH-001 à P-ARCH-012.

## 2. Organisation des composants

### 2.1. Organisation logique

L'architecture de WinQEMU s'organise autour de quatre couches logiques complémentaires :

- Présentation.
- Services applicatifs.
- Cœur métier.
- Infrastructure technique.

### 2.2. Présentation

La couche de présentation assure les interactions avec l'utilisateur, notamment à travers l'interface graphique et l'interface en ligne de commande.

Elle ne doit pas constituer le point d'implémentation principal des règles métier.

### 2.3. Services applicatifs

Les services applicatifs orchestrent les opérations fonctionnelles et coordonnent les composants nécessaires à leur réalisation.

Ils permettent de mutualiser les opérations indépendamment de leur point d'entrée.

### 2.4. Cœur métier

Le cœur métier contient les modèles, les règles de gestion, les contraintes fonctionnelles et les mécanismes de validation des états et des configurations.

Il doit rester indépendant des technologies de présentation et, autant que raisonnablement possible, des détails d'infrastructure.

### 2.5. Infrastructure technique

L'infrastructure technique assure les interactions avec les systèmes externes, notamment QEMU, Windows, le système de fichiers, les réseaux et les pilotes.

Les détails techniques doivent être encapsulés afin de limiter leur propagation dans les autres couches.

### 2.6. Organisation physique

La séparation logique des couches n'impose pas leur séparation immédiate en projets, bibliothèques ou processus distincts.

L'organisation physique doit évoluer selon les besoins réels de maintenabilité, de testabilité, de sécurité et de performance.

## 3. Séparation des responsabilités

### 3.1. Domaines fonctionnels

L'architecture de WinQEMU distingue notamment les domaines suivants :

- Bibliothèque de machines virtuelles.
- Cycle de vie des machines virtuelles.
- Configuration.
- Stockage.
- Instantanés et clonage.
- Réseau.
- Console.
- Intégration des invités.
- Import et export.
- Installation automatique.
- Sécurité.
- Diagnostic.
- Plateforme hôte.

Cette organisation logique peut évoluer selon les besoins du projet.

### 3.2. Responsabilité des composants

Chaque composant doit disposer d'une responsabilité clairement identifiable.

La concentration excessive de responsabilités et la duplication des règles métier doivent être progressivement réduites.

### 3.3. Source de vérité unique

Chaque donnée ou état de référence doit disposer d'un composant responsable de sa gestion.

Les autres composants doivent consulter cette source ou utiliser des représentations dérivées et synchronisées.

Les états internes doivent rester cohérents avec la réalité des systèmes externes, notamment QEMU.

### 3.4. Communication entre composants

Les interactions entre composants doivent reposer sur des contrats explicites.

Les dépendances circulaires et les couplages inutiles doivent être évités.

### 3.5. Responsabilités transversales

Les mécanismes communs, notamment ceux relatifs à la sécurité, à la validation et au diagnostic, doivent pouvoir être utilisés par les différents domaines concernés.

### 3.6. Proportionnalité du découpage

Le découpage des composants doit répondre à des besoins réels de maintenabilité, de compréhension et de testabilité.

Aucune limite arbitraire de taille des fichiers, des classes ou des méthodes n'est imposée.

La modularité ne doit pas conduire à une fragmentation excessive du code.

## 4. Intégration du moteur QEMU

### 4.1. Moteur de virtualisation

QEMU constitue le moteur de virtualisation et d'émulation de WinQEMU.

Le projet ne vise ni à développer son propre moteur ni à proposer une abstraction universelle permettant de remplacer QEMU par d'autres hyperviseurs.

### 4.2. Couche d'intégration spécialisée

Les interactions techniques avec QEMU doivent être progressivement centralisées dans des composants spécialisés couvrant notamment :

- La génération des arguments.
- La gestion des processus.
- Les communications QMP et QGA.
- Les opérations sur les images disques.
- La détection des capacités.
- La gestion des incompatibilités et des erreurs.

### 4.3. Détection des capacités

La détection des capacités réelles de QEMU doit être privilégiée par rapport aux hypothèses fondées uniquement sur son numéro de version.

Les particularités des différentes versions et distributions doivent être encapsulées dans la couche d'intégration.

### 4.4. Gestion des incompatibilités

Les incompatibilités doivent être identifiées avant l'utilisation des fonctionnalités concernées, lorsque cela est techniquement possible.

Elles doivent donner lieu à des messages explicites et compréhensibles.

Aucune dégradation silencieuse des garanties de sécurité ou du comportement attendu n'est autorisée.

### 4.5. Exploitation des fonctionnalités natives

WinQEMU doit privilégier les fonctionnalités natives de QEMU lorsqu'elles répondent aux exigences du projet.

Les fonctionnalités complémentaires restent légitimes lorsqu'elles améliorent l'expérience utilisateur ou répondent à un besoin non couvert par QEMU.

### 4.6. Interopérabilité

La spécialisation autour de QEMU ne remet pas en cause l'interopérabilité avec les autres solutions de virtualisation, notamment à travers l'importation et l'exportation de machines virtuelles.

## 5. Cycle de vie des machines virtuelles

### 5.1. Gestion centralisée

Le cycle de vie des machines virtuelles doit être géré par des composants spécialisés constituant la source de référence de leur état.

Les différents points d'entrée de l'application doivent utiliser les mêmes mécanismes de gestion.

### 5.2. Machine à états

Le cycle de vie repose sur une machine à états explicite.

Les états, transitions et opérations autorisées doivent être définis dans une spécification dédiée.

Les états transitoires ne doivent pas être assimilés à des états stables.

### 5.3. Contrôle des opérations

Les opérations doivent être validées par le cœur de WinQEMU avant leur exécution.

Les restrictions appliquées par l'interface utilisateur ne constituent pas une protection suffisante.

Les opérations incompatibles avec l'état de la machine ou ses dépendances doivent être refusées explicitement.

### 5.4. Cohérence avec QEMU

L'état interne d'une machine virtuelle doit rester cohérent avec l'état réel de son processus QEMU.

Une interruption de communication ne doit pas être assimilée automatiquement à un arrêt de la machine.

Les situations d'incertitude doivent être identifiées et traitées de manière sûre.

### 5.5. Identité des machines et des sessions

L'identité permanente d'une machine virtuelle doit être distinguée de l'identité temporaire de sa session d'exécution.

Chaque nouvelle session doit disposer d'une identité unique.

Les opérations associées à une ancienne session ne doivent pas pouvoir affecter une nouvelle session.

### 5.6. Gestion des défaillances

L'architecture doit prévoir le traitement des démarrages incomplets, des arrêts inattendus, des interruptions de communication, des annulations et des commandes concurrentes.

La gestion de ces situations doit privilégier la sécurité, l'intégrité des données et la restauration d'un état cohérent.

## 6. Persistance et intégrité des données

### 6.1. Modèle de persistance

WinQEMU privilégie une architecture de persistance fondée sur le système de fichiers et des formats ouverts.

Les descripteurs `.wqvm` constituent la source de référence des configurations des machines virtuelles.

Les données doivent rester accessibles, sauvegardables et récupérables indépendamment de l'installation de WinQEMU.

Cette exigence couvre les données persistantes nécessaires à la récupération et à l'utilisation de l'environnement virtuel, notamment les configurations des machines virtuelles, les disques, les instantanés, les variables UEFI, les réseaux virtuels, l'organisation de la bibliothèque et les politiques de fonctionnement. Les préférences de l'utilisateur doivent pouvoir être exportées et restaurées. Les caches reconstructibles et les fichiers temporaires ne sont pas concernés.

La préservation directe de ces données ou un mécanisme fiable de sauvegarde et de restauration constituent des solutions acceptables.

### 6.2. Bases de données

L'utilisation d'une base de données reste envisageable lorsqu'elle répond à un besoin technique réel, notamment pour l'indexation, la recherche ou la mise en cache.

Elle ne doit pas compromettre la portabilité des machines virtuelles ni rendre leur récupération dépendante d'une base centralisée.

### 6.3. Sécurisation des écritures

Les écritures sensibles doivent privilégier les mécanismes atomiques lorsque le système de fichiers le permet.

Les opérations complexes portant sur plusieurs fichiers doivent privilégier des mécanismes transactionnels ou récupérables.

Une interruption ne doit pas provoquer la perte évitable de données existantes.

### 6.4. Protection des dépendances

Les dépendances entre machines virtuelles, disques, instantanés et clones doivent être identifiées avant toute opération potentiellement destructive.

Une opération compromettant une dépendance existante doit être refusée.

En cas d'incertitude, la préservation des données doit être privilégiée.

### 6.5. Évolution des formats

Les formats de persistance doivent être versionnés et documentés.

Les migrations doivent être testées et préserver les données originales lorsque les risques le justifient.

Une configuration illisible ou incompatible ne doit jamais être silencieusement remplacée par une configuration par défaut.

Le format `.wqvm` doit faire l'objet d'une documentation publique.

### 6.6. Propriété et portabilité

L'utilisateur demeure propriétaire de ses données.

Les choix architecturaux doivent favoriser leur portabilité, leur récupération et leur exploitation par des outils compatibles, conformément aux principes P-DATA et P-COMPAT.

## 7. Concurrence et opérations asynchrones

### 7.1. Parallélisme

Les opérations indépendantes doivent pouvoir être exécutées simultanément.

Le parallélisme doit être adapté aux capacités et aux ressources disponibles sur l'hôte.

### 7.2. Synchronisation

Les mécanismes de synchronisation doivent privilégier une granularité adaptée aux machines virtuelles et aux ressources concernées.

Le verrouillage global de l'application doit être évité lorsqu'une protection plus ciblée est suffisante.

### 7.3. Protection des ressources

Les opérations concurrentes incompatibles doivent être empêchées.

La protection doit également prendre en compte les ressources partagées entre plusieurs machines virtuelles.

Les règles de compatibilité entre opérations doivent être définies dans les spécifications concernées.

### 7.4. Réactivité

Les opérations longues ne doivent pas bloquer inutilement l'interface utilisateur.

Leur progression, leur état et leurs éventuelles erreurs doivent pouvoir être communiqués à l'utilisateur.

### 7.5. Annulation

Les opérations doivent pouvoir être annulées lorsque cela est techniquement possible sans compromettre l'intégrité des données.

Les points d'interruption sûrs doivent être identifiés.

Lorsqu'une opération ne peut plus être annulée, cette limitation doit être explicitement communiquée.

### 7.6. Identité immuable des opérations

La cible d'une opération doit être déterminée lors de son engagement et rester immuable jusqu'à son terme.

Une modification de la sélection dans l'interface ne doit jamais affecter la cible d'une opération en cours.

L'identité de la session d'exécution doit également être prise en compte lorsque nécessaire.

### 7.7. Gestion des défaillances

Les mécanismes de concurrence doivent prendre en compte les risques d'interblocage, les délais d'attente, les interruptions et les échecs partiels.

Les ressources doivent être libérées de manière appropriée et la récupération d'un état cohérent doit être privilégiée.

## 8. Architecture de sécurité

### 8.1. Défense en profondeur

L'architecture doit privilégier des mécanismes de protection complémentaires, adaptés aux menaces identifiées.

La sécurité ne doit pas reposer exclusivement sur un mécanisme unique lorsque plusieurs protections pertinentes peuvent être combinées.

### 8.2. Frontières de confiance

Les frontières de confiance entre l'hôte, les processus, les machines virtuelles, les comptes utilisateurs et les systèmes externes doivent être explicitement identifiées.

Les communications franchissant ces frontières doivent être contrôlées et justifiées.

### 8.3. Composants de sécurité

Les mécanismes de sécurité doivent être progressivement encapsulés dans des composants spécialisés et réutilisables.

Ils couvrent notamment les contrôles d'accès, les communications, la gestion des secrets, la validation des entrées, les privilèges et les politiques d'isolation.

Cette mutualisation ne doit pas conduire à une concentration excessive des responsabilités.

### 8.4. Moindre privilège

Chaque composant doit fonctionner avec les privilèges strictement nécessaires à ses responsabilités.

Les opérations nécessitant une élévation doivent être isolées autant que raisonnablement possible.

### 8.5. Profils d'isolation

L'architecture doit permettre une application cohérente des profils d'isolation.

Le profil standard doit satisfaire les exigences fondamentales de sécurité.

Le profil d'isolation renforcée apporte des protections complémentaires sans constituer un substitut à la sécurité du profil standard.

Les comportements précis de ces profils sont définis dans des spécifications dédiées.

### 8.6. Défaillances de sécurité

Lorsqu'une protection indispensable ne peut pas être appliquée, l'opération concernée ne doit pas se poursuivre dans un état insuffisamment sécurisé.

Les dégradations silencieuses des garanties de sécurité sont interdites.

Les limitations doivent être communiquées explicitement à l'utilisateur.

### 8.7. Absence de télémétrie

L'architecture ne doit intégrer aucun mécanisme de télémétrie, même facultatif.

Les diagnostics restent locaux. Leur transmission éventuelle doit résulter d'une démarche explicite de l'utilisateur.

### 8.8. Conformité

Les choix architecturaux de sécurité doivent respecter les principes fondamentaux et le modèle de menace.

Les décisions structurantes sont documentées et validées conformément à P-ARCH-009.

## 9. Architecture de l'interface utilisateur

### 9.1. Technologies de présentation

WinQEMU conserve WinUI 3 comme technologie principale d'interface graphique et privilégie le modèle MVVM.

Toute migration technologique structurante doit répondre à un besoin démontré et faire l'objet d'une validation préalable.

### 9.2. Séparation des responsabilités

Les vues sont responsables de la présentation et des interactions utilisateur.

Les ViewModels assurent la coordination de l'interface, la présentation des données et la transmission des commandes aux services applicatifs.

Les règles métier et les opérations techniques ne doivent pas être principalement implémentées dans la couche de présentation.

### 9.3. Maintenabilité

La concentration excessive de responsabilités dans les ViewModels doit être progressivement réduite.

Les composants de présentation doivent privilégier la spécialisation et la réutilisation lorsque cela apporte un bénéfice réel.

### 9.4. Indépendance

Le cœur métier doit rester indépendant de WinUI 3.

Les fonctionnalités communes à l'interface graphique et à la CLI doivent utiliser les mêmes services applicatifs.

### 9.5. Cohérence et accessibilité

L'architecture doit favoriser :

- La réutilisation des composants visuels.
- La cohérence des interactions.
- La centralisation des ressources linguistiques.
- La prise en charge des thèmes.
- L'accessibilité.
- La présentation compréhensible des erreurs.
- La visualisation de la progression des opérations longues.

### 9.6. Testabilité

L'architecture de présentation doit permettre l'introduction progressive de tests automatisés portant notamment sur les ViewModels, les commandes et les changements d'état.

Ces tests complètent les validations fonctionnelles et humaines définies dans TESTING.md.

## 10. Dépendances et extensibilité

### 10.1. Introduction des dépendances

Toute nouvelle dépendance doit répondre à un besoin technique ou fonctionnel identifiable.

Son évaluation doit notamment prendre en compte :

- Son utilité.
- Sa sécurité.
- Sa licence.
- Sa maintenabilité.
- Sa compatibilité.
- Son respect de la confidentialité.
- Ses contraintes de distribution.
- Sa possibilité de remplacement.

Les dépendances ayant des conséquences architecturales significatives sont soumises à une validation préalable.

### 10.2. Maîtrise des dépendances

Les dépendances doivent être identifiables, documentées et leurs versions maîtrisées lorsque cela est possible.

Leurs mises à jour doivent faire l'objet de validations adaptées.

### 10.3. Dépendances facultatives

Les dépendances indispensables doivent être distinguées des dépendances facultatives.

L'absence d'une dépendance facultative ne doit pas empêcher l'utilisation des fonctionnalités indépendantes de celle-ci.

QEMU conserve son modèle d'installation indépendante.

### 10.4. Extensibilité interne

L'architecture modulaire doit faciliter l'ajout et l'évolution des fonctionnalités sans nécessiter de modifications disproportionnées des composants existants.

Les abstractions doivent répondre à des besoins réels et non à des évolutions hypothétiques.

### 10.5. Contributions externes

WinQEMU privilégie l'enrichissement de ses fonctionnalités par des contributions directes au code source.

L'introduction d'un système de plugins ne constitue pas un objectif architectural actuel.

Elle pourra être réévaluée ultérieurement si un besoin concret apparaît, sous réserve d'une analyse architecturale et de sécurité.

### 10.6. Automatisation

L'architecture doit favoriser le développement de la CLI et les possibilités d'automatisation.

L'introduction d'API publiques, locales ou distantes, ou de mécanismes d'extension externes devra faire l'objet de décisions architecturales spécifiques.

## 11. Observabilité et diagnostic

### 11.1. Mécanismes communs

Les composants doivent privilégier des mécanismes communs de journalisation et de diagnostic.

Les événements doivent pouvoir être identifiés, classifiés et contextualisés.

### 11.2. Niveaux de journalisation

L'architecture doit permettre de distinguer différents niveaux de journalisation :

- TRACE : diagnostic technique détaillé.
- DEBUG : informations de développement.
- INFO : fonctionnement normal.
- WARN : situation anormale non bloquante.
- ERROR : échec d'une opération.
- CRITICAL : défaillance grave.

La journalisation détaillée doit pouvoir être activée temporairement lorsque nécessaire.

### 11.3. Contextualisation

Les événements doivent pouvoir être associés aux composants, machines virtuelles, sessions et opérations concernés.

Des identifiants de corrélation doivent permettre de reconstituer le déroulement d'une opération.

### 11.4. Présentation des erreurs

Les erreurs doivent être présentées de manière compréhensible pour les utilisateurs.

Les informations techniques complémentaires doivent rester accessibles aux utilisateurs avancés et aux développeurs.

Les erreurs ne doivent pas être silencieusement ignorées lorsqu'elles affectent le fonctionnement attendu.

### 11.5. Rapports de diagnostic

L'architecture doit permettre la génération de rapports de diagnostic locaux.

L'utilisateur doit pouvoir consulter leur contenu avant toute transmission volontaire.

Les secrets doivent être systématiquement exclus et les informations personnelles doivent pouvoir être occultées.

### 11.6. Conservation des journaux

Les journaux doivent faire l'objet de mécanismes de limitation de taille, de rotation et de conservation adaptée.

L'utilisateur doit pouvoir les supprimer.

Les modalités précises seront définies dans une spécification dédiée.

### 11.7. Confidentialité

Les mécanismes d'observabilité ne doivent intégrer aucune télémétrie, même facultative.

Aucune transmission automatique des données de diagnostic vers un service externe n'est autorisée.

## 12. Évolution architecturale et dette technique

### 12.1. Stratégie de transition

La transition vers l'architecture cible doit privilégier les refactorisations progressives, ciblées, compréhensibles et réversibles plutôt qu'une réécriture complète ou une restructuration massive.

Les comportements attendus doivent être préservés et les validations adaptées effectuées avant et après toute refactorisation significative, conformément aux principes P-ARCH et à TESTING.md.

### 12.2. Nature des écarts

Le projet distingue les anomalies fonctionnelles, les vulnérabilités, la dette technique et les écarts architecturaux.

Ces catégories peuvent se recouper. Leur traitement doit être déterminé par leurs conséquences réelles, et non par la seule quantité de code concernée.

### 12.3. Priorisation

Les écarts architecturaux et la dette technique significative doivent être identifiés, évalués et suivis dans le registre des écarts, sans créer de registre public parallèle.

Les priorités P1 à P4 du registre s'appliquent selon les risques et les impacts. Les règles de sécurité et d'intégrité prévalent, notamment celles relatives aux vulnérabilités critiques. Les vulnérabilités non divulguées restent traitées dans le circuit confidentiel prévu par SECURITY.md.

### 12.4. Autonomie technique encadrée

Les contributeurs humains et les agents IA peuvent prendre l'initiative de refactorisations internes conformément à P-ARCH-004, sans autorisation architecturale préalable lorsqu'elles ne constituent pas des décisions structurantes et que leurs risques sont maîtrisés.

Les modifications ayant des conséquences significatives sur la sécurité, la compatibilité, les données, les dépendances ou les fonctionnalités nécessitent une proposition documentée et une validation préalable conformément à P-ARCH-009.

L'autorisation humaine explicite de fusionner et les contrôles obligatoires restent requis dans tous les cas.

### 12.5. Décisions architecturales

Les décisions structurantes doivent être documentées dans des ADR, présentant le besoin, les options envisagées, les conséquences, les risques et la décision retenue.

Elles doivent être validées avant leur mise en œuvre. Leur implémentation et leur conformité doivent être vérifiées selon les règles de validation du projet.

L'historique des ADR doit être conservé. Une décision remplacée doit rester consultable et référencer la décision qui lui succède. Les décisions confidentielles suivent le circuit de sécurité applicable.

### 12.6. Contrôles automatisés

Les règles architecturales doivent pouvoir faire l'objet de contrôles automatisés lorsque leur utilité et leur fiabilité sont démontrées, notamment pour les dépendances, les frontières entre couches et les mécanismes communs.

Ces contrôles sont introduits progressivement. Ils complètent les autres validations et ne constituent pas une preuve exhaustive de conformité ou d'absence de télémétrie.

### 12.7. Réévaluation

L'architecture doit être réévaluée lorsque l'évolution du projet, de ses exigences, de ses risques ou de ses contraintes le justifie.

Toute modification substantielle de ce document doit être explicitement validée par le mainteneur.
