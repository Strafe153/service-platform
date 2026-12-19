import { useQuery } from "@tanstack/react-query";
import ErrorMessage from "../../components/common/ErrorMessage";
import { getCurrentUser, updateCurrentUser } from "../../services/users.service";
import { getSubId } from "../../services/auth.service";
import UserDetails from "../../features/user-profile/UserDetails";
import Loader from "../../components/common/Loader";
import { usersKey } from "../../configuration/queryKeys";

export default function CurrentUserProfile() {
  const { data: user, isError, error, isPending } = useQuery({
    queryKey: [usersKey, getSubId()],
    queryFn: getCurrentUser,
  });

  if (isPending) {
    return <Loader />;
  }

  if (isError) {
    return <ErrorMessage value={error.message} />;
  }

  return (
    <UserDetails
      user={user}
      isCurrentUser={false}
      isError={isError}
      error={error}
      updateUserFn={(_, dto) => updateCurrentUser(dto)}
    />
  );
}
