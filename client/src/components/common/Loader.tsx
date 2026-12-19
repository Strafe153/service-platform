import CenteredBox from "./CenteredBox";
import CircularProgress from "@mui/material/CircularProgress";

export default function Loader() {
  return <CenteredBox>
    <CircularProgress />
  </CenteredBox>;
}
