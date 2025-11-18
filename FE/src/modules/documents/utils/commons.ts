import { mockedUsers } from "../components/DocumentUploadModal/ShareWithUsers";

export const getUserNameFromUserId = (userId: string) => {
  return mockedUsers.find((user) => user.id === userId)?.name;
};
