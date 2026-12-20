export interface DemoUserDto {
  userId: string;
  username: string;
}

// Data holds a value for each placeholder of the demo template: teamName and meetingTime.
export interface DemoMailDto {
  recipientIds: string[];
  data: Record<string, string>;
}
