import { useTranslation } from "react-i18next";
import { Typography } from "@mui/material";
import CenteredBox from "./CenteredBox";

type ErrorMessageProps = {
  value: string;
};

export default function ErrorMessage({ value }: ErrorMessageProps) {
  const { t } = useTranslation();

  return (
    <CenteredBox>
      <Typography
        variant="h5"
        color="error"
      >
        {t(value)}
      </Typography>
    </CenteredBox>
  );
}
