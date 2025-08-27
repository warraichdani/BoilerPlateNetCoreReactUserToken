import { useEffect, useState } from 'react';
import { useNavigate } from "react-router-dom";
import { useAuth } from '../context/AuthContext';
import '../App.css';
import axios from '../api/axios';

interface Forecast {
    date: string;
    temperatureC: number;
    temperatureF: number;
    summary: string;
}

function Home() {
    const { logout } = useAuth();
    const navigate = useNavigate();
    const [forecasts, setForecasts] = useState<Forecast[]>();

    useEffect(() => {
        populateWeatherData();
    }, []);

    const handleLogout = () => {
        logout();
        navigate("/login");
    };

    const contents = forecasts === undefined
        ? <p><em>Loading... Please refresh once the ASP.NET backend has started. See <a href="https://aka.ms/jspsintegrationreact">https://aka.ms/jspsintegrationreact</a> for more details.</em></p>
        : <table className="table table-striped" aria-labelledby="tableLabel">
            <thead>
                <tr>
                    <th>Date</th>
                    <th>Temp. (C)</th>
                    <th>Temp. (F)</th>
                    <th>Summary</th>
                </tr>
            </thead>
            <tbody>
                {forecasts.map(forecast =>
                    <tr key={forecast.date}>
                        <td>{forecast.date}</td>
                        <td>{forecast.temperatureC}</td>
                        <td>{forecast.temperatureF}</td>
                        <td>{forecast.summary}</td>
                    </tr>
                )}
            </tbody>
        </table>;

    return (
        <div>
            {/* Topbar */}
            <div style={{
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'space-between',
                padding: '10px 20px',
                backgroundColor: '#f5f5f5',
                borderBottom: '1px solid #ccc'
            }}>
                <button onClick={handleLogout} style={{ fontSize: '1rem' }}>Logout</button>
                <h2>Dashboard</h2>
                <div /> {/* Empty div for spacing */}
            </div>
            
            {/* Main Content */}
            <div style={{ padding: '20px' }}>
            <h1 id="tableLabel">Weather forecast</h1>
            <p>This component demonstrates fetching data from the server.</p>
                {contents}
            </div>
        </div>
    );

    async function populateWeatherData() {
        try {
            const response = await axios.get('weatherforecast');
            setForecasts(response.data);
        } catch (error) {
            console.error("Failed to load data", error);
        }
    }
}

export default Home;