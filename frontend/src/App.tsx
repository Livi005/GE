import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import PublicPage from './pages/PublicPage';
import DemoPage from './pages/DemoPage';
import AcademicModulesPage from './pages/AcademicModulesPage';
import LoginPage from './pages/LoginPage';
import DashboardPage from './pages/DashboardPage';
import AppLayout from './layouts/AppLayout';
import StudentsPage from './pages/StudentsPage';
import ProfessorsPage from './pages/ProfessorsPage';
import CoursesPage from './pages/CoursesPage';
import SubjectsPage from './pages/SubjectsPage';
import ClassRoomsPage from './pages/ClassRoomsPage';
import MeansPage from './pages/MeansPage';
import MyGradesPage from './pages/MyGradesPage';
import AttendancePage from './pages/AttendancePage';
import SettingsPage from './pages/SettingsPage';
import ExplorerPage from './pages/ExplorerPage';
import SuperAdminDashboardPage from './pages/SuperAdminDashboardPage';
import InstitutionsPage from './pages/InstitutionsPage';
import AuditPage from './pages/AuditPage';
import UserManagementPage from './pages/UserManagementPage';
import CreateStudentWizard from './pages/CreateStudentWizard';
import NotificationsPage from './pages/NotificationsPage';
import StudentGradesPage from './pages/StudentGradesPage';
import StudentSchedulePage from './pages/StudentSchedulePage';
import StudentProfessorsPage from './pages/StudentProfessorsPage';
import ProfessorSchedulePage from './pages/ProfessorSchedulePage';
import FacultyReportsPage from './pages/FacultyReportsPage'; // Ruta de Reportes
import ReservePage from './pages/ReservePage'; // Ruta de Reservas

// CORRECCIÓN AQUÍ: Ruta relativa "./store/authStore" en lugar de "../store/authStore"
import { useAuthStore } from './store/authStore';

function ProtectedRoute({ children, roles }: { children: React.ReactNode; roles?: string[] }) {
  const { token, role } = useAuthStore();
  if (!token) return <Navigate to="/login" replace />;
  if (roles && !roles.includes(role || '')) return <Navigate to={role === 'Family' ? '/family' : role === 'SuperAdmin' ? '/superadmin' : '/dashboard'} replace />;
  if (role === 'Family' && !roles?.includes('Family')) return <Navigate to='/family' replace />;
  return <>{children}</>;
}

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        
        <Route path="/" element={<PublicPage />} />
        <Route path="/demo" element={<DemoPage />} />
        
        {/* SUPERADMIN */}
        <Route path="/superadmin" element={<ProtectedRoute roles={["SuperAdmin"]}><AppLayout><SuperAdminDashboardPage /></AppLayout></ProtectedRoute>} />
        <Route path="/institutions" element={<ProtectedRoute roles={["SuperAdmin"]}><AppLayout><InstitutionsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/audit" element={<ProtectedRoute roles={["SuperAdmin"]}><AppLayout><AuditPage /></AppLayout></ProtectedRoute>} />
        <Route path="/user-management" element={<ProtectedRoute roles={["SuperAdmin"]}><AppLayout><UserManagementPage /></AppLayout></ProtectedRoute>} />

        {/* COMPARTIDO */}
        <Route path="/dashboard" element={<ProtectedRoute roles={["Director", "Maintenance", "Secretary", "Professor", "Student", "YearHead"]}><AppLayout><DashboardPage /></AppLayout></ProtectedRoute>} />
        <Route path="/students" element={<ProtectedRoute roles={["Director", "Secretary", "Professor"]}><AppLayout><StudentsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/students/create" element={<ProtectedRoute roles={["Secretary", "Director"]}><AppLayout><CreateStudentWizard /></AppLayout></ProtectedRoute>} />
        <Route path="/professors" element={<ProtectedRoute roles={["Director", "Secretary"]}><AppLayout><ProfessorsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/courses" element={<ProtectedRoute roles={["Director", "Secretary", "YearHead"]}><AppLayout><CoursesPage /></AppLayout></ProtectedRoute>} />
        <Route path="/subjects" element={<ProtectedRoute roles={["Director", "Secretary", "YearHead"]}><AppLayout><SubjectsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/rooms" element={<ProtectedRoute roles={["Director", "Maintenance"]}><AppLayout><ClassRoomsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/means" element={<ProtectedRoute roles={["Director", "Maintenance"]}><AppLayout><MeansPage /></AppLayout></ProtectedRoute>} />
        <Route path="/grades" element={<ProtectedRoute roles={["Professor"]}><AppLayout><MyGradesPage /></AppLayout></ProtectedRoute>} />
        <Route path="/attendance" element={<ProtectedRoute roles={["Professor"]}><AppLayout><AttendancePage /></AppLayout></ProtectedRoute>} />
        <Route path="/settings" element={<ProtectedRoute roles={["SuperAdmin", "Director", "Secretary", "Professor", "Student", "YearHead", "Maintenance", "Family"]}><AppLayout><SettingsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/explorer" element={<ProtectedRoute roles={["Director", "Secretary"]}><AppLayout><ExplorerPage /></AppLayout></ProtectedRoute>} />
        <Route path="/notifications" element={<ProtectedRoute roles={["SuperAdmin", "Director", "Secretary", "Professor", "Student", "YearHead", "Maintenance"]}><AppLayout><NotificationsPage /></AppLayout></ProtectedRoute>} />

        {/* ESTUDIANTE */}
        <Route path="/my-grades" element={<ProtectedRoute roles={["Student"]}><AppLayout><StudentGradesPage /></AppLayout></ProtectedRoute>} />
        <Route path="/my-schedule" element={<ProtectedRoute roles={["Student"]}><AppLayout><StudentSchedulePage /></AppLayout></ProtectedRoute>} />
        <Route path="/my-professors" element={<ProtectedRoute roles={["Student"]}><AppLayout><StudentProfessorsPage /></AppLayout></ProtectedRoute>} />

        {/* PROFESOR Y DECANO */}
        <Route path="/prof-schedule" element={<ProtectedRoute roles={["Professor"]}><AppLayout><ProfessorSchedulePage /></AppLayout></ProtectedRoute>} /> 
        <Route path="/faculty-reports" element={<ProtectedRoute roles={["Director", "YearHead", "Secretary"]}><AppLayout><FacultyReportsPage /></AppLayout></ProtectedRoute>} />
        <Route path="/reserve" element={<ProtectedRoute roles={["Professor"]}><AppLayout><ReservePage /></AppLayout></ProtectedRoute>} />
        
        <Route path="/family" element={<ProtectedRoute roles={["Family", "Director", "Secretary"]}><AppLayout><AcademicModulesPage mode="family" /></AppLayout></ProtectedRoute>} />
        <Route path="/tasks" element={<ProtectedRoute roles={["Professor", "Student", "Director", "YearHead"]}><AppLayout><AcademicModulesPage mode="tasks" /></AppLayout></ProtectedRoute>} />
        <Route path="/reports" element={<ProtectedRoute roles={["Director", "Secretary", "YearHead"]}><AppLayout><AcademicModulesPage mode="reports" /></AppLayout></ProtectedRoute>} />
        <Route path="/billing" element={<ProtectedRoute roles={["Director", "Secretary"]}><AppLayout><AcademicModulesPage mode="billing" /></AppLayout></ProtectedRoute>} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;