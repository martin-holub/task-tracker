# Task Tracker
konzolová aplikácia v jazyku C# (.NET 10), ktorá rieši problém evidencie projektových úloh, ich stavov a čerpania časového rozpočtu v menšom tíme. 
Aplikácia bude pracovať s tromi súvisiacimi entitami: 
- Project (projekt s časovým rozpočtom),
- Member (člen tímu)
- Task (úloha priradená konkrétnemu projektu a členovi).

Používateľ bude mať k dispozícii päť hlavných funkcií: 
1. správu projektov a členov,
2. pridávanie/úpravu/mazanie úloh s filtrovaním a triedením,
3. zmenu stavu úlohy,
4. generovanie a export projektového reportu (TXT/CSV)
5. asynchrónny dávkový import úloh z CSV súboru s možnosťou zrušenia.
  
Aplikácia bude vynucovať dve vlastné doménové pravidlá: 
1) úloha smie prechádzať len povolenými stavmi Todo → InProgress → Done a hotovú úlohu už nemožno upravovať ani mazať;
2) súčet odhadovaných hodín všetkých úloh v projekte nesmie prekročiť rozpočet projektu (BudgetHours), pravidlo platí pri pridaní, úprave aj importe.

Všetky údaje sa majú trvalo ukladať do JSON súborov so zachovaním väzieb cez identifikátory a ošetrením chýb čítania a zápisu.
