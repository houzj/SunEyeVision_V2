
longlong FUN_1800615c0(longlong param_1,int param_2)

{
  if ((param_2 == 0) || (param_2 == 5)) {
    return param_1 + 0x60;
  }
  if ((param_2 != 1) && (param_2 != 6)) {
    if ((param_2 != 3) && (param_2 != 8)) {
      return param_1 + 0x4a8;
    }
    return param_1 + 0x560;
  }
  return param_1 + 0x428;
}

