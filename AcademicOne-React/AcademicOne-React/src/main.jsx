import React from 'react';
import {createRoot} from 'react-dom/client';
import {ThemeProvider,createTheme,CssBaseline} from '@mui/material';
import App from './App';
import './styles.css';
const theme=createTheme({palette:{primary:{main:'#f5c400',contrastText:'#201e17'},background:{default:'#f7f6ef'},text:{primary:'#22231e'}},shape:{borderRadius:10},typography:{fontFamily:'Arial, sans-serif',button:{textTransform:'none',fontWeight:700}}});
createRoot(document.getElementById('root')).render(<ThemeProvider theme={theme}><CssBaseline/><App/></ThemeProvider>);
