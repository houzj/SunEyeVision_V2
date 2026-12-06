
void FUN_18001b560(undefined1 param_1,char *param_2)

{
  switch(param_1) {
  case 0:
  case 0x47:
  case 0x67:
    if (*param_2 != 'G') {
      *param_2 = 'g';
      return;
    }
    break;
  default:
    FUN_1800192a0();
    return;
  case 0x41:
  case 0x61:
    if (*param_2 != 'A') {
      return;
    }
    param_2[1] = '\x01';
    return;
  case 0x45:
  case 0x65:
    if (*param_2 != 'E') {
      return;
    }
    break;
  case 0x46:
  case 0x66:
    if (*param_2 != 'F') {
      return;
    }
    param_2[0] = 'f';
    param_2[1] = '\x01';
    return;
  }
  param_2[1] = '\x01';
  return;
}

