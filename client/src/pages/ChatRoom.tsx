import React, { useState, useEffect, useRef, useCallback } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { useSignalR } from '../hooks/useSignalR';
import { roomsApi } from '../api/rooms';
import { messagesApi } from '../api/messages';
import type { ChatRoom as ChatRoomType } from '../api/rooms';
import type { Message } from '../api/messages';

const ChatRoomPage: React.FC = () => {
  const { roomId } = useParams<{ roomId: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();

  const [room, setRoom] = useState<ChatRoomType | null>(null);
  const [messages, setMessages] = useState<Message[]>([]);
  const [newMessage, setNewMessage] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [isSending, setIsSending] = useState(false);

  const messagesEndRef = useRef<HTMLDivElement>(null);

  const handleMessageReceived = useCallback((message: Message) => {
    setMessages((prev) => [...prev, message]);
  }, []);

  const { joinRoom, leaveRoom, sendTypingIndicator } = useSignalR({
    onMessageReceived: handleMessageReceived,
  });

  useEffect(() => {
    if (!roomId) return;

    const loadRoom = async () => {
      setIsLoading(true);
      try {
        const [roomData, messagesData] = await Promise.all([
          roomsApi.getRoom(roomId),
          messagesApi.getRoomMessages(roomId),
        ]);
        setRoom(roomData);
        setMessages(messagesData);
        await joinRoom(roomId);
      } catch (error) {
        console.error('Failed to load room:', error);
        navigate('/');
      } finally {
        setIsLoading(false);
      }
    };

    loadRoom();

    return () => {
      if (roomId) {
        leaveRoom(roomId);
      }
    };
  }, [roomId, navigate, joinRoom, leaveRoom]);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const handleSendMessage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newMessage.trim() || !roomId || isSending) return;

    setIsSending(true);
    try {
      const message = await messagesApi.sendMessage({
        roomId,
        content: newMessage.trim(),
      });
      setMessages((prev) => [...prev, message]);
      setNewMessage('');
    } catch (error) {
      console.error('Failed to send message:', error);
    } finally {
      setIsSending(false);
    }
  };

  const handleLeaveRoom = async () => {
    if (!roomId) return;
    try {
      await roomsApi.leaveRoom(roomId);
      navigate('/');
    } catch (error) {
      console.error('Failed to leave room:', error);
    }
  };

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setNewMessage(e.target.value);
    if (roomId) {
      sendTypingIndicator(roomId);
    }
  };

  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-100">
        <div className="text-gray-500">Loading...</div>
      </div>
    );
  }

  return (
    <div className="min-h-screen flex flex-col bg-gray-100">
      {/* Header */}
      <header className="bg-white shadow px-4 py-3 flex items-center justify-between">
        <div className="flex items-center space-x-4">
          <Link to="/" className="text-gray-600 hover:text-gray-800">
            <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
            </svg>
          </Link>
          <div>
            <h1 className="font-semibold text-gray-800">{room?.name}</h1>
            {room?.description && (
              <p className="text-sm text-gray-500">{room.description}</p>
            )}
          </div>
        </div>
        <button
          onClick={handleLeaveRoom}
          className="text-red-500 hover:text-red-700"
        >
          Leave Room
        </button>
      </header>

      {/* Messages */}
      <div className="flex-1 overflow-y-auto p-4 space-y-4">
        {messages.length === 0 ? (
          <div className="text-center text-gray-500 py-8">
            No messages yet. Start the conversation!
          </div>
        ) : (
          messages.map((message) => (
            <MessageBubble
              key={message.id}
              message={message}
              isOwn={message.senderId === user?.id}
            />
          ))
        )}
        <div ref={messagesEndRef} />
      </div>

      {/* Input */}
      <div className="bg-white border-t p-4">
        <form onSubmit={handleSendMessage} className="flex space-x-3">
          <input
            type="text"
            value={newMessage}
            onChange={handleInputChange}
            placeholder="Type a message..."
            className="flex-1 px-4 py-2 border border-gray-300 rounded-full focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          <button
            type="submit"
            disabled={!newMessage.trim() || isSending}
            className="px-6 py-2 bg-blue-500 text-white rounded-full hover:bg-blue-600 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            Send
          </button>
        </form>
      </div>
    </div>
  );
};

interface MessageBubbleProps {
  message: Message;
  isOwn: boolean;
}

const MessageBubble: React.FC<MessageBubbleProps> = ({ message, isOwn }) => {
  const formatTime = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  };

  return (
    <div className={`flex ${isOwn ? 'justify-end' : 'justify-start'}`}>
      <div
        className={`max-w-xs md:max-w-md lg:max-w-lg px-4 py-2 rounded-2xl ${
          isOwn
            ? 'bg-blue-500 text-white rounded-br-md'
            : 'bg-white text-gray-800 rounded-bl-md shadow'
        }`}
      >
        {!isOwn && message.sender && (
          <div className="text-xs font-medium text-gray-500 mb-1">
            {message.sender.displayName}
          </div>
        )}
        <p className="break-words">{message.content}</p>
        <div
          className={`text-xs mt-1 ${
            isOwn ? 'text-blue-100' : 'text-gray-400'
          }`}
        >
          {formatTime(message.sentAt)}
          {message.editedAt && ' (edited)'}
        </div>
      </div>
    </div>
  );
};

export default ChatRoomPage;
