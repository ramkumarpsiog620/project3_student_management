import axios from 'axios';
const client=axios.create({baseURL:import.meta.env.VITE_API_URL || 'https://localhost:7116/api',timeout:15000});
const auth=token=>({headers:{Authorization:`Bearer ${token}`}});
export const api={
 departments:()=>client.get('/departments').then(r=>r.data),
 register:data=>client.post('/auth/register',data),
 login:data=>client.post('/auth/login',data).then(r=>r.data),
 students:t=>client.get('/students',auth(t)).then(r=>r.data),
 subjects:t=>client.get('/subjects',auth(t)).then(r=>r.data),
 records:t=>client.get('/records',auth(t)).then(r=>r.data),
 mine:t=>client.get('/records/my',auth(t)).then(r=>r.data),
 add:(t,data)=>client.post('/records',data,auth(t)),
 update:(t,id,marks)=>client.put(`/records/${id}`,{marks},auth(t)),
 remove:(t,id)=>client.delete(`/records/${id}`,auth(t))
};
export function errorText(e){const d=e.response?.data;return d?.message || (d?.errors && Object.values(d.errors).flat().join(' ')) || d?.title || (e.response?.status===401?'Session expired. Please sign in again.':e.response?.status===403?'You are not authorized for this action.':e.response?`Request failed (${e.response.status})`:'Cannot reach the API. Check that the backend is running and its HTTPS certificate is trusted.');}
