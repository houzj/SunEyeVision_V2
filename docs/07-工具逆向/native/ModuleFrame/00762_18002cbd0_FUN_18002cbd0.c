
short FUN_18002cbd0(short *param_1)

{
  short sVar1;
  
  sVar1 = *param_1;
  if (sVar1 < 0x202) {
    if (sVar1 == 0x201) {
      return param_1[0x2d];
    }
    if (sVar1 == 6) {
      return param_1[0x191];
    }
    if (sVar1 == 0xbd) {
      return param_1[0xf1];
    }
    if (sVar1 == 0xbe) {
      return param_1[0xb5];
    }
    if (sVar1 == 0xfd) {
      return param_1[0x85];
    }
  }
  else {
    if (sVar1 == 0x203) {
      return param_1[0x12d];
    }
    if (sVar1 == 0x205) {
      return param_1[0x59];
    }
    if (sVar1 == 0x27e) {
      return param_1[0x161];
    }
  }
                    /* WARNING: Subroutine does not return */
  abort();
}

