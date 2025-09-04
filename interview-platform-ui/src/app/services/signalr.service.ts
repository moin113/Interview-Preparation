import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';
import { AuthService } from './auth.service';

export interface InterviewQuestion {
  id: string;
  text: string;
  type: string;
  category: string;
  difficulty: string;
}

export interface QuestionData {
  questionNumber: number;
  totalQuestions: number;
  question: InterviewQuestion;
  progress: number;
}

export interface InterviewCompletedData {
  message: string;
  totalQuestions: number;
  answers: any[];
  sessionId: number;
}

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private hubConnection: HubConnection | null = null;
  private connectionState = new BehaviorSubject<string>('Disconnected');
  private currentQuestion = new BehaviorSubject<QuestionData | null>(null);
  private interviewError = new BehaviorSubject<string | null>(null);
  private interviewCompleted = new BehaviorSubject<InterviewCompletedData | null>(null);

  public connectionState$ = this.connectionState.asObservable();
  public currentQuestion$ = this.currentQuestion.asObservable();
  public interviewError$ = this.interviewError.asObservable();
  public interviewCompleted$ = this.interviewCompleted.asObservable();

  constructor(private authService: AuthService) {}

  public async startConnection(): Promise<void> {
    const token = this.authService.getToken();
    if (!token) {
      throw new Error('No authentication token available');
    }

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(`http://localhost:7000/interviewHub?access_token=${token}`)
      .withAutomaticReconnect([0, 2000, 10000, 30000])
      .configureLogging(LogLevel.Warning) // Reduce logging for better performance
      .build();

    // Set up event handlers
    this.setupEventHandlers();

    try {
      await this.hubConnection.start();
      this.connectionState.next('Connected');
      console.log('SignalR connection established');
    } catch (error) {
      console.error('Error starting SignalR connection:', error);
      this.connectionState.next('Failed');
      throw error;
    }
  }

  public async stopConnection(): Promise<void> {
    if (this.hubConnection) {
      try {
        await this.hubConnection.stop();
        this.connectionState.next('Disconnected');
        console.log('SignalR connection stopped');
      } catch (error) {
        console.error('Error stopping SignalR connection:', error);
      }
    }
  }

  public async startInterview(resumeId: number): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === 'Connected') {
      try {
        await this.hubConnection.invoke('StartInterview', resumeId);
      } catch (error) {
        console.error('Error starting interview:', error);
        throw error;
      }
    } else {
      throw new Error('SignalR connection is not established');
    }
  }

  public async submitAnswer(answer: string): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === 'Connected') {
      try {
        console.log('SignalR: Submitting answer:', answer);
        await this.hubConnection.invoke('SubmitAnswer', answer);
        console.log('SignalR: Answer submitted successfully');
      } catch (error) {
        console.error('SignalR: Error submitting answer:', error);
        throw error;
      }
    } else {
      const errorMsg = `SignalR connection is not established. Current state: ${this.hubConnection?.state || 'null'}`;
      console.error(errorMsg);
      throw new Error(errorMsg);
    }
  }

  private setupEventHandlers(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('NextQuestion', (data: QuestionData) => {
      console.log('SignalR: Received next question:', data);
      this.currentQuestion.next(data);
      // Clear any previous errors when receiving a new question
      this.interviewError.next(null);
    });

    this.hubConnection.on('InterviewError', (error: string) => {
      console.error('SignalR: Interview error:', error);
      this.interviewError.next(error);
    });

    this.hubConnection.on('InterviewCompleted', (data: InterviewCompletedData) => {
      console.log('SignalR: Interview completed:', data);
      this.interviewCompleted.next(data);
    });

    this.hubConnection.onreconnecting(() => {
      this.connectionState.next('Reconnecting');
      console.log('SignalR reconnecting...');
    });

    this.hubConnection.onreconnected(() => {
      this.connectionState.next('Connected');
      console.log('SignalR reconnected');
    });

    this.hubConnection.onclose(() => {
      this.connectionState.next('Disconnected');
      console.log('SignalR connection closed');
    });
  }

  public isConnected(): boolean {
    return this.hubConnection?.state === 'Connected';
  }

  public getConnectionState(): string {
    return this.hubConnection?.state || 'Disconnected';
  }

  // Clear observables
  public clearState(): void {
    this.currentQuestion.next(null);
    this.interviewError.next(null);
    this.interviewCompleted.next(null);
  }
}
