import React from 'react';
import {render,screen,within} from '@testing-library/react';
import App from '../src/App';
import {api} from '../src/api';
jest.mock('../src/api',()=>({api:{departments:jest.fn(),subjects:jest.fn(),students:jest.fn(),records:jest.fn(),mine:jest.fn()},errorText:e=>e.message}));
const records=[{recordId:1,studentId:2,studentName:'Vijay',subjectId:1,subjectName:'Digital Electronics',marks:85}];
beforeEach(()=>{sessionStorage.clear();api.departments.mockResolvedValue([{departmentId:1,departmentName:'ECE'}]);api.subjects.mockResolvedValue([{subjectId:1,subjectName:'Digital Electronics'}]);api.students.mockResolvedValue([{userId:2,name:'Vijay'}]);api.records.mockResolvedValue(records);api.mine.mockResolvedValue(records);});
function createSession(role){sessionStorage.setItem('academic-session',JSON.stringify({token:'mock-token',userId:role==='Teacher'?1:2,name:role==='Teacher'?'Arun':'Vijay',designation:role,departmentId:1}));}
test('Teacher can see CRUD controls',async()=>{createSession('Teacher');render(<App/>);expect(await screen.findByRole('button',{name:'Edit'})).toBeInTheDocument();expect(screen.getByRole('button',{name:/add record/i})).toBeEnabled();expect(screen.getByRole('button',{name:'Delete'})).toBeInTheDocument();expect(api.records).toHaveBeenCalledWith('mock-token');});
test('Student can view marks but cannot modify records',async()=>{createSession('Student');render(<App/>);const heading=await screen.findByRole('heading',{name:'Digital Electronics'});expect(heading.closest('article')).toHaveTextContent('85 / 100');expect(screen.queryByRole('button',{name:/add record/i})).not.toBeInTheDocument();expect(screen.queryByRole('button',{name:'Edit'})).not.toBeInTheDocument();expect(screen.queryByRole('button',{name:'Delete'})).not.toBeInTheDocument();expect(api.mine).toHaveBeenCalledWith('mock-token');expect(api.records).not.toHaveBeenCalled();});
test('Dashboard displays error when API fails',async()=>{createSession('Teacher');api.records.mockRejectedValue(new Error('Unable to load records'));render(<App/>);expect(await screen.findByText('Unable to load records')).toBeInTheDocument();});
