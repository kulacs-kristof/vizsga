const express = require('express');
const cors = require('cors');
const { kategoriak, ingatlanok, getNextId } = require('./db');

const app = express();
app.use(cors());
app.use(express.json());

// GET /api/ingatlan - Get all properties with category name
app.get('/api/ingatlan', (req, res) => {
  const result = ingatlanok.map(i => {
    const kat = kategoriak.find(k => k.id === i.kategoria);
    return {
      id: i.id,
      kategoria: kat ? kat.nev : null,
      leiras: i.leiras,
      hirdetesDatuma: i.hirdetesDatuma,
      tehermentes: i.tehermentes,
      ar: i.ar,
      kepUrl: i.kepUrl
    };
  });
  res.json(result);
});

// POST /api/ingatlan - Add new property
app.post('/api/ingatlan', (req, res) => {
  const { kategoria, leiras, hirdetesDatuma, tehermentes, ar, kepUrl } = req.body;
  if (!kategoria || !leiras || !ar || !kepUrl) {
    return res.status(400).json("Hiányos adatok.");
  }
  const newAd = {
    id: getNextId(),
    kategoria,
    leiras,
    hirdetesDatuma: hirdetesDatuma || new Date().toISOString().split('T')[0],
    tehermentes: tehermentes !== undefined ? tehermentes : true,
    ar,
    kepUrl
  };
  ingatlanok.push(newAd);
  res.status(201).json({ Id: newAd.id });
});

// DELETE /api/ingatlan/:id - Delete property
app.delete('/api/ingatlan/:id', (req, res) => {
  const id = parseInt(req.params.id);
  const index = ingatlanok.findIndex(i => i.id === id);
  if (index === -1) {
    return res.status(404).json("Az ingatlan nem létezik.");
  }
  ingatlanok.splice(index, 1);
  res.status(204).send();
});

const PORT = 3000;
app.listen(PORT, () => {
  console.log(`Backend server running on http://localhost:${PORT}`);
});
