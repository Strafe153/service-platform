import { useQuery } from "@tanstack/react-query";
import { getUser, updateUser } from "../../services/users.service";
import { useParams } from "react-router";
import type { Guid } from "../../types/common.types";
import { isGuid } from "../../utils/common.utils";
import ErrorMessage from "../../components/common/ErrorMessage";
import UserDetails from "../../features/user-profile/UserDetails";
import Loader from "../../components/common/Loader";
import { usersKey } from "../../configuration/queryKeys";

export default function UserProfile() {
  const params = useParams();

  const { data: user, isError, error, isPending } = useQuery({
    queryKey: [usersKey, params.id],
    queryFn: () => getUser(params.id as Guid)
  });

  if (!isGuid(params.id)) {
    return <ErrorMessage value="user.errors.incorrectId" />;
  }

  if (isPending) {
    return <Loader />;
  }
  
  if (isError) {
    return <ErrorMessage value={error.message} />;
  }

  return (
    <UserDetails
      user={user}
      isCurrentUser={true}
      isError={isError}
      error={error}
      updateUserFn={updateUser}
    />
  );
}
