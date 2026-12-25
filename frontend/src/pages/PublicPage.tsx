import { Link } from 'react-router-dom';
import { School, Users, CalendarDays, ChartNoAxesCombined, ClipboardList, Monitor, ShieldCheck, ArrowRight } from 'lucide-react';

const features = [
  { title: 'Gestión académica', icon: School, description: 'Organiza estudiantes, cursos, asignaturas y calificaciones.', view: 'students' },
  { title: 'Profesores', icon: ClipboardList, description: 'Asistencia, horarios y planificación docente.', view: 'teacher' },
  { title: 'Estudiantes y familias', icon: Users, description: 'Consulta del progreso y actividades académicas.', view: 'family' },
  { title: 'Aulas y medios', icon: Monitor, description: 'Control de espacios, recursos y reservas.', view: 'resources' },
  { title: 'Informes', icon: ChartNoAxesCombined, description: 'Indicadores académicos para apoyar decisiones.', view: 'reports' },
  { title: 'Organización escolar', icon: CalendarDays, description: 'Calendario y tareas de cada asignatura.', view: 'tasks' }
];
export default function PublicPage() {
  return <div className="min-h-screen text-slate-900 bg-slate-50">
    <header className="sticky top-0 z-20 bg-white/90 backdrop-blur border-b">
      <div className="max-w-6xl mx-auto px-5 py-3 flex justify-between items-center gap-3">
        <Link to="/" className="flex items-center gap-2 font-display text-2xl font-bold"><img src="/assets/flor.png" alt="" className="w-10 h-10 object-contain"/> LYRA</Link>
        <Link to="/login" className="px-4 py-2 border border-purple-300 rounded-xl font-bold text-purple-800">Iniciar sesión</Link>
      </div>
    </header>
    <main>
      <section className="relative bg-cover bg-center" style={{backgroundImage:"url('/assets/fondo_acceso_claro.jpg')"}}>
        <div className="bg-white/60"><div className="max-w-6xl mx-auto px-5 py-16 md:py-24 grid md:grid-cols-2 gap-10 items-center">
          <div><p className="text-purple-800 font-semibold mb-3">Gestión educativa</p><h1 className="font-display text-4xl md:text-6xl font-extrabold leading-tight">Tu institución, <span className="text-purple-700">conectada.</span></h1>
          <p className="text-lg mt-5 max-w-lg">Organiza la vida académica, conecta a tu comunidad y administra los recursos de tu centro educativo.</p>
          <div className="flex flex-wrap gap-3 mt-8"><Link className="btn-lyra px-5 py-3 inline-flex gap-2 items-center" to="/demo">Explorar demostración <ArrowRight size={18}/></Link><a href="#funciones" className="px-5 py-3 rounded-xl border border-purple-300 font-semibold bg-white/80">Ver funcionalidades</a></div></div>
          <div className="glass-card bg-white/90 p-5 shadow-xl">
            <div className="flex items-center gap-2 mb-5"><img src="/assets/flor.png" alt="" className="w-8 h-8"/> <b>Panel de ejemplo</b><span className="ml-auto text-xs text-slate-500">Datos ficticios</span></div>
            <div className="grid grid-cols-2 gap-3">{[['Estudiantes','120'],['Docentes','12'],['Asistencia','94%'],['Cursos','6']].map(([label,value])=><div key={label} className="rounded-xl bg-purple-50 p-4"><p className="text-sm">{label}</p><strong className="text-3xl text-purple-800">{value}</strong></div>)}</div>
            <div className="mt-5 border-t pt-4"><b>Asistencia semanal</b><div className="flex gap-3 items-end h-28 mt-3">{[90,96,93,98,92].map((v,i)=><div key={i} className="flex-1 flex flex-col justify-end h-full"><div className="bg-gradient-to-t from-purple-600 to-pink-400 rounded-t" style={{height:v+'%'}}/><span className="text-xs text-center">{["L","M","X","J","V"][i]}</span></div>)}</div></div>
          </div>
        </div></div>
      </section>
      <section id="funciones" className="max-w-6xl mx-auto px-5 py-14"><h2 className="text-3xl font-display font-bold mb-7">Explora las funcionalidades</h2><div className="grid sm:grid-cols-2 lg:grid-cols-3 gap-5">{features.map(f=><Link to={'/demo?view='+f.view} key={f.title} className="glass-card bg-white p-6 hover:shadow-lg transition"><f.icon size={30} className="text-purple-600 mb-4"/><h3 className="text-xl font-bold">{f.title}</h3><p className="text-slate-600 mt-2">{f.description}</p><span className="inline-flex items-center gap-2 text-purple-700 mt-4 font-semibold">Ver ejemplo <ArrowRight size={15}/></span></Link>)}</div></section>
      <section className="max-w-6xl mx-auto px-5 pb-14"><div className="rounded-2xl bg-gradient-to-r from-blue-100 via-purple-100 to-pink-100 p-6 flex flex-col sm:flex-row items-center gap-4"><ShieldCheck size={40} className="text-purple-700"/><div className="flex-1"><h2 className="text-xl font-bold">Tu información no es pública</h2><p>La demostración utiliza exclusivamente datos ficticios y no conecta con expedientes reales.</p></div><Link to="/demo" className="btn-lyra px-5 py-3">Probar demo</Link></div></section>
    </main><footer className="border-t text-center px-5 py-6 text-sm">LYRA · Desarrollado por Olivia Ibañez Mustelier</footer>
  </div>
}
