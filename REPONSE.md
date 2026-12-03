**Question 1 — Factory Method**

Au départ, `ServiceReservation` choisissait le type avec un texte et un `switch`.
Pour ajouter le ferry, il fallait créer son guichet et sa réservation, puis modifier `ServiceReservation`.
Maintenant, chaque guichet choisit la réservation à créer.
On peut ajouter le ferry sans modifier les guichets existants.
C’est le principe ouvert/fermé. La limite : chaque nouveau transport demande deux classes.

**Question 2 — Builder**

Le constructeur de `Sejour` demande huit valeurs, ce qui rend les appels difficiles à lire.
Deux prix peuvent aussi être inversés par erreur.
`ConstructeurSejour` rend les étapes plus claires et regroupe la validation.
Il peut fournir des valeurs par défaut pour les éléments facultatifs.
Un Builder serait inutile pour un petit objet comme `Point`, créé avec deux coordonnées.

**Question 3 — Adapter**

Je modifierais `AdaptateurHotelio` pour convertir les dollars en euros.
Lui seul connaît l’API Hotelio et son format.
Le reste du programme utilise toujours des offres en euros.
`IFournisseurHebergement` et `Comparateur` n’ont donc pas à changer.
Mais confondre une panne avec une absence d’offre cache les erreurs et peut fausser les résultats.

**Question 4 — Decorator**

Avec trois options, l’ancienne approche aurait demandé sept classes de combinaison.
J’en ai écrit trois, une par option, que l’on peut empiler.
Les deux ordres peuvent coûter différemment, car l’assurance ajoute 4 % au prix reçu.
Pour 100 € et un voyageur, transfert puis assurance coûte 145,60 €.
Assurance puis transfert coûte 144 €.
Un composeur peut appliquer les options dans l’ordre choisi par le service commercial.

**Question 5 — Observer**

Je créerais `ServiceClientRetard`, qui implémente `IObservateurVol`.
Il faudrait aussi l’abonner au vol lors de la configuration des services.
Si un abonné lève une exception, les suivants ne sont pas prévenus.
Je modifierais `Vol` pour continuer la notification malgré cette erreur.
Les erreurs pourraient être consignées ou signalées ensemble après la boucle.

**Question 6 — Nouvelle exigence**

Je créerais un adaptateur pour chacune des trois API de location.
Des décorateurs ajouteraient le GPS, le siège enfant ou un conducteur supplémentaire.
Un observateur avertirait le client si sa voiture devient indisponible.
J’ajouterais `GuichetVoiture` et `ReservationVoiture` pour créer les réservations.
Les classes des vols, des hébergements et des réservations existantes resteraient inchangées.