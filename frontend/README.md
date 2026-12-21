# NutriSoftware — Frontend

SPA en React 19 + TypeScript + Vite. Ver el [README principal](../README.md)
para la arquitectura completa.

```bash
npm install
npm run dev      # http://localhost:5173, con proxy de /api a http://localhost:5044
npm test         # Vitest
npm run lint
npm run build
```

| Carpeta | Contenido |
|---|---|
| `src/pages/` | Una carpeta por módulo (pacientes, citas, evaluacion, dietas, consumo…) |
| `src/components/ui/` | Design system propio: Button, Card, Modal, Tabs, Table… |
| `src/lib/` | Cálculos clínicos puros (IMC, % grasa, somatotipo, OMS, requerimientos) |
| `src/services/` | Clientes del API sobre axios |
| `src/schemas/` | Validación de formularios con Zod |
| `src/stores/` | Estado de sesión con Zustand |

Variables de entorno: ver `.env.example`.
