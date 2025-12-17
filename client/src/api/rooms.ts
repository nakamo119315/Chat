import apiClient from './client';
import type { User } from './auth';

export interface ChatRoom {
  id: string;
  name: string;
  description?: string;
  roomType: RoomType;
  createdByUserId: string;
  createdAt: string;
  lastActivityAt?: string;
  memberCount?: number;
}

export const RoomType = {
  Private: 0,
  Open: 1,
} as const;
export type RoomType = typeof RoomType[keyof typeof RoomType];

export interface RoomMember {
  userId: string;
  chatRoomId: string;
  role: MemberRole;
  joinedAt: string;
  user?: User;
}

export const MemberRole = {
  Member: 0,
  Moderator: 1,
  Owner: 2,
} as const;
export type MemberRole = typeof MemberRole[keyof typeof MemberRole];

export interface CreateRoomRequest {
  name: string;
  roomType: RoomType;
  description?: string;
}

export interface UpdateRoomRequest {
  name: string;
  description?: string;
}

export const roomsApi = {
  getMyRooms: async (): Promise<ChatRoom[]> => {
    const response = await apiClient.get<ChatRoom[]>('/rooms/my');
    return response.data;
  },

  getOpenRooms: async (skip = 0, take = 20, search?: string): Promise<ChatRoom[]> => {
    const params = new URLSearchParams({ skip: skip.toString(), take: take.toString() });
    if (search) params.append('search', search);
    const response = await apiClient.get<ChatRoom[]>(`/rooms/open?${params}`);
    return response.data;
  },

  getRoom: async (id: string): Promise<ChatRoom> => {
    const response = await apiClient.get<ChatRoom>(`/rooms/${id}`);
    return response.data;
  },

  createRoom: async (data: CreateRoomRequest): Promise<ChatRoom> => {
    const response = await apiClient.post<ChatRoom>('/rooms', data);
    return response.data;
  },

  updateRoom: async (id: string, data: UpdateRoomRequest): Promise<ChatRoom> => {
    const response = await apiClient.put<ChatRoom>(`/rooms/${id}`, data);
    return response.data;
  },

  deleteRoom: async (id: string): Promise<void> => {
    await apiClient.delete(`/rooms/${id}`);
  },

  joinRoom: async (id: string): Promise<void> => {
    await apiClient.post(`/rooms/${id}/join`);
  },

  leaveRoom: async (id: string): Promise<void> => {
    await apiClient.post(`/rooms/${id}/leave`);
  },
};
