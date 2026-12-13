# WinQEMU — Modèle de menace

**Version :** 1.0  
**Statut :** Validé par le mainteneur ; version initiale  
**Documents de référence :** `VISION.fr.md`, `PRINCIPLES.fr.md` (v1.0)  
**État des lieux de référence :** audit du 11 décembre 2026, commit `4f9b3a7`

## Préambule

Ce modèle définit les frontières de confiance, les actifs à protéger, les menaces prises en compte et les limites de responsabilité de WinQEMU. Il décrit les objectifs de sécurité du projet, et non une certification de conformité de l'application actuelle.

WinQEMU est une application de virtualisation et d'émulation locale sous Windows fondée sur QEMU. Le modèle couvre l'hôte, les systèmes invités, leurs mécanismes d'intégration, les fichiers externes, les réseaux et la chaîne de développement et de distribution. L'administration distante, éventuelle évolution future, nécessitera une révision du modèle avant son introduction. L'orchestration d'infrastructures et le confinement spécialisé des logiciels malveillants sont hors vocation du produit.

La sécurité doit être intégrée à la conception. Les utilisateurs débutants doivent bénéficier d'une expérience confortable sans être contraints de maîtriser les mécanismes techniques qui assurent leur protection. Les exigences fondamentales s'appliquent à tous les profils de configuration.

## Actifs et frontières de confiance

| Actif | Propriété à préserver |
|---|---|
| Hôte Windows et ressources locales | Intégrité, confidentialité, respect des permissions |
| Machines virtuelles, disques, instantanés, clones et descripteurs | Intégrité, confidentialité, disponibilité et dépendances |
| Secrets, mots de passe et clés | Confidentialité et accès autorisé |
| Systèmes et comptes invités | Respect des frontières de privilèges |
| Presse-papiers, transferts et dossiers partagés | Limitation des échanges aux ressources et systèmes autorisés |
| Canaux de contrôle et d'intégration | Accès autorisé, intégrité des communications |
| Réseaux virtuels et connexions externes | Respect de la configuration et de l'isolation choisies |
| Code, dépendances, compilation et distribution | Authenticité, intégrité et maîtrise des accès |

Frontières principales : entre comptes et processus de l'hôte ; entre WinQEMU, QEMU et chaque invité ; entre les invités ; entre les utilisateurs d'un même invité ; entre l'application et les fichiers externes ; entre les réseaux virtuels et physiques ; entre le dépôt, les dépendances, la compilation et la distribution.

L'utilisateur autorisé de l'hôte peut administrer ses VM dans les limites de ses permissions. Les autres comptes, processus, invités, données externes et réseaux ne bénéficient d'aucune confiance implicite. QEMU, Windows, WHPX et les composants matériels participent à l'isolation mais ne constituent pas une garantie absolue.

## 1. Confiance envers les systèmes invités

### Hypothèse de confiance

Tout système invité exécuté par WinQEMU doit être considéré comme potentiellement compromis, indépendamment de son origine, de son système d'exploitation ou de son usage prévu.

Les données et les communications provenant d'un système invité ne doivent bénéficier d'aucune confiance implicite. Les fonctionnalités d'intégration doivent être conçues en tenant compte de cette hypothèse.

WinQEMU doit chercher à préserver l'isolation des systèmes invités, à limiter les accès non autorisés aux ressources de l'hôte et à empêcher les interactions non souhaitées entre machines virtuelles.

WinQEMU ne prétend toutefois pas constituer une solution spécialisée de confinement ou d'analyse de logiciels malveillants. Le niveau d'isolation dépend également des garanties et des limitations de QEMU, de Windows et des mécanismes matériels de virtualisation.

### Profils d'isolation des machines virtuelles

**Profil standard.** Il privilégie une expérience utilisateur confortable et immédiatement fonctionnelle. Les mécanismes d'intégration courants, notamment le presse-papiers et le glisser-déposer, sont activés par défaut sous réserve du respect des exigences de sécurité. Les accès sensibles ou étendus aux ressources de l'hôte, notamment le partage de dossiers locaux, nécessitent une configuration explicite. Les échanges ne doivent pas être propagés indistinctement à d'autres invités.

**Profil d'isolation renforcée.** WinQEMU doit proposer une action simple permettant de renforcer l'isolation d'une VM en désactivant les mécanismes d'intégration sensibles. L'utilisateur doit pouvoir identifier les fonctionnalités désactivées et comprendre les conséquences de la configuration. Les paramètres précis, notamment ceux du réseau, des outils invités, des périphériques physiques et du presse-papiers, seront définis dans une spécification fonctionnelle dédiée.

Ce profil réduit la surface d'attaque ; il ne constitue pas une garantie absolue de confinement de logiciels malveillants. Il ne se substitue pas à la sécurisation du profil standard et des composants de WinQEMU.

## 2. Confiance envers le système hôte

### Utilisateurs autorisés

Un utilisateur Windows doit pouvoir administrer les machines virtuelles et les ressources pour lesquelles il dispose des autorisations nécessaires.

### Autres utilisateurs du système hôte

Les autres comptes Windows non privilégiés doivent être considérés comme potentiellement hostiles. WinQEMU doit empêcher les accès non autorisés aux configurations, aux disques virtuels, aux secrets et aux canaux de communication des VM, dans les limites des permissions du système de fichiers et du système d'exploitation.

### Processus locaux

Les processus locaux ne doivent bénéficier d'aucune confiance implicite. Une communication sur une adresse de loopback ne constitue pas à elle seule une garantie de sécurité.

Les canaux de contrôle de QEMU et les mécanismes de communication de WinQEMU doivent être protégés contre les accès et interférences non autorisés.

### Processus exécutés sous une identité commune

WinQEMU doit limiter les risques liés aux processus malveillants exécutés sous le même compte Windows que l'application. Une isolation complète entre processus disposant des mêmes privilèges et autorisations ne peut toutefois être garantie.

### Administrateurs et compromission de l'hôte

La protection contre un administrateur Windows malveillant, un attaquant disposant des privilèges SYSTEM ou une compromission du noyau Windows ne fait pas partie des garanties de sécurité de WinQEMU. La sécurité des VM dépend également de l'intégrité de l'hôte.

### Privilèges de WinQEMU

WinQEMU doit fonctionner avec les privilèges d'un utilisateur standard chaque fois que cela est possible. Les opérations nécessitant une élévation doivent être limitées, justifiées et explicitement identifiées.

## 3. Confiance envers les fichiers externes

### Absence de confiance implicite

Les fichiers provenant de sources externes doivent être considérés comme potentiellement malveillants, indépendamment de leur format ou de leur origine. Cela inclut les descripteurs `.wqvm`, `.vmx`, `.vbox`, `.ovf`, les archives `.ova`, les images de disques et les images ISO.

### Validation des configurations

WinQEMU doit valider les configurations externes avant leur exploitation, notamment les paramètres transmis à QEMU, les chemins, les dépendances entre images de disques, les références aux ressources externes, les permissions nécessaires et la compatibilité des configurations.

### Protection des ressources de l'hôte

Une configuration importée ne doit pas permettre d'accéder implicitement à des ressources de l'hôte qui n'ont pas été explicitement autorisées. Les références externes légitimes doivent être identifiées et soumises à une autorisation appropriée.

### Arguments QEMU personnalisés

WinQEMU doit préserver la possibilité pour les utilisateurs expérimentés de personnaliser les arguments transmis à QEMU. Toutefois, les arguments personnalisés provenant d'une configuration externe ne doivent pas être exécutés sans validation explicite de l'utilisateur. Les risques de contournement des protections doivent être clairement signalés.

### Protection contre les données malformées

WinQEMU doit traiter les fichiers invalides, incomplets ou malformés sans compromettre la sécurité de l'application, la stabilité de l'hôte ou l'intégrité des machines virtuelles existantes.

## 4. Sécurité interne des systèmes invités

### Respect des frontières de sécurité

WinQEMU doit respecter les mécanismes de sécurité et les frontières de privilèges des systèmes d'exploitation invités. Les fonctionnalités d'intégration ne doivent pas permettre à un utilisateur de contourner les restrictions imposées par son système.

### Utilisateurs non privilégiés

Les utilisateurs non privilégiés d'un invité sont des acteurs potentiellement hostiles. Les composants de WinQEMU exécutés dans les invités ne doivent pas permettre une élévation de privilèges non autorisée, l'accès à des fichiers protégés, l'exécution non autorisée de commandes privilégiées, la modification non autorisée de fichiers système ou l'accès aux données d'autres utilisateurs sans autorisation.

### Composants privilégiés

Les outils et services invités doivent fonctionner avec le niveau de privilèges minimal nécessaire. Lorsqu'une exécution en tant que root, SYSTEM ou administrateur est indispensable, les données, commandes et ressources manipulées doivent faire l'objet de validations adaptées.

### Respect des protections natives

WinQEMU doit privilégier la compatibilité avec les mécanismes de sécurité natifs des invités, notamment les permissions du système de fichiers, les contrôles d'accès, SELinux et les autres mécanismes de protection disponibles. Toute exception doit être justifiée, documentée et signalée à l'utilisateur.

### Administration légitime et limites

Les protections ne doivent pas empêcher l'utilisateur autorisé de l'hôte d'administrer volontairement ses VM. Il convient de distinguer l'administration légitime des contournements de privilèges initiés par des utilisateurs non autorisés.

WinQEMU ne garantit pas la sécurité intrinsèque des systèmes invités ni des logiciels qui y sont installés. Il doit toutefois veiller à ne pas introduire de nouvelles vulnérabilités par ses propres fonctionnalités et mécanismes d'intégration.

## 5. Sécurité réseau et confidentialité

### Configuration réseau par défaut

WinQEMU doit privilégier une configuration permettant aux VM d'accéder à Internet sans exposer automatiquement leurs services aux réseaux externes. Les connexions entrantes et les redirections de ports doivent résulter d'une configuration volontaire de l'utilisateur.

### Isolation réseau

Les communications entre VM doivent respecter la configuration des réseaux virtuels et les frontières d'isolation choisies par l'utilisateur. L'activation d'un réseau externe doit être volontaire.

### Protection des canaux d'administration

Les canaux de contrôle et d'administration de WinQEMU et de QEMU doivent être protégés contre les accès réseau non autorisés.

### Respect du pare-feu

WinQEMU doit limiter ses modifications du pare-feu Windows aux règles strictement nécessaires à son fonctionnement. Les règles existantes ne doivent pas être supprimées ou modifiées sans autorisation explicite.

### Absence totale de télémétrie

WinQEMU ne doit intégrer aucun mécanisme de télémétrie, même facultatif.

L'application ne doit pas collecter à des fins de télémétrie ni transmettre automatiquement des statistiques d'utilisation, des informations sur les VM ou le matériel, des identifiants utilisateurs ou matériels, des statistiques de performances, des rapports d'erreurs ou de plantage, ou des données relatives aux habitudes d'utilisation.

Cette exigence s'applique également aux dépendances intégrées et aux services tiers utilisés par WinQEMU. Elle ne constitue pas une garantie concernant la télémétrie propre à Windows, au Microsoft Store ou aux systèmes invités.

### Diagnostics locaux

WinQEMU peut générer des journaux et rapports de diagnostic conservés localement. Leur transmission doit résulter d'une action volontaire de l'utilisateur. Les rapports destinés à être partagés doivent limiter l'exposition des informations personnelles et sensibles.

### Transparence des communications

Les communications réseau initiées par WinQEMU doivent répondre à un besoin fonctionnel légitime et documenté. Aucune communication à des fins publicitaires, statistiques ou de profilage des utilisateurs ne doit être intégrée à l'application.

## 6. Sécurité de la chaîne d'approvisionnement logicielle

### Maîtrise des dépendances

WinQEMU doit limiter ses dépendances externes aux composants apportant une valeur technique ou fonctionnelle justifiée. Toute nouvelle dépendance doit être évaluée au regard de sa nécessité, de sa sécurité, de sa licence, de sa maintenabilité, de sa compatibilité avec les valeurs du projet et de son impact sur la confidentialité.

QEMU est indispensable. TAP-Windows, Npcap et les mécanismes WinUSB nécessaires à la redirection USB sont liés à des fonctionnalités particulières. Les dépendances de plateforme, de compilation et d'intégration invité doivent également être prises en compte. Les versions et modalités précises relèvent de la documentation technique.

### Dépendances facultatives

L'absence d'une dépendance facultative ne doit pas empêcher l'utilisation des fonctionnalités qui n'en dépendent pas. WinQEMU doit identifier les dépendances manquantes et accompagner l'utilisateur dans leur installation lorsque nécessaire.

### Origine, intégrité et versions

Les dépendances doivent provenir de sources identifiées et fiables. Leur authenticité et leur intégrité doivent être vérifiées lorsque les mécanismes nécessaires sont disponibles.

Les versions utilisées lors de la compilation et des campagnes de tests doivent être identifiables et reproductibles. Leurs mises à jour doivent faire l'objet de vérifications de compatibilité et de sécurité.

### Sécurité du développement et de la distribution

Les accès au dépôt, aux secrets de compilation et aux mécanismes de publication doivent respecter le principe du moindre privilège. Les mécanismes de compilation et de distribution doivent être protégés contre les modifications non autorisées.

Les versions officielles doivent être distribuées par des canaux identifiés et permettre la vérification de leur authenticité et de leur intégrité. Les contributions humaines et les modifications générées par IA sont soumises aux contrôles de validation prévus dans `PRINCIPLES.fr.md`.

### Vulnérabilités et confidentialité

Les vulnérabilités des dépendances doivent être évaluées lorsqu'elles sont identifiées, en fonction de leur impact réel sur l'application, conformément à la section 8. L'introduction d'une dépendance ne doit pas contourner la politique d'absence de télémétrie.

## 7. Gestion et divulgation des vulnérabilités

### Signalement confidentiel

WinQEMU doit proposer un canal permettant de signaler confidentiellement les vulnérabilités. La procédure doit être documentée publiquement dans un fichier `SECURITY.md`.

### Évaluation et traitement prioritaire

Les vulnérabilités signalées doivent être évaluées selon leur gravité, leur exploitabilité, leurs conséquences, les fonctionnalités et versions concernées, ainsi que les mesures de protection ou de contournement disponibles.

Les vulnérabilités critiques doivent être traitées en priorité par rapport aux évolutions fonctionnelles. Une vulnérabilité critique connue affectant WinQEMU doit empêcher la publication d'une version qui resterait affectée. Pour les vulnérabilités externes, l'applicabilité et les possibilités de mitigation doivent être évaluées conformément à la section 8.

### Divulgation coordonnée et transparence

WinQEMU privilégie une politique de divulgation responsable et coordonnée. La communication publique doit tenir compte de la disponibilité des corrections, des mesures de protection et des risques pour les utilisateurs.

Le projet ne doit pas dissimuler volontairement l'existence de vulnérabilités affectant ses utilisateurs. Les avis de sécurité doivent préciser les versions concernées, les conséquences potentielles et les mesures correctives disponibles.

### Reconnaissance et non-régression

Les personnes ayant participé à l'identification ou à la correction d'une vulnérabilité doivent pouvoir être publiquement reconnues avec leur accord. Toute correction doit, lorsque techniquement possible, être accompagnée de tests de non-régression.

## 8. Responsabilités et risques résiduels

### Sécurité des dépendances externes

WinQEMU s'appuie sur des composants dont il ne maîtrise pas directement le développement, notamment QEMU, Windows, WHPX et les pilotes nécessaires à certaines fonctionnalités. WinQEMU doit veiller à utiliser ces composants conformément à leurs recommandations de sécurité et contraintes techniques.

### Gestion des vulnérabilités externes

WinQEMU n'a pas vocation à maintenir une base exhaustive des vulnérabilités de ses dépendances. L'application ne doit pas dépendre d'un mécanisme permanent de surveillance ou de classification des CVE pour fonctionner. Aucun blocage automatique fondé sur un catalogue de versions vulnérables n'est exigé.

Lorsqu'une vulnérabilité externe significative affectant directement WinQEMU ou ses utilisateurs est identifiée, le projet peut publier un avis de sécurité, recommander une mise à jour, documenter une mesure de contournement ou adapter exceptionnellement son implémentation afin de réduire le risque.

Cette politique ne dispense pas de traiter les vulnérabilités applicables identifiées ni de respecter les conditions de publication du projet. Elle n'interdit pas les vérifications de compatibilité ou les mesures exceptionnelles justifiées par un risque concret.

### Responsabilité de l'utilisateur

L'utilisateur reste responsable du maintien à jour du système hôte, des systèmes invités et des dépendances installées indépendamment de WinQEMU. WinQEMU doit fournir les informations nécessaires à l'identification des versions utilisées, sans prétendre garantir leur absence de vulnérabilités.

### Risques résiduels

WinQEMU ne peut garantir une protection absolue contre les vulnérabilités inconnues de ses dépendances, la compromission du système hôte, ses administrateurs malveillants, les vulnérabilités matérielles, les vulnérabilités intrinsèques des invités et les attaques dépassant les garanties d'isolation des technologies utilisées.

### Proportionnalité des mécanismes de sécurité

Les mécanismes de sécurité doivent apporter une protection réelle et durable. Un mécanisme dont la maintenance ne peut raisonnablement être assurée ne doit pas être présenté comme une garantie de sécurité. Ses limites doivent être documentées.

## Annexe A — Synthèse des menaces et limites

| ID | Menace | Positionnement |
|---|---|---|
| TM-01 | Autre compte Windows non privilégié | Protection attendue dans les limites des permissions de l'hôte (§2) |
| TM-02 | Processus local malveillant | Protection des canaux ; protection limitée sous la même identité (§2) |
| TM-03 | Utilisateur invité non privilégié | Préservation des frontières de privilèges (§4) |
| TM-04 | Système invité compromis | Protection attendue des mécanismes d'intégration ; isolation dépendante des technologies sous-jacentes (§1) |
| TM-05 | Fichier externe malveillant ou malformé | Validation et contrôle des accès aux ressources (§3) |
| TM-06 | Attaquant sur le réseau | Protection des canaux et respect de la configuration réseau (§5) |
| TM-07 | Dépendance compromise ou vulnérable | Prévention, évaluation et réduction des risques (§6, §8) |
| TM-08 | Contribution malveillante ou compte de développement compromis | Prévention et réduction des risques (§6) |
| TM-09 | Vulnérabilité introduite involontairement par un agent IA ou un contributeur | Revue, tests et validation (§6, §7) |

Un administrateur malveillant de l'hôte, un noyau hôte compromis et les vulnérabilités inconnues de la plateforme relèvent des limites et risques résiduels définis en section 8. Le profil d'isolation renforcée ne transforme pas WinQEMU en sandbox spécialisée.

## Annexe B — Correspondance avec l'audit initial (informative)

Les références ci-dessous proviennent de l'état des lieux du 11 décembre 2026. Elles ne constituent ni une contre-expertise ni une affirmation que les anomalies sont encore présentes. La branche `security/unix-socket-channels` était hors périmètre de cet audit ; son efficacité et son éventuelle fusion doivent être vérifiées séparément.

| Anomalies de l'audit | Orientation du modèle |
|---|---|
| A-03, A-20 | Protection des canaux locaux et de leurs accès (§2, §5) |
| A-04, A-21, A-25 | Validation des imports, chemins et paramètres (§3) |
| A-07, A-08, A-09, A-31, A-32, A-33, A-37 | Respect des privilèges et protections des invités (§4) |
| A-10, A-23, A-24 | Données invitées non fiables et robustesse des interfaces (§1) |
| A-17 | Absence de propagation involontaire des données entre VM (§1, §5) |
| A-22 | Respect des règles de pare-feu existantes (§5) |
| A-01, A-38, A-41 | Fiabilité des validations et maîtrise de la chaîne de livraison (§6, `PRINCIPLES.fr.md`) |

Les critères d'acceptation, mesures techniques, essais de sécurité et priorités de correction doivent être définis dans les spécifications et le registre des écarts. La présente version ne fixe pas de solution d'implémentation particulière ni de calendrier de correction.
