# WinQEMU — Stratégie de validation

- **Version :** 1.0
- **Statut :** Validé par le mainteneur ; version initiale à intégrer au dépôt.
- **Langue de référence :** français — [English version](TESTING.md).
- **Références :** [Vision](VISION.fr.md), [Principes fondamentaux](PRINCIPLES.fr.md), [Modèle de menace](THREAT-MODEL.fr.md), [politique de sécurité](../SECURITY.md).

Ce document définit la stratégie de validation de WinQEMU. Il applique les documents fondateurs, notamment les principes P-TEST, P-DEV, P-ARCH, P-SPEC et P-AI, sans les remplacer. En cas de contradiction, la hiérarchie définie par P-SPEC-002 s'applique.

Les dispositions décrivent les garanties attendues, non une affirmation que tous les mécanismes existent déjà. Leur mise en œuvre est progressive ; les écarts non confidentiels sont suivis dans le [registre des écarts](GAP-REGISTER.md), les écarts sensibles dans un espace privé. Cette transition n'autorise pas le contournement des contrôles obligatoires existants.

## 1. Philosophie de validation

### 1.1. Objectifs

La validation doit démontrer que l'implémentation respecte les exigences fonctionnelles, techniques et de sécurité. La réussite d'une compilation ou d'une suite de tests ne constitue pas, à elle seule, une preuve de conformité globale.

### 1.2. Niveaux de validation

| Niveau | Désignation |
|---|---|
| V0 | Compilation |
| V1 | Tests unitaires |
| V2 | Tests d'intégration |
| V3 | Validation fonctionnelle |
| V4 | Validation de compatibilité |
| V5 | Revue indépendante |

Ces niveaux sont des formes de validation complémentaires, non une certification de sécurité ni une succession obligatoire pour chaque modification. Ils ne se substituent pas les uns aux autres.

### 1.3. Proportionnalité

Les moyens de validation sont adaptés à la complexité, à la criticité et aux risques. Une attention renforcée est portée à la sécurité, à l'intégrité des données, à la persistance des machines virtuelles, au stockage, aux frontières de confiance et à la compatibilité.

| Modification | Validation complémentaire attendue |
|---|---|
| Documentation | Cohérence et revue |
| Correction visuelle | Compilation et test fonctionnel ciblé |
| Correction fonctionnelle | Tests automatisés et non-régression |
| Nouvelle fonctionnalité | Critères d'acceptation et tests fonctionnels |
| Disques et instantanés | Tests approfondis d'intégrité des données |
| Sécurité | Tests ciblés, scénarios adverses et revue indépendante privilégiée |
| Publication | Ensemble des contrôles obligatoires applicables |

### 1.4. Contrôles obligatoires

La proportionnalité des validations complémentaires ne permet pas de contourner les contrôles obligatoires du projet, y compris pour une modification documentaire.

### 1.5. Transparence

Les résultats distinguent les comportements effectivement vérifiés, les vérifications partielles et les comportements non vérifiés. Une fonctionnalité ne doit pas être présentée comme validée dans un environnement où elle n'a pas été testée.

## 2. Stratégie de tests automatisés

### 2.1. Catégories de tests

WinQEMU s'appuie sur des tests unitaires, d'intégration, de bout en bout, de non-régression, de sécurité, de robustesse et de performance. Leur répartition est adaptée aux risques et aux caractéristiques techniques des composants.

### 2.2. Pertinence des tests

Un test doit vérifier un comportement identifiable, comporter des assertions pertinentes et pouvoir détecter une implémentation incorrecte du comportement qu'il prétend vérifier. Aucun test ne doit être ajouté uniquement pour améliorer artificiellement la couverture.

### 2.3. Couverture du code

La couverture des lignes et des branches doit être mesurée lors des campagnes d'intégration continue et suivie dans le temps. Aucun seuil minimal global arbitraire n'est imposé. Toute diminution significative doit être analysée et justifiée.

### 2.4. Composants critiques

La couverture privilégie les composants dont une défaillance pourrait compromettre l'intégrité des données, la sécurité de l'hôte, l'isolation des VM, la persistance des configurations, la cohérence des disques et instantanés ou la disponibilité des VM. La pertinence des scénarios prime sur le pourcentage obtenu.

### 2.5. Fiabilité des résultats

Les prérequis obligatoires sont explicitement vérifiés. Un prérequis obligatoire manquant entraîne un échec explicite de la validation. Aucun test ne doit être supprimé, affaibli ou contourné dans le seul but d'obtenir une validation positive.

### 2.6. Non-régression

Toute correction d'anomalie est accompagnée d'un test de non-régression lorsque cela est techniquement possible. L'impossibilité d'automatiser une vérification doit être justifiée et, lorsque possible, compensée par une procédure reproductible.

## 3. Environnements de validation

### 3.1. Classification

| Catégorie | Définition |
|---|---|
| E1 — Référence | Environnements régulièrement testés constituant la base de validation officielle. |
| E2 — Complémentaires | Environnements testés selon les fonctionnalités concernées et les risques identifiés. |
| E3 — Expérimentaux | Environnements dont le fonctionnement reste insuffisamment vérifié. |

La classification peut évoluer selon les résultats, la popularité des environnements et les ressources disponibles.

### 3.2. Dimensions de validation

Les campagnes prennent notamment en compte le système hôte, son architecture et son processeur, la version de QEMU, l'accélération (WHPX, TCG), l'architecture et le système invités, le stockage, le réseau et le contexte de privilèges.

### 3.3. Matrice de compatibilité

Une matrice publique est maintenue progressivement dans `docs/COMPATIBILITY.md`. Elle distingue les environnements validés, partiellement validés, non fonctionnels et non testés. Les résultats sont associés aux versions des composants concernés et à leur date de validation. L'absence de validation ne signifie pas automatiquement une incompatibilité.

### 3.4. Contributions communautaires

Les résultats rapportés par la communauté peuvent enrichir la matrice et doivent être distingués des validations effectuées par les mainteneurs ou les mécanismes automatisés du projet.

### 3.5. Proportionnalité des campagnes

La validation exhaustive de toutes les combinaisons n'est pas exigée. Les campagnes sont adaptées aux risques, aux composants modifiés et aux ressources disponibles. Les limitations doivent être explicitement documentées.

## 4. Tests fonctionnels manuels

### 4.1. Catégories de campagnes

| Catégorie | Objet |
|---|---|
| M1 — Tests de bon fonctionnement | Vérification rapide des fonctionnalités essentielles. |
| M2 — Tests fonctionnels ciblés | Validation des fonctionnalités modifiées et de leurs dépendances. |
| M3 — Campagnes de non-régression | Validation d'un ensemble représentatif de fonctionnalités. |

### 4.2. Scénarios reproductibles

Les scénarios sont progressivement documentés dans `docs/testing/scenarios/`, à l'aide d'un modèle commun (`docs/testing/TEMPLATE.md`). Chaque scénario possède un identifiant stable (par exemple `TEST-MAN-SNAPSHOT-001`) et précise son objectif, les exigences associées, les prérequis, la procédure et les résultats attendus.

### 4.3. Traçabilité

Les résultats précisent la version et le commit exact testés, l'environnement, l'identité ou la nature de l'exécutant, la date, le résultat (réussite, échec, partiel ou non exécuté), les preuves disponibles et les limitations. Les preuves volumineuses ou confidentielles sont conservées dans un espace adapté.

### 4.4. Nature de la validation

Les tests automatisés, les essais fonctionnels réalisés dans l'application par un agent IA et ceux réalisés par un humain doivent être distingués explicitement.

### 4.5. Expérience utilisateur

La validation technique d'une interface ne constitue pas une validation complète de son ergonomie. Les modifications significatives de l'expérience utilisateur doivent privilégier une validation humaine.

### 4.6. Capitalisation

Les scénarios sont réutilisés et enrichis progressivement. Les connaissances de validation ne doivent pas dépendre exclusivement d'un agent IA, d'une conversation ou d'un environnement de développement particulier.

## 5. Revue indépendante

### 5.1. Niveaux de revue

| Niveau | Application |
|---|---|
| R1 — Auto-revue | Modifications simples à risque limité. |
| R2 — Revue indépendante ciblée | Corrections complexes et évolutions fonctionnelles. |
| R3 — Revue indépendante approfondie | Modifications sensibles, notamment sécurité, intégrité des données et décisions architecturales structurantes. |

La revue est proportionnée à la complexité et à la criticité. La revue indépendante doit être privilégiée pour les modifications sensibles, conformément à P-DEV-006.

### 5.2. Indépendance

Une revue indépendante peut être réalisée par un contributeur humain ou un agent IA distinct de l'auteur. Elle repose sur les exigences, l'implémentation, les risques et les preuves, non uniquement sur le compte rendu de l'auteur. Le projet ne dépend pas d'un réviseur ou d'un fournisseur particulier.

### 5.3. Classification des constats

| Catégorie | Conséquence |
|---|---|
| Bloquant | Empêche la validation ; fusion suspendue jusqu'à résolution conforme aux exigences. |
| Majeur | Correction ou arbitrage documenté nécessaire. |
| Mineur | Correction immédiate ou différée. |
| Suggestion | Amélioration facultative. |

### 5.4. Contradiction réciproque

L'auteur peut contester les conclusions avec des arguments et preuves vérifiables. Le réviseur doit pouvoir remettre en question ses conclusions. Les désaccords persistants sont soumis au mainteneur dans le respect de la hiérarchie documentaire.

### 5.5. Traçabilité

Les conclusions, réponses et arbitrages sont conservés. Les corrections issues d'une revue font l'objet de nouvelles vérifications adaptées. Les constats confidentiels restent privés.

### 5.6. Autorité humaine

La revue indépendante ne se substitue jamais à la validation humaine finale. Un arbitrage du mainteneur ne dispense pas du respect des exigences obligatoires.

## 6. Intégration continue

### 6.1. Contrôles obligatoires

Toute modification proposée à la fusion doit satisfaire les contrôles suivants :

- Vérification des prérequis.
- Compilation du logiciel.
- Exécution complète des tests obligatoires.
- Vérification de l'exécution effective des tests.
- Absence de tests obligatoires ignorés.
- Mesure de la couverture du code.
- Conservation des résultats de validation.
- Validation sur une branche à jour par rapport à la branche cible.

La fusion nécessite une autorisation humaine explicite. La mesure de couverture est obligatoire, mais aucun seuil global de couverture ne conditionne la fusion.

### 6.2. Catégories de campagnes

- **CI1 — Validation continue** : contrôles obligatoires exécutés sur chaque Pull Request et chaque modification de `main`.
- **CI2 — Validation approfondie** : campagnes complémentaires de compatibilité, robustesse, performance et longue durée, adaptées aux risques et ressources.

### 6.3. Validation des mécanismes de CI

Les mécanismes de validation font eux-mêmes l'objet de vérifications régulières. L'absence d'un prérequis obligatoire, un test obligatoire ignoré, une compilation défaillante, une assertion volontairement incorrecte, un nombre anormalement faible de tests ou des résultats absents ou incomplets doivent entraîner un échec explicite.

### 6.4. Échecs intermittents

Les échecs intermittents doivent être analysés et documentés. Une nouvelle exécution peut aider au diagnostic, mais sa réussite ne suffit pas à invalider un échec précédent. Aucun test obligatoire ne doit être désactivé ou affaibli pour résoudre artificiellement un problème de stabilité.

### 6.5. Reproductibilité

Les procédures essentielles doivent être reproductibles indépendamment du fournisseur de CI. Les scripts de validation appartiennent au projet ; la plateforme orchestre leur exécution.

### 6.6. Traçabilité

Les résultats sont associés au commit exact testé, à l'environnement et aux versions des dépendances.

### 6.7. Protection des contrôles

Les contrôles obligatoires et les mécanismes de protection des branches ne doivent jamais être contournés pour faciliter une fusion ou accélérer une publication.

## 7. Validation des correctifs de sécurité

### 7.1. Circuit confidentiel

Les correctifs susceptibles de révéler une vulnérabilité non corrigée sont préparés dans un environnement privé offrant des garanties de validation équivalentes au circuit public. Le circuit confidentiel ne dispense pas des contrôles obligatoires de l'intégration finale.

### 7.2. Validation renforcée

La validation comprend la confirmation de la vulnérabilité lorsque possible, l'analyse de sa cause racine, les tests de non-régression lorsque techniquement possibles, la vérification des frontières de confiance concernées, l'analyse des risques résiduels, une revue indépendante fortement privilégiée et une validation humaine finale. Les scénarios de contournement sont étudiés selon les risques.

### 7.3. Classification des vulnérabilités

| Criticité | Traitement |
|---|---|
| Critique | Priorité sur les évolutions fonctionnelles et blocage des publications affectées. |
| Élevée | Correction prioritaire et arbitrage documenté avant publication d'une version affectée. |
| Moyenne | Correction planifiée selon le risque réel. |
| Faible | Maintenance normale. |

La classification tient compte de l'exploitabilité, des privilèges nécessaires, des conséquences et de l'étendue de l'exposition. Une notation standardisée telle que CVSS est possible, non obligatoire.

### 7.4. Confidentialité

Les rapports, tests de reproduction, correctifs, documents techniques et preuves susceptibles de révéler une vulnérabilité non corrigée restent confidentiels. Leur accès est limité aux personnes et agents autorisés.

### 7.5. Indépendance technologique

Les validations de sécurité doivent rester reproductibles indépendamment du fournisseur de CI.

### 7.6. Publication coordonnée

La publication des correctifs et des avis respecte `SECURITY.md`. Aucune publication ne doit être effectuée sans validation humaine explicite.

## 8. Validation avant publication

### 8.1. Jalons

| Jalon | Condition |
|---|---|
| J1 — Périmètre | Fonctionnalités et corrections prévues identifiées. |
| J2 — Qualité | CI réussie, tests fonctionnels et revues applicables terminés. |
| J3 — Sécurité | Absence de vulnérabilité critique connue affectant la version. |
| J4 — Paquet | Compilation, identité, version, intégrité et traçabilité vérifiées. |
| J5 — Distribution | Certification et contrôles de publication applicables réussis. |
| J6 — Disponibilité | Version effectivement accessible aux utilisateurs. |

### 8.2. Circuit standard

1. Préparer la version, son périmètre et ses notes de publication.
2. Effectuer la validation complète : CI, tests fonctionnels et revues applicables.
3. Fusionner dans `main` après autorisation humaine et réussite des contrôles obligatoires.
4. Effectuer les contrôles prépublication sur le commit de référence, compiler et vérifier le paquet.
5. Soumettre le paquet au Microsoft Store pour certification.
6. Vérifier la disponibilité effective et le paquet distribué.
7. Publier la release GitHub avec son tag de référence et les contrôles applicables.

Les contrôles spécifiques à la publication doivent être exécutables avant la soumission au Store, sans attendre la création du tag public. Les vérifications associées au tag restent applicables.

### 8.3. Circuit confidentiel

1. Préparer et valider le correctif dans le circuit privé : CI, revue et validation humaine.
2. Figer les sources du candidat et préparer le paquet définitif avec ses preuves de traçabilité.
3. Soumettre le paquet au Microsoft Store pour certification avec publication manuelle différée.
4. Après certification, obtenir l'autorisation humaine de divulgation.
5. Ouvrir la PR publique, exécuter les contrôles obligatoires et fusionner après validation humaine.
6. Vérifier que les sources de publication correspondent au paquet certifié, puis déclencher manuellement la publication Store et vérifier sa disponibilité.
7. Publier la release GitHub et l'avis de sécurité selon la divulgation coordonnée.

La certification anticipée ne supprime pas entièrement la fenêtre d'exposition entre l'ouverture de la PR publique et la disponibilité du correctif. Elle vise à la réduire sans contourner les protections de `main`. La faisabilité opérationnelle et les adaptations des scripts doivent être vérifiées avant utilisation. Si les garanties ne peuvent être satisfaites, suspendre la publication et soumettre le problème au mainteneur.

### 8.4. Règles impératives

- Aucun contrôle obligatoire ne peut être contourné.
- Aucune version affectée par une vulnérabilité critique connue ne peut être publiée.
- Chaque paquet est rattaché à un commit Git précis et à des preuves de compilation et d'intégrité. Pour un correctif préparé en privé, la correspondance avec les sources publiées doit être démontrée même si les identifiants de commit diffèrent après fusion.
- Toute modification affectant le paquet après validation impose une nouvelle validation adaptée et, si nécessaire, une nouvelle certification.
- Une publication n'est pas terminée tant que la version n'est pas effectivement disponible.
- Toute publication reste soumise à une autorisation humaine explicite.
- En cas de régression après publication, le projet prévoit une procédure de correction ou de retour à une version sûre, selon les possibilités du canal de distribution.

Les modalités techniques sont décrites dans [la documentation de distribution](distribution.md), qui doit rester cohérente avec cette stratégie.
