import { useEffect, useRef, useCallback, useState } from 'react';
import * as signalR from '@microsoft/signalr';
import type { Message } from '../api/messages';

const HUB_URL = import.meta.env.VITE_API_URL
  ? `${import.meta.env.VITE_API_URL}/hubs/chat`
  : 'https://localhost:5001/hubs/chat';

interface UseSignalRProps {
  onMessageReceived?: (message: Message) => void;
  onUserJoined?: (userId: string, userName: string) => void;
  onUserLeft?: (userId: string, userName: string) => void;
  onUserTyping?: (userId: string, userName: string) => void;
}

export const useSignalR = ({
  onMessageReceived,
  onUserJoined,
  onUserLeft,
  onUserTyping,
}: UseSignalRProps = {}) => {
  const connectionRef = useRef<signalR.HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState(false);

  useEffect(() => {
    const token = localStorage.getItem('accessToken');
    if (!token) return;

    const connection = new signalR.HubConnectionBuilder()
      .withUrl(HUB_URL, {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();

    connectionRef.current = connection;

    connection.on('ReceiveMessage', (message: Message) => {
      onMessageReceived?.(message);
    });

    connection.on('UserJoinedRoom', (userId: string, userName: string) => {
      onUserJoined?.(userId, userName);
    });

    connection.on('UserLeftRoom', (userId: string, userName: string) => {
      onUserLeft?.(userId, userName);
    });

    connection.on('UserTyping', (userId: string, userName: string) => {
      onUserTyping?.(userId, userName);
    });

    connection
      .start()
      .then(() => {
        console.log('SignalR Connected');
        setIsConnected(true);
      })
      .catch((err) => console.error('SignalR Connection Error:', err));

    connection.onclose(() => setIsConnected(false));
    connection.onreconnected(() => setIsConnected(true));
    connection.onreconnecting(() => setIsConnected(false));

    return () => {
      connection.stop();
      setIsConnected(false);
    };
  }, [onMessageReceived, onUserJoined, onUserLeft, onUserTyping]);

  const joinRoom = useCallback(async (roomId: string) => {
    if (connectionRef.current?.state === signalR.HubConnectionState.Connected) {
      await connectionRef.current.invoke('JoinRoom', roomId);
    }
  }, []);

  const leaveRoom = useCallback(async (roomId: string) => {
    if (connectionRef.current?.state === signalR.HubConnectionState.Connected) {
      await connectionRef.current.invoke('LeaveRoom', roomId);
    }
  }, []);

  const sendTypingIndicator = useCallback(async (roomId: string) => {
    if (connectionRef.current?.state === signalR.HubConnectionState.Connected) {
      await connectionRef.current.invoke('SendTyping', roomId);
    }
  }, []);

  return {
    joinRoom,
    leaveRoom,
    sendTypingIndicator,
    isConnected,
  };
};
