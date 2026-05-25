mongoimport --uri=mongodb://localhost:27017 --db=gyak --collection=egyuttesek --file=egyuttesek.json --drop --jsonArray
mongoimport --uri=mongodb://localhost:27017 --db=gyak --collection=koncertek --file=koncertek.json --drop --jsonArray
mongoimport --uri=mongodb://localhost:27017 --db=gyak --collection=rendelesek --file=rendelesek.json --drop --jsonArray