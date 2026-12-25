import { Link, useSearchParams } from 'react-router-dom';
const views = {
 students:{title:'Dirección · Estudiantes',headers:['Estudiante ficticio','Curso','Estado'],rows:[['Estudiante Demo 01','1.º A','Activo'],['Estudiante Demo 02','2.º A','Activo'],['Estudiante Demo 03','3.º B','Activo']]},
 teacher:{title:'Profesor · Asistencia',headers:['Estudiante ficticio','Asignatura','Estado'],rows:[['Estudiante Demo 01','Matemática','Presente'],['Estudiante Demo 02','Matemática','Justificado'],['Estudiante Demo 03','Matemática','Presente']]},
 family:{title:'Familia · Progreso',headers:['Asignatura','Nota de ejemplo','Asistencia'],rows:[['Matemática','91','96%'],['Historia','87','92%'],['Ciencias','94','98%']]},
 resources:{title:'Recursos · Aulas y medios',headers:['Recurso','Ubicación','Estado'],rows:[['Proyector Demo','Aula 01','Disponible'],['Computadora Demo','Laboratorio','Disponible'],['Aula Demo','Edificio A','Reservada']]},
 reports:{title:'Dirección · Informe académico',headers:['Curso','Promedio','Asistencia'],rows:[['1.º A','88','95%'],['2.º A','92','97%'],['3.º B','85','91%']]},
 tasks:{title:'Profesor · Planificación',headers:['Actividad','Asignatura','Estado'],rows:[['Ejercicios de repaso','Matemática','Programada'],['Lectura de texto','Historia','Pendiente'],['Trabajo práctico','Ciencias','En revisión']]}
} as const;
type View=keyof typeof views;
export default function DemoPage(){
 const [params,setParams]=useSearchParams();const raw=params.get('view');const view=raw && Object.hasOwn(views,raw)?raw as View:'students';const data=views[view];
 return <div className="min-h-screen bg-gradient-to-br from-blue-50 via-purple-50 to-pink-50 text-slate-900">
 <header className="bg-white/90 border-b px-5 py-3 flex items-center justify-between"><Link to="/" className="font-display text-xl font-bold flex items-center gap-2"><img src="/assets/flor.png" alt="" className="w-9"/> LYRA</Link><Link to="/login" className="text-purple-700 font-bold">Acceso privado</Link></header>
 <main className="max-w-6xl mx-auto p-4 md:p-8"><div role="status" className="rounded-xl border border-amber-300 bg-amber-50 text-amber-950 p-4 mb-6"><strong>Modo demostración · Solo lectura</strong><p>Los datos son ficticios. Esta vista permite conocer la plataforma, sin acceso a información personal ni modificación de registros reales.</p></div>
 <div className="grid md:grid-cols-[220px_1fr] gap-5"><nav aria-label="Perfiles de ejemplo" className="glass-card p-3 space-y-2">{Object.entries(views).map(([key,v])=><button key={key} onClick={()=>setParams({view:key})} aria-current={key===view?'page':undefined} className={'w-full text-left p-3 rounded-xl '+(key===view?'bg-purple-100 font-bold text-purple-800':'hover:bg-purple-50')}>{v.title}</button>)}</nav>
 <section className="glass-card bg-white/80 p-5 min-w-0"><h1 className="text-2xl font-display font-bold mb-3">{data.title}</h1><p className="text-slate-600 mb-5">Vista ilustrativa de la funcionalidad. No representa una institución real.</p><div className="overflow-auto"><table className="w-full text-left"><thead><tr>{data.headers.map(h=><th className="p-3" key={h}>{h}</th>)}</tr></thead><tbody>{data.rows.map((row,i)=><tr key={i} className="border-b">{row.map((cell,j)=><td className="p-3" key={j}>{cell}</td>)}</tr>)}</tbody></table></div></section></div></main></div>
}
