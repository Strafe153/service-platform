import { Box, Button, IconButton } from "@mui/material";
import { useParams } from "react-router";
import { useTranslation } from "react-i18next";
import CenteredBox from "../../components/common/CenteredBox";
import ErrorMessage from "../../components/common/ErrorMessage";
import { isGuid } from "../../utils/common.utils";
import type { UserReadDto } from "../../types/user.types";
import type { ErrorProps, ParameterlessAction } from "../../types/common.types";
import PhotoIcon from "@mui/icons-material/Photo";
import { getPicture, uploadPicture } from "../../services/picture.service";
import { getFetchPresignedUrl, getUploadPresignedUrl, updateCurrentUserProfilePictureKey, updateUserProfilePictureKey } from "../../services/users.service";
import { useState, type ChangeEvent } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { getSubId } from "../../services/auth.service";
import VisuallyHiddenInput from "../../components/common/VisuallyHiddenInput";
import UserInformation from "./UserInformation";
import { presignedUrlTime } from "../../configuration/configs";
import { profilePictureKey, usersKey } from "../../configuration/queryKeys";

type UserViewProps = {
  user: UserReadDto;
  isCurrentUser: boolean;
  setEditMode: ParameterlessAction;
} & ErrorProps;

export default function UserView({
  user,
  isError,
  error,
  isCurrentUser,
  setEditMode
}: UserViewProps) {
  const params = useParams();
  const queryClient = useQueryClient();
  const { t } = useTranslation();
  
  const [updatedProfilePicKey, setUpdatedProfilePic] = useState<string | undefined>();
  const profilePicKey = updatedProfilePicKey ?? user.profilePictureKey;

  const { data: profilePic } = useQuery({
    queryKey: [profilePictureKey, profilePicKey],
    queryFn: async () => {
      if (!profilePicKey) {
        return null;
      }

      const urlDto = await getFetchPresignedUrl(profilePicKey);
      const picResponse = await getPicture(urlDto.url);

      if (!picResponse.ok) {
        return null;
      }

      return picResponse.url;
    },
    enabled: !!profilePicKey,
    staleTime: presignedUrlTime,
  });

  async function updateProfilePicture(event: ChangeEvent<HTMLInputElement, HTMLInputElement>) {
    const files = event.target.files;

    if (!files || files.length < 1) {
      return;
    }

    const file = files[0];
    const urlDto = await getUploadPresignedUrl(file.type);
    const uploadResponse = await uploadPicture(urlDto.url, file);

    if (!uploadResponse.ok) {
      return;
    }

    if (isCurrentUser) {
      await updateUserProfilePictureKey({
        id: user.id,
        key: urlDto.key
      });
    } else {
      await updateCurrentUserProfilePictureKey({ key: urlDto.key });
    }

    setUpdatedProfilePic(urlDto.key);

    const userId = isCurrentUser ? user.id : getSubId();
    await queryClient.invalidateQueries({ queryKey: [usersKey, userId] });
  }

  if (isCurrentUser && !isGuid(params.id)) {
    return <ErrorMessage value="user.errors.incorrectId" />;
  }
  
  if (isError) {
    return <ErrorMessage value={error.message} />;
  }

  return (
    <CenteredBox>
      <Box>
        {!!profilePic
          && <Box
            component="img"
            src={profilePic}
            sx={{
              width: "100%",
              maxWidth: "12.5rem",
              aspectRatio: "1 / 1",
              objectFit: "cover",
              objectPosition: "center",
              display: "block",
              mx: "auto",
              mb: 2,
            }}
          />
        }

        <UserInformation user={user} />

        <CenteredBox
          sx={{
            gap: 1,
            mt: 2,
          }}
        >
          <Button
            onClick={setEditMode}
            sx={{
              width: "100%",
            }}
          >
            {t("user.edit")}
          </Button>

          <IconButton
            component="label"
            color="primary"
            sx={{
              bgcolor: "primary.main",
              color: "primary.contrastText",
              borderRadius: 1,
              "&:hover": {
                bgcolor: "primary.dark"
              },
            }}
          >
            <PhotoIcon />
            <VisuallyHiddenInput
              type="file"
              accept="image/*"
              onChange={updateProfilePicture}
            />
          </IconButton>
        </CenteredBox>
      </Box>
    </CenteredBox>
  );
}
