# WinQEMU — Principes fondamentaux

**Version :** 1.0  
**Statut :** Validé par le mainteneur ; version initiale  
**Document de référence :** `VISION.fr.md`

## Préambule

Ce document définit les principes fondamentaux qui encadrent la conception, le développement, la validation et la gouvernance de WinQEMU. Ils s'appliquent aux mainteneurs, aux contributeurs humains et aux agents IA.

Ces principes décrivent les garanties attendues du projet et non un état de conformité du logiciel actuel. Les écarts existants doivent être identifiés, évalués et traités progressivement. Les spécifications détaillées précisent les modalités d'application de ces principes.

## 1. Intégrité des données

### P-DATA-001 — Primauté de l'intégrité des données

La préservation des données de l'utilisateur doit primer sur la facilité d'implémentation et l'enrichissement fonctionnel.

### P-DATA-002 — Protection proportionnelle au risque

Les mécanismes de protection doivent être proportionnels aux risques et aux conséquences de chaque opération.

Les opérations non destructives ne doivent pas être inutilement entravées par des confirmations.

Les opérations destructives ou irréversibles doivent faire l'objet d'un consentement explicite et éclairé de l'utilisateur.

Les opérations présentant un risque particulièrement élevé peuvent nécessiter une confirmation renforcée.

Une confirmation utilisateur ne doit pas permettre de contourner un mécanisme indispensable à l'intégrité des données.

### P-DATA-003 — Résistance aux interruptions

WinQEMU doit privilégier les mécanismes permettant de préserver l'intégrité des données en cas d'erreur, d'interruption, d'annulation ou d'arrêt brutal de l'application.

Lorsque cela est techniquement possible, les opérations doivent être atomiques ou permettre un retour à un état cohérent.

### P-DATA-004 — Identification immuable de la cible

Toute opération doit rester associée à la machine virtuelle ou à la ressource initialement ciblée, indépendamment des interactions ultérieures de l'utilisateur avec l'application.

### P-DATA-005 — Protection des dépendances

Une ressource utilisée par une ou plusieurs machines virtuelles ne doit pas être supprimée ou modifiée d'une manière susceptible de compromettre leur fonctionnement.

### P-DATA-006 — Visibilité des erreurs

Toute erreur susceptible de compromettre l'intégrité ou la persistance des données doit être explicitement signalée.

WinQEMU ne doit jamais présenter une opération ayant échoué comme ayant réussi.

## 2. Sécurité et isolation

### P-SEC-001 — Sécurité dès la conception (Security by Design)

La sécurité doit être intégrée dès la conception des fonctionnalités de WinQEMU.

Elle ne doit pas reposer exclusivement sur les connaissances techniques, la vigilance ou les actions de l'utilisateur.

WinQEMU doit assumer la responsabilité de sécuriser ses propres mécanismes d'intégration, de communication et de gestion des machines virtuelles.

### P-SEC-002 — Équilibre entre sécurité et expérience utilisateur

WinQEMU doit proposer une expérience fonctionnelle et confortable dès la création d'une machine virtuelle.

Les fonctionnalités d'intégration courantes doivent être activées par défaut dès lors que leur niveau de sécurité est jugé acceptable.

Les utilisateurs ne doivent pas être contraints d'effectuer une succession de configurations manuelles pour bénéficier des fonctionnalités essentielles de l'application.

Les fonctionnalités nécessitant un accès sensible ou étendu aux ressources de l'hôte doivent faire l'objet d'une activation explicite.

### P-SEC-003 — Isolation maîtrisée

Les machines virtuelles doivent rester isolées les unes des autres, sauf configuration volontaire de l'utilisateur.

Les mécanismes d'intégration entre l'hôte et les invités ne doivent pas provoquer de communication, de partage de données ou d'accès aux ressources non souhaités.

Les échanges de données doivent rester limités aux systèmes et aux ressources concernés par l'opération.

### P-SEC-004 — Principe du moindre privilège

Chaque composant, service, processus ou programme invité doit disposer uniquement des privilèges nécessaires à l'accomplissement de sa fonction.

L'utilisation de privilèges élevés doit être justifiée par une nécessité technique ou fonctionnelle.

### P-SEC-005 — Absence de confiance implicite

Les données provenant des machines virtuelles, des fichiers importés, des configurations externes et des canaux de communication doivent être considérées comme potentiellement non fiables.

Elles doivent faire l'objet de mécanismes de validation adaptés avant leur utilisation.

### P-SEC-006 — Protection des secrets

Les mots de passe, clés de chiffrement, jetons et autres informations sensibles doivent être protégés pendant leur stockage, leur transmission et leur utilisation.

Ils ne doivent pas être exposés inutilement dans les journaux, les fichiers temporaires ou les interfaces de communication.

### P-SEC-007 — Sécurisation des communications

Les canaux de communication utilisés par WinQEMU doivent être protégés contre les accès non autorisés, les manipulations et les interférences provenant de processus ou d'utilisateurs tiers.

### P-SEC-008 — Transparence des modifications de sécurité

WinQEMU ne doit pas affaiblir silencieusement les mécanismes de sécurité du système hôte ou des systèmes invités.

Toute modification significative de ces mécanismes doit être justifiée, documentée et portée à la connaissance de l'utilisateur.

### P-SEC-009 — Contrôle des fonctionnalités d'intégration

L'utilisateur doit pouvoir désactiver les fonctionnalités d'intégration entre l'hôte et les machines virtuelles, notamment lorsqu'il souhaite utiliser un environnement davantage isolé.

### P-SEC-010 — Traitement des vulnérabilités

Les vulnérabilités doivent être évaluées et traitées en fonction de leur gravité, de leur exploitabilité et de leurs conséquences potentielles.

Les vulnérabilités critiques connues affectant WinQEMU doivent bloquer la publication d'une nouvelle version qui resterait affectée. Les vulnérabilités de ses dépendances doivent être évaluées selon leur applicabilité et les possibilités de mitigation, conformément au modèle de menace.

### P-SEC-011 — Proportionnalité et pérennité des protections

Les mécanismes de sécurité doivent apporter une protection réelle, proportionnée aux risques et durablement maintenable par le projet.

Leur conception doit tenir compte des ressources disponibles, des coûts de maintenance et des conséquences d'une défaillance ou d'une obsolescence du mécanisme.

Un mécanisme dont la maintenance ne peut raisonnablement être assurée ne doit pas être présenté comme une garantie de sécurité. Ses limites doivent être documentées.

WinQEMU n'a pas vocation à maintenir une base exhaustive des vulnérabilités de ses dépendances ni à bloquer automatiquement leurs versions sur la base d'un catalogue de CVE. Les vulnérabilités externes significatives identifiées doivent néanmoins être évaluées et, lorsque nécessaire, faire l'objet d'un avis, d'une recommandation de mise à jour ou d'une mesure de réduction du risque.

### P-SEC-012 — Absence de télémétrie

WinQEMU ne doit intégrer aucun mécanisme de télémétrie, même facultatif. Cette exigence s'applique également aux dépendances intégrées et aux services tiers utilisés par l'application.

Les diagnostics locaux restent autorisés. Leur transmission doit résulter d'une action volontaire de l'utilisateur et limiter l'exposition des informations personnelles et sensibles.

Les communications réseau de l'application doivent répondre à un besoin fonctionnel légitime et documenté. WinQEMU ne garantit pas l'absence de télémétrie propre aux systèmes ou logiciels externes qu'il ne contrôle pas.

## 3. Expérience utilisateur

### P-UX-001 — Simplicité des opérations courantes

Les opérations courantes doivent être réalisables avec un minimum d'interactions et sans connaissances techniques approfondies de QEMU.

La complexité technique doit être prise en charge par WinQEMU chaque fois que cela est possible.

### P-UX-002 — Configuration intelligente par défaut

WinQEMU doit sélectionner automatiquement les paramètres les plus adaptés en fonction :

- Du système d'exploitation invité détecté ou sélectionné.
- De l'architecture du système invité.
- Des capacités matérielles du système hôte.
- Des mécanismes d'accélération disponibles.
- Des contraintes de compatibilité.
- Des fonctionnalités prises en charge par QEMU.

Les paramètres par défaut doivent permettre une utilisation de la machine virtuelle dans de bonnes conditions de fonctionnement, de compatibilité et de performances.

### P-UX-003 — Accessibilité progressive des paramètres avancés

Les paramètres avancés doivent rester accessibles sans complexifier inutilement les opérations courantes.

Les utilisateurs débutants et expérimentés doivent pouvoir utiliser la même application sans que les besoins des uns compromettent ceux des autres.

### P-UX-004 — Liberté de configuration

L'utilisateur doit pouvoir modifier les paramètres recommandés automatiquement par WinQEMU.

Les configurations incompatibles doivent être identifiées et accompagnées d'une explication compréhensible.

### P-UX-005 — Cohérence de l'interface

Les composants graphiques, les interactions, les terminologies et les comportements doivent rester cohérents dans l'ensemble de l'application.

Une attention particulière doit être portée au respect des conventions ergonomiques de Windows.

### P-UX-006 — Clarté des messages d'erreur

Les messages d'erreur doivent permettre à l'utilisateur de comprendre :

- Ce qui s'est produit.
- Pourquoi l'opération a échoué, lorsque la cause est connue.
- Quelles sont les conséquences.
- Comment résoudre le problème, lorsque cela est possible.

Les informations techniques détaillées doivent rester accessibles pour faciliter le diagnostic.

### P-UX-007 — Réactivité de l'interface

Les opérations longues ne doivent pas bloquer inutilement l'interface utilisateur.

Lorsqu'une opération peut être interrompue sans compromettre l'intégrité des données, un mécanisme d'annulation doit être privilégié.

### P-UX-008 — Visibilité des opérations

L'utilisateur doit pouvoir connaître l'état des machines virtuelles et des opérations en cours.

Les opérations longues doivent afficher leur progression lorsque celle-ci peut être déterminée.

### P-UX-009 — Fonctionnalités réellement opérationnelles

Tout paramètre, bouton ou fonctionnalité exposé dans l'interface doit correspondre à un comportement réel de l'application.

Les fonctionnalités indisponibles ou incompatibles doivent être clairement identifiées et leur indisponibilité expliquée.

### P-UX-010 — Accessibilité et internationalisation

WinQEMU doit favoriser l'accessibilité de son interface, notamment par la navigation au clavier, la lisibilité et la prise en charge des technologies d'assistance.

L'architecture de l'application doit permettre sa traduction dans différentes langues.

### P-UX-011 — Amélioration continue de l'expérience utilisateur

Les évolutions ergonomiques et les fonctionnalités facilitant les opérations quotidiennes doivent être considérées comme des contributions à part entière à la qualité du produit, indépendamment de leur complexité technique.

## 4. Rétrocompatibilité et portabilité

### P-COMPAT-001 — Souveraineté des données

Les machines virtuelles, leurs disques, leurs configurations et leurs données appartiennent à l'utilisateur.

WinQEMU ne doit pas introduire de mécanisme visant à rendre l'utilisateur dépendant de l'application pour accéder à ses propres données.

### P-COMPAT-002 — Rétrocompatibilité

Les évolutions de WinQEMU doivent préserver la capacité à utiliser les machines virtuelles créées avec les versions précédentes de l'application.

Une mise à jour ne doit pas rendre inutilisable une machine virtuelle existante sans proposer un mécanisme de migration adapté.

### P-COMPAT-003 — Migration sécurisée

Toute évolution du format de configuration nécessitant une migration doit être réalisée de manière sécurisée.

Les migrations doivent être déterministes, testées et documentées.

Lorsque cela est techniquement possible, les données originales doivent être conservées jusqu'à la validation de la migration.

Un échec de migration ne doit pas entraîner la perte ou la corruption des données existantes.

### P-COMPAT-004 — Indépendance du stockage

Les données des machines virtuelles doivent être conservées indépendamment du cycle de vie de l'application.

L'installation, la mise à jour, la réinitialisation ou la désinstallation de WinQEMU ne doivent pas entraîner la suppression des machines virtuelles de l'utilisateur.

### P-COMPAT-005 — Utilisation de formats ouverts

WinQEMU doit privilégier les formats ouverts, standards et documentés.

L'introduction d'un format spécifique à WinQEMU doit être justifiée par une nécessité fonctionnelle ou technique.

Les formats spécifiques au projet doivent être documentés publiquement.

### P-COMPAT-006 — Interopérabilité

WinQEMU doit favoriser l'importation et l'exportation des machines virtuelles depuis et vers d'autres solutions de virtualisation.

Les limitations et les éventuelles pertes de fonctionnalités associées à ces opérations doivent être clairement indiquées à l'utilisateur.

### P-COMPAT-007 — Exploitabilité indépendante

Les disques virtuels et les données des machines virtuelles doivent rester exploitables en dehors de WinQEMU, sous réserve de leurs contraintes techniques, de leur chiffrement et de leurs dépendances.

### P-COMPAT-008 — Compatibilité des dépendances

Les évolutions de QEMU et des autres dépendances de WinQEMU doivent faire l'objet de vérifications de compatibilité.

Une mise à jour d'une dépendance ne doit pas être considérée comme anodine et doit être soumise à des tests adaptés.

## 5. Tests et qualité

### P-TEST-001 — Fiabilité des résultats de test

Un test ne peut être considéré comme réussi que si le scénario prévu a effectivement été exécuté et que les vérifications attendues ont été réalisées avec succès.

Un test qui n'exécute pas son scénario ou qui contourne ses vérifications ne doit jamais être considéré comme réussi.

Un échec explicite doit toujours être préféré à un succès trompeur.

### P-TEST-002 — Vérification des prérequis

Les prérequis nécessaires à l'exécution des tests doivent être explicitement vérifiés.

L'indisponibilité d'une dépendance obligatoire doit entraîner un échec explicite de la validation.

Aucun test obligatoire ne doit pouvoir se terminer prématurément avec un statut de réussite en raison d'un prérequis manquant.

### P-TEST-003 — Transparence des résultats

Les rapports de tests doivent distinguer clairement les tests réussis, échoués et ignorés.

Tout test ignoré doit être accompagné d'une justification.

L'absence d'exécution d'un test obligatoire doit empêcher la validation de la campagne de tests concernée.

### P-TEST-004 — Non-régression

Toute correction d'anomalie doit, lorsque cela est techniquement possible, être accompagnée d'un test permettant de détecter sa réapparition.

Les fonctionnalités existantes doivent être protégées contre les régressions introduites par les évolutions du logiciel.

### P-TEST-005 — Critères d'acceptation

Toute nouvelle fonctionnalité doit disposer de critères d'acceptation vérifiables.

Les tests doivent vérifier les comportements attendus définis dans les spécifications, et non uniquement reproduire les comportements de l'implémentation existante.

### P-TEST-006 — Validation proportionnelle aux risques

L'effort de validation doit être proportionnel à la criticité des fonctionnalités et aux conséquences potentielles d'un dysfonctionnement.

Les fonctionnalités impliquant la sécurité, l'intégrité des données et la persistance des machines virtuelles doivent faire l'objet d'une attention particulière.

### P-TEST-007 — Reproductibilité

Les tests doivent être reproductibles dans des environnements documentés.

Les dépendances, les conditions d'exécution et les versions utilisées doivent pouvoir être identifiées.

### P-TEST-008 — Complémentarité des validations

Les tests automatisés doivent être complétés par des validations fonctionnelles et manuelles lorsque cela est nécessaire.

Les validations manuelles doivent être documentées afin de pouvoir être reproduites.

### P-TEST-009 — Pertinence de la couverture

La couverture du code constitue un indicateur de qualité, mais ne constitue pas à elle seule une preuve de fiabilité.

La pertinence des scénarios et des assertions doit primer sur la recherche d'un pourcentage de couverture.

### P-TEST-010 — Intégrité des tests

Un développeur ou un agent IA ne doit jamais supprimer, désactiver, contourner ou affaiblir un test dans le seul but de faire réussir une implémentation incorrecte.

Toute modification des comportements attendus par les tests doit être justifiée par une correction légitime du test ou une évolution validée des exigences.

### P-TEST-011 — Conditions de publication

La publication d'une nouvelle version de WinQEMU nécessite la réussite des campagnes de tests obligatoires.

Les défauts critiques connus doivent bloquer la publication.

### P-TEST-012 — Validation des mécanismes de validation

Les mécanismes d'intégration continue et d'exécution des tests doivent eux-mêmes faire l'objet de vérifications.

Il doit notamment être possible de démontrer que l'indisponibilité d'une dépendance obligatoire ou l'échec d'un test empêche effectivement la validation d'une modification.

## 6. Architecture et maintenabilité

### P-ARCH-001 — Maintenabilité du code

L'architecture de WinQEMU doit favoriser la compréhension, la maintenance, l'évolution et la testabilité du code.

Les choix techniques ne doivent pas privilégier systématiquement la rapidité d'implémentation au détriment de la maintenabilité à long terme.

### P-ARCH-002 — Séparation des responsabilités

Les composants doivent disposer de responsabilités clairement identifiées.

La concentration excessive de responsabilités, les couplages inutiles et les duplications de logique doivent être progressivement réduits.

### P-ARCH-003 — Maîtrise de la dette technique

La dette technique doit être identifiée, documentée, évaluée et traitée progressivement.

Son traitement constitue une activité légitime du développement de WinQEMU, au même titre que les corrections d'anomalies et l'ajout de fonctionnalités.

### P-ARCH-004 — Autonomie technique encadrée

Les développeurs et les agents IA sont autorisés à prendre l'initiative de refactorisations techniques visant à améliorer la qualité, la maintenabilité, la sécurité ou la testabilité du code.

Cette autonomie reste conditionnée au respect des spécifications, des principes fondamentaux et des mécanismes de validation du projet.

### P-ARCH-005 — Préservation des comportements

Une refactorisation doit préserver les comportements fonctionnels attendus de l'application.

Toute modification volontaire d'un comportement fonctionnel doit être identifiée comme telle et faire l'objet d'une validation appropriée.

Les comportements existants qui contredisent les spécifications ne doivent pas être considérés comme des exigences à préserver.

### P-ARCH-006 — Sécurisation des refactorisations

Toute refactorisation significative doit être précédée d'une analyse de ses impacts et des risques de régression.

Les comportements concernés doivent disposer de mécanismes de validation suffisants avant la modification.

Les tests doivent être réellement exécutés avant et après la refactorisation.

Une refactorisation ne doit pas introduire de régression connue.

### P-ARCH-007 — Progressivité et réversibilité

Les refactorisations doivent privilégier des modifications progressives, ciblées, compréhensibles et réversibles.

Les restructurations massives doivent être évitées lorsqu'une approche incrémentale permet d'atteindre le même objectif.

### P-ARCH-008 — Séparation des évolutions

Les refactorisations importantes doivent, dans la mesure du possible, être séparées des évolutions fonctionnelles.

Chaque modification doit disposer d'un objectif clairement identifiable afin de faciliter sa revue, sa validation et son éventuelle annulation.

### P-ARCH-009 — Décisions architecturales structurantes

Toute modification architecturale ayant des conséquences significatives sur la sécurité, la compatibilité, les données, les dépendances ou les fonctionnalités doit faire l'objet d'une proposition documentée et d'une validation préalable.

Les conséquences techniques et fonctionnelles doivent être présentées dans des termes compréhensibles par les mainteneurs du projet.

### P-ARCH-010 — Testabilité

La capacité à tester un composant doit être prise en compte dans les choix architecturaux.

Les difficultés de validation ne doivent pas justifier l'absence systématique de tests, mais doivent pouvoir motiver une amélioration de l'architecture.

### P-ARCH-011 — Simplicité architecturale

WinQEMU doit privilégier les solutions techniques les plus simples permettant de satisfaire les exigences du projet.

Les abstractions, dépendances et mécanismes complexes doivent être justifiés par un besoin réel.

### P-ARCH-012 — Indépendance des connaissances

Le code et les décisions architecturales doivent rester compréhensibles et exploitables par des développeurs humains, indépendamment des agents IA ayant participé à leur conception.

## 7. Processus de développement

### P-DEV-001 — Protection de la branche principale

La branche `main` constitue la référence du développement de WinQEMU.

Elle doit être protégée contre les modifications directes et les intégrations non validées.

Les modifications doivent être intégrées au moyen de Pull Requests.

### P-DEV-002 — Isolation des modifications

Chaque évolution doit être réalisée dans une branche dédiée.

Une Pull Request doit poursuivre un objectif clairement identifié et limiter les modifications sans rapport avec cet objectif.

### P-DEV-003 — Validation humaine obligatoire

Toute fusion d'une Pull Request dans la branche principale doit faire l'objet d'une validation explicite par un mainteneur humain.

Un agent IA ne doit jamais décider seul de fusionner sa propre Pull Request, indépendamment des résultats des tests ou de la nature des modifications.

### P-DEV-004 — Intégration continue obligatoire

Toute Pull Request doit satisfaire aux contrôles obligatoires d'intégration continue avant sa fusion.

La validation humaine ne doit pas se substituer aux contrôles techniques obligatoires.

### P-DEV-005 — Transparence des modifications

Chaque Pull Request doit présenter :

- L'objectif de la modification.
- Les raisons qui la justifient.
- Les composants et fonctionnalités concernés.
- Les éventuels impacts fonctionnels.
- Les risques identifiés.
- Les tests réalisés et leurs résultats.
- Les limitations ou incertitudes restantes.
- Les spécifications et décisions architecturales concernées.

Ces informations doivent être compréhensibles par un mainteneur ne disposant pas nécessairement d'une expertise approfondie en développement logiciel.

### P-DEV-006 — Revue des modifications

Toute modification doit faire l'objet d'une revue adaptée à sa complexité et à sa criticité.

Pour les modifications sensibles, une revue indépendante de leur auteur doit être privilégiée.

Cette revue peut être réalisée par un contributeur humain ou par un autre agent IA, sans se substituer à la validation humaine finale.

### P-DEV-007 — Maîtrise du périmètre des modifications

Les modifications doivent rester cohérentes avec l'objectif initial de la Pull Request.

Toute extension significative du périmètre doit être identifiée et justifiée.

Les modifications sans rapport direct avec l'objectif initial doivent, dans la mesure du possible, être traitées séparément.

### P-DEV-008 — Traçabilité des décisions

Les modifications doivent pouvoir être reliées aux besoins, anomalies, spécifications ou décisions architecturales qui les justifient.

L'historique du projet doit permettre de comprendre les raisons d'une évolution, et pas uniquement son contenu technique.

### P-DEV-009 — Réversibilité

Les modifications doivent être organisées de manière à faciliter leur identification, leur isolation et leur annulation en cas de régression.

Les conséquences d'un éventuel retour à une version précédente doivent être évaluées pour les modifications affectant les données persistantes.

### P-DEV-010 — Absence de contournement des validations

Les mécanismes de protection des branches, les contrôles d'intégration continue et les exigences de validation ne doivent pas être désactivés ou contournés dans le seul but de permettre l'intégration d'une modification.

## 8. Documentation et spécifications

### P-SPEC-001 — Développement piloté par les spécifications

WinQEMU adopte une approche de développement piloté par les spécifications (Spec-Driven Development).

Les spécifications définissent les comportements attendus de l'application et constituent une référence pour leur implémentation et leur validation.

### P-SPEC-002 — Hiérarchie documentaire

Les documents du projet respectent la hiérarchie suivante, par ordre de priorité décroissante :

1. Vision du projet.
2. Principes fondamentaux.
3. Modèle de menace.
4. Spécifications fonctionnelles et techniques.
5. Décisions architecturales (ADR).
6. Implémentation et tests.

Un élément de niveau inférieur ne doit pas contredire un élément de niveau supérieur sans révision explicite et validée de ce dernier.

### P-SPEC-003 — Formalisme proportionnel

Le niveau de formalisation des spécifications doit être proportionnel à la complexité, à la criticité et aux conséquences des modifications envisagées.

La démarche documentaire ne doit pas introduire de contraintes disproportionnées par rapport à la valeur de la modification.

### P-SPEC-004 — Spécification préalable des évolutions

Toute nouvelle fonctionnalité ou modification volontaire d'un comportement fonctionnel doit faire l'objet d'une spécification préalable validée.

Cette spécification peut être succincte lorsque la modification est simple.

Les corrections conformes aux exigences existantes et les refactorisations internes ne nécessitent pas systématiquement de nouvelles spécifications.

### P-SPEC-005 — Distinction entre l'existant et l'attendu

Le comportement actuel du code ne constitue pas automatiquement une exigence légitime.

Toute divergence entre une spécification validée et l'implémentation doit être identifiée et analysée.

Une spécification ne doit pas être modifiée dans le seul but de justifier une implémentation incorrecte.

### P-SPEC-006 — Exigences vérifiables

Les spécifications doivent définir des exigences suffisamment précises pour permettre leur implémentation et leur validation.

Les comportements attendus doivent être accompagnés de critères d'acceptation adaptés.

### P-SPEC-007 — Traçabilité

Les exigences doivent disposer d'identifiants permettant de les référencer dans les Pull Requests, les décisions architecturales et les tests.

La traçabilité doit permettre de déterminer comment une exigence est implémentée et vérifiée.

### P-SPEC-008 — Cohérence documentaire

Toute modification affectant une spécification ou une décision documentée doit être accompagnée de la mise à jour des documents concernés.

La documentation et le code doivent évoluer de manière cohérente.

### P-SPEC-009 — Décisions architecturales

Les décisions architecturales significatives doivent être documentées au moyen d'ADR (Architecture Decision Records).

Ces documents doivent notamment préciser le contexte, la décision retenue, les alternatives envisagées et les conséquences identifiées.

### P-SPEC-010 — Documentation accessible

La documentation doit être compréhensible par les contributeurs humains et exploitable par les agents IA.

Elle doit permettre de comprendre le fonctionnement du projet sans dépendre de l'historique des conversations avec un agent IA particulier.

### P-SPEC-011 — Documentation versionnée

Les spécifications, les principes et les décisions architecturales doivent être conservés et versionnés dans le dépôt du projet.

Leurs évolutions doivent être soumises aux mêmes mécanismes de validation humaine que les modifications du code.

### P-SPEC-012 — Politique linguistique

Le français constitue la langue de référence des documents fondateurs (vision, principes fondamentaux et modèle de menace).

Les traductions anglaises de ces documents doivent être fidèles. En cas de divergence, la version française fait foi.

Les modifications des documents fondateurs doivent être répercutées simultanément dans les deux langues.

L'anglais est privilégié pour le code source, les identifiants techniques, les commits et les descriptions des Pull Requests.

La langue ne doit pas constituer un obstacle aux contributions communautaires.

## 9. Utilisation des agents IA

### P-AI-001 — Indépendance technologique

Le développement de WinQEMU ne doit pas dépendre exclusivement d'un agent IA, d'un modèle ou d'un fournisseur particulier.

Le projet doit pouvoir être développé, compris et maintenu par des développeurs humains, avec ou sans assistance de l'intelligence artificielle.

### P-AI-002 — Respect des exigences

Les agents IA doivent respecter la vision, les principes fondamentaux, les spécifications validées et les décisions architecturales du projet.

Ils ne doivent pas modifier unilatéralement les exigences pour les adapter à leur implémentation.

### P-AI-003 — Transparence

Les agents IA doivent distinguer explicitement :

- Les faits vérifiés.
- Les hypothèses.
- Les déductions.
- Les recommandations.
- Les incertitudes.
- Les limitations de leurs analyses.

Une hypothèse ne doit jamais être présentée comme un fait établi.

### P-AI-004 — Autonomie technique encadrée

Les agents IA sont autorisés à proposer et à prendre des décisions techniques dans les limites définies par les principes fondamentaux du projet.

Cette autonomie doit permettre au mainteneur de bénéficier de leur expertise sans nécessiter une validation humaine systématique de chaque détail d'implémentation.

### P-AI-005 — Devoir de contradiction

Les agents IA ne doivent pas chercher systématiquement à satisfaire les demandes du mainteneur sans en évaluer la pertinence et les conséquences.

Ils doivent notamment remettre en question une demande lorsqu'elle :

- Contredit une spécification ou un principe fondamental.
- Introduit un risque de sécurité.
- Menace l'intégrité des données.
- Risque d'introduire une régression.
- Augmente inutilement la complexité ou la dette technique.
- Repose sur une hypothèse incorrecte.
- Peut être satisfaite par une solution significativement plus adaptée.

La contradiction doit être argumentée, constructive et accompagnée d'alternatives lorsque cela est possible.

### P-AI-006 — Devoir d'alerte

Les agents IA doivent signaler les anomalies, vulnérabilités, incohérences et risques significatifs découverts au cours de leurs travaux, même lorsque ceux-ci ne concernent pas directement la demande initiale.

Ils ne doivent toutefois pas entreprendre automatiquement des modifications sans rapport avec le périmètre de leur intervention.

### P-AI-007 — Suspension en cas de contradiction majeure

Lorsqu'une demande présente une contradiction significative avec les principes fondamentaux ou les exigences validées, l'agent IA doit suspendre les modifications concernées.

Il doit présenter au mainteneur les conséquences, les risques et les alternatives envisageables afin de permettre un arbitrage éclairé.

### P-AI-008 — Vérification des affirmations techniques

Les agents IA doivent vérifier leurs affirmations techniques à partir du code source, des tests, de la documentation officielle ou d'autres sources fiables.

Ils ne doivent pas prétendre avoir exécuté un test, vérifié un comportement ou validé une fonctionnalité lorsque cette opération n'a pas réellement été effectuée.

### P-AI-009 — Remise en question des décisions antérieures

Les agents IA doivent pouvoir remettre en question leurs propres implémentations, leurs recommandations passées et les décisions prises par d'autres agents.

Une décision antérieure ne constitue pas, à elle seule, une justification suffisante de sa pertinence.

### P-AI-010 — Transmission des connaissances

Les connaissances nécessaires à la compréhension et à la maintenance de WinQEMU doivent être conservées dans le dépôt du projet.

Elles ne doivent pas dépendre exclusivement de la mémoire, du contexte conversationnel ou de l'historique d'un agent IA.

### P-AI-011 — Autorité humaine

Les agents IA assistent les mainteneurs dans leurs décisions, mais ne se substituent pas à leur autorité.

Les modifications de la vision, des principes fondamentaux et des exigences validées restent soumises à une décision humaine explicite.

La fusion des Pull Requests reste soumise à une validation humaine obligatoire.

### P-AI-012 — Absence de confiance implicite dans le code généré

Le code produit par un agent IA doit être soumis aux mêmes exigences de qualité, de sécurité, de maintenabilité et de validation que le code produit par un développeur humain.

L'origine d'une modification ne constitue ni une garantie de qualité ni une justification pour réduire les contrôles.

## 10. Contributions et gouvernance

### P-GOV-001 — Ouverture à tous

WinQEMU accueille les contributions de toute personne souhaitant participer à son évolution, indépendamment de son niveau d'expérience, de sa formation, de son statut professionnel ou de ses compétences techniques.

Les étudiants, les développeurs débutants, les développeurs expérimentés et les utilisateurs non développeurs doivent pouvoir contribuer au projet.

### P-GOV-002 — Évaluation objective des contributions

Les contributions doivent être évaluées selon leur pertinence, leur qualité, leur valeur ajoutée et leur conformité aux principes du projet.

L'expérience, les diplômes ou la réputation d'un contributeur ne doivent pas constituer, à eux seuls, des critères d'acceptation ou de rejet.

### P-GOV-003 — Reconnaissance de toutes les contributions

Aucune contribution ne doit être considérée comme négligeable en raison de sa taille ou de sa simplicité.

Les corrections mineures, les améliorations ergonomiques, les traductions, les signalements d'anomalies, les tests et la documentation participent pleinement à l'évolution du projet.

### P-GOV-004 — Apprentissage et transmission

WinQEMU doit favoriser un environnement propice à l'apprentissage, au partage de connaissances et à la progression des contributeurs.

Les revues de code et les échanges techniques doivent privilégier une approche constructive, argumentée et respectueuse.

### P-GOV-005 — Égalité des exigences de qualité

Toutes les contributions doivent respecter les exigences de qualité, de sécurité, de maintenabilité et de validation du projet.

Ces exigences s'appliquent indépendamment de l'expérience du contributeur et de son éventuelle utilisation d'agents IA.

L'accompagnement des contributeurs doit être privilégié lorsque leur proposition nécessite des améliorations.

### P-GOV-006 — Gouvernance évolutive

La gouvernance de WinQEMU doit pouvoir évoluer en fonction de la maturité du projet et du développement de sa communauté.

Son organisation ne doit pas constituer un obstacle à l'arrivée de nouveaux mainteneurs ou à la répartition progressive des responsabilités.

### P-GOV-007 — Délégation des responsabilités

Le mainteneur principal peut déléguer des responsabilités techniques, fonctionnelles ou décisionnelles à des contributeurs de confiance.

Cette délégation doit reposer sur la fiabilité, la qualité des contributions, le respect des principes du projet et la confiance acquise au fil de la collaboration.

### P-GOV-008 — Débat et contradiction

Les décisions techniques et fonctionnelles doivent pouvoir être discutées et remises en question par l'ensemble des contributeurs.

Les désaccords doivent être traités sur la base d'arguments, de faits vérifiables et des intérêts du projet.

### P-GOV-009 — Transparence des décisions

Les décisions significatives concernant l'évolution de WinQEMU doivent être documentées et leurs motivations rendues accessibles à la communauté, sous réserve des impératifs de confidentialité et de sécurité.

### P-GOV-010 — Continuité du projet

L'organisation, la documentation et la répartition des responsabilités doivent permettre à WinQEMU de poursuivre son développement indépendamment de la disponibilité de son fondateur.

La transmission de la direction du projet à d'autres mainteneurs doit rester possible dans le respect de sa vision et de ses valeurs fondamentales.
