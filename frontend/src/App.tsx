import { BrowserRouter, Link, Route, Routes } from "react-router-dom";
import { TicketsPage } from "./features/tickets/TicketsPage";
import { TicketDetailPage } from "./features/tickets/TicketDetailPage";

export default function App() {
  return (
    <BrowserRouter>
      <nav className="topbar">
        <Link to="/" className="topbar__brand">Helpdesk</Link>
      </nav>
      <main className="container">
        <Routes>
          <Route path="/" element={<TicketsPage />} />
          <Route path="/tickets/:id" element={<TicketDetailPage />} />
          <Route path="*" element={<div className="empty">Pagina no encontrada.</div>} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}
