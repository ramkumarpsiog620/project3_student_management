import React from 'react';
import {render,screen,fireEvent} from '@testing-library/react';
import App from '../src/App';
import {api} from '../src/api';
jest.mock('../src/api',()=>({api:{login:jest.fn(),register:jest.fn(),departments:jest.fn(),subjects:jest.fn(),students:jest.fn(),records:jest.fn(),mine:jest.fn()},errorText:e=>e.message}));
beforeEach(()=>{sessionStorage.clear();api.departments.mockResolvedValue([{departmentId:1,departmentName:'ECE'}]);api.subjects.mockResolvedValue([]);api.students.mockResolvedValue([]);api.records.mockResolvedValue([]);api.mine.mockResolvedValue([]);});
function login(){fireEvent.change(screen.getByLabelText(/email address/i),{target:{value:'teacher@example.com'}});fireEvent.change(screen.getByLabelText(/^password/i),{target:{value:'Teacher@123'}});fireEvent.click(screen.getByRole('button',{name:/sign in/i}));}
function registration(){fireEvent.click(screen.getByRole('button',{name:/create an account/i}));}
test('Login form displays email and password',()=>{render(<App/>);expect(screen.getByLabelText(/email address/i)).toBeInTheDocument();expect(screen.getByLabelText(/^password/i)).toBeInTheDocument();});
test('Successful login opens teacher dashboard',async()=>{api.login.mockResolvedValue({token:'mock-token',userId:1,name:'Arun',designation:'Teacher',departmentId:1});render(<App/>);login();expect(await screen.findByText('The marks ledger.')).toBeInTheDocument();expect(api.login).toHaveBeenCalledWith({email:'teacher@example.com',password:'Teacher@123'});await screen.findByText('No records to display.');});
test('Failed login displays error message',async()=>{api.login.mockRejectedValue(new Error('Invalid email or password'));render(<App/>);login();expect(await screen.findByText('Invalid email or password')).toBeInTheDocument();});
test('Registration loads departments',async()=>{render(<App/>);registration();fireEvent.mouseDown(screen.getByRole('combobox',{name:/department/i}));expect(await screen.findByRole('option',{name:'ECE'})).toBeInTheDocument();expect(api.departments).toHaveBeenCalled();});
test('Teacher selection displays registration key field',async()=>{render(<App/>);registration();expect(screen.queryByLabelText(/teacher registration key/i)).not.toBeInTheDocument();fireEvent.mouseDown(screen.getByRole('combobox',{name:/designation/i}));fireEvent.click(await screen.findByRole('option',{name:'Teacher'}));expect(screen.getByLabelText(/teacher registration key/i)).toBeInTheDocument();});
