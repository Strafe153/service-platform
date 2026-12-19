import { styled } from "@mui/material";

const VisuallyHiddenInput = styled("input")({
  clipPath: "inset(50%)",
  width: 1,
  height: 1,
  whiteSpace: "nowrap",
  overflow: "hidden",
  position: "absolute",
  bottom: 0,
  left: 0,
});

export default VisuallyHiddenInput;
