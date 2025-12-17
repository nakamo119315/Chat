import apiClient from './client';
import type { User } from './auth';

export interface Message {
  id: string;
  chatRoomId: string;
  senderId: string;
  content: string;
  sentAt: string;
  editedAt?: string;
  sender?: User;
}

export interface SendMessageRequest {
  roomId: string;
  content: string;
}

export interface EditMessageRequest {
  content: string;
}

export const messagesApi = {
  getRoomMessages: async (roomId: string, skip = 0, take = 50): Promise<Message[]> => {
    const response = await apiClient.get<Message[]>(`/messages/${roomId}?skip=${skip}&take=${take}`);
    return response.data;
  },

  sendMessage: async (data: SendMessageRequest): Promise<Message> => {
    const response = await apiClient.post<Message>('/messages', data);
    return response.data;
  },

  editMessage: async (id: string, data: EditMessageRequest): Promise<Message> => {
    const response = await apiClient.put<Message>(`/messages/${id}`, data);
    return response.data;
  },

  deleteMessage: async (id: string): Promise<void> => {
    await apiClient.delete(`/messages/${id}`);
  },
};
