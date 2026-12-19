import { useState } from "react";
import ErrorMessage from "../../components/common/ErrorMessage";
import EditUser from "./EditUser";
import UserView from "./UserView";
import type { UpdateUserFn, UserReadDto } from "../../types/user.types";
import type { ErrorProps } from "../../types/common.types";

type UserDetailsProps = {
  user: UserReadDto;
  isCurrentUser: boolean;
  updateUserFn: UpdateUserFn;
} & ErrorProps;

export default function UserDetails({
  user,
  isCurrentUser,
  isError,
  error,
  updateUserFn
}: UserDetailsProps) {
  const [isEdit, setIsEdit] = useState<boolean>(false);

  if (isError) {
    return <ErrorMessage value={error.message} />;
  }

  const userView = !isEdit
    ? (
      <UserView
        user={user}
        isError={isError}
        error={error}
        isCurrentUser={isCurrentUser}
        setEditMode={() => setIsEdit(true)}
      />
    ) : (
      <EditUser
        user={user}
        checkId={isCurrentUser}
        updateUserFn={updateUserFn}
        setViewMode={() => setIsEdit(false)}
      />
    );

  return userView;
}
