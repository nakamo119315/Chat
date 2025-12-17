import React, { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { roomsApi, RoomType } from '../api/rooms';
import type { ChatRoom } from '../api/rooms';

const Home: React.FC = () => {
  const [myRooms, setMyRooms] = useState<ChatRoom[]>([]);
  const [openRooms, setOpenRooms] = useState<ChatRoom[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [showCreateModal, setShowCreateModal] = useState(false);

  const { user, logout } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    loadRooms();
  }, []);

  const loadRooms = async () => {
    setIsLoading(true);
    try {
      const [my, open] = await Promise.all([
        roomsApi.getMyRooms(),
        roomsApi.getOpenRooms(),
      ]);
      setMyRooms(my);
      setOpenRooms(open);
    } catch (error) {
      console.error('Failed to load rooms:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleJoinRoom = async (roomId: string) => {
    try {
      await roomsApi.joinRoom(roomId);
      await loadRooms();
      navigate(`/chat/${roomId}`);
    } catch (error) {
      console.error('Failed to join room:', error);
    }
  };

  const handleLogout = async () => {
    await logout();
    navigate('/login');
  };

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Header */}
      <header className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 py-4 flex justify-between items-center">
          <h1 className="text-2xl font-bold text-gray-800">Chat App</h1>
          <div className="flex items-center space-x-4">
            <span className="text-gray-600">Welcome, {user?.displayName}</span>
            <button
              onClick={handleLogout}
              className="text-gray-600 hover:text-gray-800"
            >
              Logout
            </button>
          </div>
        </div>
      </header>

      <main className="max-w-7xl mx-auto px-4 py-8">
        {/* Create Room Button */}
        <div className="mb-6">
          <button
            onClick={() => setShowCreateModal(true)}
            className="bg-blue-500 text-white px-4 py-2 rounded-md hover:bg-blue-600"
          >
            Create New Room
          </button>
        </div>

        {isLoading ? (
          <div className="text-center py-8">Loading...</div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
            {/* My Rooms */}
            <div>
              <h2 className="text-xl font-semibold mb-4">My Rooms</h2>
              {myRooms.length === 0 ? (
                <p className="text-gray-500">You haven't joined any rooms yet.</p>
              ) : (
                <div className="space-y-3">
                  {myRooms.map((room) => (
                    <Link
                      key={room.id}
                      to={`/chat/${room.id}`}
                      className="block bg-white p-4 rounded-lg shadow hover:shadow-md transition"
                    >
                      <h3 className="font-medium text-gray-800">{room.name}</h3>
                      {room.description && (
                        <p className="text-sm text-gray-500 mt-1">{room.description}</p>
                      )}
                      <span className={`text-xs mt-2 inline-block px-2 py-1 rounded ${
                        room.roomType === RoomType.Open
                          ? 'bg-green-100 text-green-700'
                          : 'bg-blue-100 text-blue-700'
                      }`}>
                        {room.roomType === RoomType.Open ? 'Open' : 'Private'}
                      </span>
                    </Link>
                  ))}
                </div>
              )}
            </div>

            {/* Open Rooms */}
            <div>
              <h2 className="text-xl font-semibold mb-4">Open Rooms</h2>
              {openRooms.length === 0 ? (
                <p className="text-gray-500">No open rooms available.</p>
              ) : (
                <div className="space-y-3">
                  {openRooms.map((room) => (
                    <div
                      key={room.id}
                      className="bg-white p-4 rounded-lg shadow hover:shadow-md transition"
                    >
                      <h3 className="font-medium text-gray-800">{room.name}</h3>
                      {room.description && (
                        <p className="text-sm text-gray-500 mt-1">{room.description}</p>
                      )}
                      <div className="mt-3 flex justify-between items-center">
                        <span className="text-xs bg-green-100 text-green-700 px-2 py-1 rounded">
                          Open
                        </span>
                        {myRooms.some((r) => r.id === room.id) ? (
                          <Link
                            to={`/chat/${room.id}`}
                            className="text-sm text-blue-500 hover:underline"
                          >
                            Enter
                          </Link>
                        ) : (
                          <button
                            onClick={() => handleJoinRoom(room.id)}
                            className="text-sm bg-blue-500 text-white px-3 py-1 rounded hover:bg-blue-600"
                          >
                            Join
                          </button>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        )}
      </main>

      {/* Create Room Modal */}
      {showCreateModal && (
        <CreateRoomModal
          onClose={() => setShowCreateModal(false)}
          onCreated={() => {
            setShowCreateModal(false);
            loadRooms();
          }}
        />
      )}
    </div>
  );
};

interface CreateRoomModalProps {
  onClose: () => void;
  onCreated: () => void;
}

const CreateRoomModal: React.FC<CreateRoomModalProps> = ({ onClose, onCreated }) => {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [roomType, setRoomType] = useState<typeof RoomType[keyof typeof RoomType]>(RoomType.Open);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      await roomsApi.createRoom({ name, description, roomType });
      onCreated();
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message || 'Failed to create room');
      } else {
        setError('Failed to create room');
      }
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg p-6 w-full max-w-md">
        <h2 className="text-xl font-semibold mb-4">Create New Room</h2>

        {error && (
          <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded mb-4">
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit}>
          <div className="mb-4">
            <label className="block text-gray-700 font-medium mb-2">Room Name</label>
            <input
              type="text"
              value={name}
              onChange={(e) => setName(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              required
            />
          </div>

          <div className="mb-4">
            <label className="block text-gray-700 font-medium mb-2">Description</label>
            <textarea
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              rows={3}
            />
          </div>

          <div className="mb-6">
            <label className="block text-gray-700 font-medium mb-2">Room Type</label>
            <div className="flex space-x-4">
              <label className="flex items-center">
                <input
                  type="radio"
                  value={RoomType.Open}
                  checked={roomType === RoomType.Open}
                  onChange={() => setRoomType(RoomType.Open)}
                  className="mr-2"
                />
                Open
              </label>
              <label className="flex items-center">
                <input
                  type="radio"
                  value={RoomType.Private}
                  checked={roomType === RoomType.Private}
                  onChange={() => setRoomType(RoomType.Private)}
                  className="mr-2"
                />
                Private
              </label>
            </div>
          </div>

          <div className="flex justify-end space-x-3">
            <button
              type="button"
              onClick={onClose}
              className="px-4 py-2 text-gray-600 hover:text-gray-800"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isLoading}
              className="px-4 py-2 bg-blue-500 text-white rounded-md hover:bg-blue-600 disabled:opacity-50"
            >
              {isLoading ? 'Creating...' : 'Create'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default Home;
