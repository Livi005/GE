import { useMemo, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { Home, Users, GraduationCap, BookOpen, CalendarDays, Monitor, ChartNoAxesCombined, Wallet, Search, Menu, X, Moon, Sun, ChevronLeft, ChevronRight, ShieldCheck, Clock, CheckCircle2 } from 'lucide-react';

const views = {
 overview:{title:'Panel general',role:'Dirección',icon:Home,subtitle:'Resumen académico de la institución de ejemplo.',headers:['Actividad','Área','Estado'],rows:[['Revisión del informe mensual','Dirección','Disponible'],['Planificación de la semana','Docencia','Programada'],['Reserva de laboratorio','Recursos','Confirmada']]},
 students:{title:'Estudiantes',role:'Secretaría',icon:Users,subtitle:'Consulta de expedientes y matrículas.',headers:['Estudiante ficticio','Curso','Estado'],rows:[['Estudiante Demo 01','1.º A','Activo'],['Estudiante Demo 02','2.º A','Activo'],['Estudiante Demo 03','3.º B','Activo'],['Estudiante Demo 04','1.º A','Activo'],['Estudiante Demo 05','2.º B','Activo'],['Estudiante Demo 06','3.º A','Activo'],['Estudiante Demo 07','1.º B','Activo']]},
 teacher:{title:'Asistencia y calificaciones',role:'Docente',icon:GraduationCap,subtitle:'Seguimiento del grupo de Matemática · 1.º A.',headers:['Estudiante ficticio','Calificación','Asistencia'],rows:[['Estudiante Demo 01','91','Presente'],['Estudiante Demo 02','87','Justificado'],['Estudiante Demo 03','94','Presente'],['Estudiante Demo 04','76','Ausente'],['Estudiante Demo 05','89','Presente']]},
 tasks:{title:'Tareas y planificación',role:'Docente',icon:CalendarDays,subtitle:'Actividades, fechas de entrega y seguimiento.',headers:['Actividad','Asignatura','Estado'],rows:[['Ejercicios de repaso','Matemática','Programada'],['Lectura de texto','Historia','Pendiente'],['Trabajo práctico','Ciencias','En revisión'],['Problemas de geometría','Matemática','Entregada']]},
 family:{title:'Portal de familia',role:'Familia',icon:BookOpen,subtitle:'Progreso del Estudiante Demo 01 · 1.º A.',headers:['Asignatura','Calificación','Asistencia'],rows:[['Matemática','91','96%'],['Historia','87','92%'],['Ciencias','94','98%'],['Lengua','89','97%']]},
 resources:{title:'Aulas y medios',role:'Recursos',icon:Monitor,subtitle:'Disponibilidad de recursos de la institución.',headers:['Recurso','Ubicación','Estado'],rows:[['Proyector Demo','Aula 01','Disponible'],['Computadora Demo','Laboratorio','Disponible'],['Aula Demo','Edificio A','Reservada'],['Equipo audiovisual','Aula 03','Disponible']]},
 reports:{title:'Informes académicos',role:'Dirección',icon:ChartNoAxesCombined,subtitle:'Indicadores agregados por curso.',headers:['Curso','Promedio','Asistencia'],rows:[['1.º A','88','95%'],['2.º A','92','97%'],['3.º B','85','91%'],['2.º B','86','93%']]},
 billing:{title:'Facturación opcional',role:'Secretaría',icon:Wallet,subtitle:'Vista de ejemplo de cargos internos; no son pagos reales.',headers:['Concepto','Importe (ejemplo)','Estado'],rows:[['Material didáctico','10,00','Pagado'],['Actividad extracurricular','15,00','Pendiente'],['Servicio de comedor','20,00','Pagado']]}
} as const;
type View=keyof typeof views;
const metrics=[{label:'Estudiantes',value:'120',icon:Users},{label:'Docentes',value:'12',icon:GraduationCap},{label:'Asistencia',value:'94%',icon:CheckCircle2},{label:'Cursos',value:'6',icon:BookOpen}];
export function PreviewChart(){return <div className="lyra-chart"><div className="lyra-chart-head"><div><h3>Asistencia semanal</h3><p>Registro ilustrativo · 5 días</p></div><span className="lyra-pill">94% promedio</span></div><div className="lyra-bars">{[90,96,93,98,92].map((v,i)=><div key={i}><span>{v}%</span><div className="lyra-bar-track"><i style={{height:v+'%'}}/></div><small>{['Lun','Mar','Mié','Jue','Vie'][i]}</small></div>)}</div></div>}
export default function DemoPage(){
 const [params,setParams]=useSearchParams();const raw=params.get('view');const view=raw && Object.hasOwn(views,raw)?raw as View:'overview';const data=views[view];
 const [query,setQuery]=useState('');const [page,setPage]=useState(1);const [dark,setDark]=useState(false);const [menu,setMenu]=useState(false);
 const filtered=useMemo(()=>data.rows.filter(r=>r.join(' ').toLowerCase().includes(query.toLowerCase().trim())),[data,query]);const pages=Math.max(1,Math.ceil(filtered.length/5));const current=Math.min(page,pages);
 const select=(key:View)=>{setParams({view:key});setQuery('');setPage(1);setMenu(false);};
 const status=(value:string)=>['Activo','Presente','Disponible','Confirmada','Entregada','Pagado'].includes(value)?'good':['Pendiente','Justificado','En revisión','Programada','Reservada'].includes(value)?'waiting':value==='Ausente'?'bad':'';
 return <div className={'lyra-demo '+(dark?'lyra-dark':'')}>
  {menu&&<button className="lyra-overlay" aria-label="Cerrar menú" onClick={()=>setMenu(false)}/>}
  <aside className={'lyra-demo-sidebar '+(menu?'is-open':'')}>
   <Link to="/" className="lyra-brand"><img src="/assets/flor.png" alt=""/><div><strong>LYRA</strong><small>Gestión escolar</small></div></Link>
   <nav aria-label="Módulos de demostración">{Object.entries(views).map(([key,v])=><button key={key} onClick={()=>select(key as View)} aria-current={view===key?'page':undefined} className={view===key?'active':''}><v.icon size={18}/>{v.title}</button>)}</nav>
   <div className="lyra-sidebar-bottom"><ShieldCheck size={18}/><span>Entorno de ejemplo<br/><small>Sin acceso a datos reales</small></span></div>
  </aside>
  <div className="lyra-demo-main">
   <header className="lyra-demo-header"><button className="lyra-icon-button lyra-mobile-menu" aria-label="Abrir menú" onClick={()=>setMenu(!menu)}>{menu?<X/>:<Menu/>}</button><div className="lyra-breadcrumb">Demostración <span>/</span> {data.role}</div><div className="lyra-header-actions"><button className="lyra-icon-button" onClick={()=>setDark(!dark)} aria-label={dark?'Modo claro':'Modo oscuro'}>{dark?<Sun size={19}/>:<Moon size={19}/>}</button><Link to="/" className="lyra-outline lyra-return">Volver al inicio</Link><span className="lyra-avatar" aria-label="Usuario ficticio">D</span></div></header>
   <main className="lyra-workspace">
    <div className="lyra-notice" role="status"><ShieldCheck size={21}/><div><strong>Demostración · Solo lectura</strong><p>Todos los datos son ficticios. Explora las funcionalidades sin modificar información real.</p></div></div>
    <div className="lyra-page-title"><div><h1>{data.title}</h1><p>{data.subtitle}</p></div><span className="lyra-pill"><Clock size={15}/> Curso de ejemplo</span></div>
    {view==='overview'&&<div className="lyra-metrics">{metrics.map(m=><div className="lyra-panel lyra-metric" key={m.label}><span className="lyra-metric-icon"><m.icon size={21}/></span><div><small>{m.label}</small><strong>{m.value}</strong></div></div>)}</div>}
    {(view==='overview'||view==='reports')&&<PreviewChart/>}
    <section className="lyra-panel lyra-table-panel"><div className="lyra-table-toolbar"><div><h2>{view==='overview'?'Actividad reciente':data.title}</h2><p>{filtered.length} registros de muestra</p></div><label className="lyra-search"><Search size={19}/><input aria-label="Buscar registros" placeholder="Buscar…" value={query} onChange={e=>{setQuery(e.target.value);setPage(1)}}/></label></div>
    <div className="lyra-table-scroll"><table><thead><tr>{data.headers.map(h=><th key={h}>{h}</th>)}</tr></thead><tbody>{filtered.slice((current-1)*5,current*5).map((r,i)=><tr key={i}>{r.map((c,j)=><td key={j}>{j===r.length-1&&status(c)?<span className={'lyra-status '+status(c)}>{c}</span>:c}</td>)}</tr>)}{!filtered.length&&<tr><td colSpan={data.headers.length} className="lyra-empty">No se encontraron registros.</td></tr>}</tbody></table></div>
    <div className="lyra-table-footer"><span>Página {current} de {pages}</span><div><button className="lyra-icon-button" disabled={current===1} onClick={()=>setPage(current-1)} aria-label="Página anterior"><ChevronLeft size={18}/></button><button className="lyra-icon-button" disabled={current===pages} onClick={()=>setPage(current+1)} aria-label="Página siguiente"><ChevronRight size={18}/></button></div></div></section>
    <footer className="lyra-demo-footer">LYRA · Olivia Ibañez Mustelier</footer>
   </main>
  </div>
 </div>
}
