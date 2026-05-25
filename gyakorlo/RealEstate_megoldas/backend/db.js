// db.js - In-memory database

const kategoriak = [
  { id: 1, nev: "Ház" },
  { id: 2, nev: "Lakás" },
  { id: 3, nev: "Építési telek" },
  { id: 4, nev: "Garázs" },
  { id: 5, nev: "Mezőgazdasági terület" },
];

let ingatlanok = [
  {
    id: 1,
    kategoria: 1,
    leiras: "Kertvárosi részén, egyszintes házat kínálunk nyugodt környezetben, nagy telken.",
    hirdetesDatuma: "2022-02-24",
    tehermentes: true,
    ar: 35000000,
    kepUrl: "https://cdn.jhmrad.com/wp-content/uploads/three-single-storey-houses-elegance-amazing_704000.jpg"
  },
  {
    id: 2,
    kategoria: 1,
    leiras: "Belvárosi környezetben, árnyékos helyen kis méretú családi ház eladó. Tömegközlekedéssel könnyen megközelíthető.",
    hirdetesDatuma: "2022-01-12",
    tehermentes: true,
    ar: 28000000,
    kepUrl: "https://www.westsideseattle.com/sites/default/files/styles/news_teaser/public/images/archive/ballardnewstribune.com/content/articles/2008/11/21/features/columnists/column07.jpg"
  },
  {
    id: 3,
    kategoria: 2,
    leiras: "Kétszintes berendezett lakás a belvárosban kiadó.",
    hirdetesDatuma: "2022-03-02",
    tehermentes: true,
    ar: 26990000,
    kepUrl: "https://images.unsplash.com/photo-1606074280798-2dabb75ce10c?auto=format&fit=crop&w=735&q=80"
  },
  {
    id: 4,
    kategoria: 4,
    leiras: "Nagy garázs kertvárosi környezetben kiadó.",
    hirdetesDatuma: "2022-02-27",
    tehermentes: false,
    ar: 5000000,
    kepUrl: "https://www.afritechmedia.com/wp-content/uploads/2021/11/How-Can-You-Protect-Your-Garage-Floor-612x340.jpg"
  },
  {
    id: 5,
    kategoria: 5,
    leiras: "10 hektáros mezőgazdasági terület eladó.",
    hirdetesDatuma: "2022-01-31",
    tehermentes: true,
    ar: 12000000,
    kepUrl: "https://i2-prod.manchestereveningnews.co.uk/incoming/article18411144.ece/ALTERNATES/s810/0_gettyimages-1151774950-170667a.jpg"
  },
  {
    id: 6,
    kategoria: 6,
    leiras: "Felújításra szoruló üzemcsarnok zöld környezetben áron alul eladó.",
    hirdetesDatuma: "2022-01-12",
    tehermentes: false,
    ar: 18000000,
    kepUrl: "https://cdn.pixabay.com/photo/2019/01/31/09/24/urban-3966306_960_720.jpg"
  }
];

let nextId = 7;

module.exports = { kategoriak, ingatlanok, getNextId: () => nextId++ };
