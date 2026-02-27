import express from 'express';
import cors from 'cors';
import mysql2 from 'mysql2/promise';

const app = express();
app.use(cors());
app.use(express.json());

const db = await mysql2.createPool({
    host: process.env.DB_HOST || "localhost",
    user: process.env.DB_USER || "root",
    password: process.env.DB_PASSWORD || "",
    port: Number(process.env.DB_PORT || 3307),
    database: process.env.DB_NAME || "autokocsonzes",
    waitForConnections: true,
    connectionLimit: 10,
    queueLimit: 0,
  });

app.get('/kolcsonzesek', async (req, res) => {
    try {
        const [rows] = await db.query(
            `SELECT 
        k.id AS kolcsonzes_szama,
        u.nev AS ugyfel,
        a.rendszam,
        a.automarka,
        a.automodell,
        a.napi_dij,
        DATE_FORMAT(k.mettol, '%Y-%m-%d') AS mettol,
        DATE_FORMAT(k.meddig, '%Y-%m-%d') AS meddig
        FROM Kolcsonzes k
        JOIN Ugyfel u ON u.id = k.ugyfel_id
        JOIN Auto a   ON a.id = k.auto_id
        ORDER BY k.id;
      `);
      res.json(rows);
    } catch (err) {
      console.error(err);
      res.status(500).json({ error: "Szerver hiba" });
    }
});


app.get('/autok', async (req, res) => {
    try{
        const [rows] = await db.query(
            'SELECT rendszam, automarka,automodell,napi_dijFROM AutoORDER BY id;'
        );
        res.json(rows);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: "Szerver hiba" });
    }
});

app.get('/autok/{rendszam}', async (req, res) => {
});

app.get('/ugyfelek', async (req, res) => {
});

app.get('/ugyfelek/{nev}', async (req, res) => {
});

app.get(' /kolcsonzohelyek', async (req, res) => {
});
app.get('/kolcsonzohelyek/{id}', async (req, res) => {
});

app.get('/kolcsonzesek', async (req, res) => {
});
app.get('/kolcsonzesek/{id}', async (req, res) => {
});

app.post('/kolcsonzesek/ugyfel/{ugyfel_neve}', async (req, res) => {
});

app.listen(process.env.PORT || 3000, () => {
    console.log('Server is running on port 3000');
});
