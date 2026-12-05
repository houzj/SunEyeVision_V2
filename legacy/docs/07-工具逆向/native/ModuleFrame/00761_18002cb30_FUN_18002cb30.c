
short FUN_18002cb30(short *param_1)

{
  short sVar1;
  
  sVar1 = *param_1;
  if (sVar1 < 0x202) {
    if (sVar1 == 0x201) {
      return param_1[0x2c];
    }
    if (sVar1 == 6) {
      return param_1[400];
    }
    if (sVar1 == 0xbd) {
      return param_1[0xf0];
    }
    if (sVar1 == 0xbe) {
      return param_1[0xb4];
    }
    if (sVar1 == 0xfd) {
      return param_1[0x84];
    }
  }
  else {
    if (sVar1 == 0x203) {
      return param_1[300];
    }
    if (sVar1 == 0x205) {
      return param_1[0x58];
    }
    if (sVar1 == 0x27e) {
      return param_1[0x160];
    }
  }
                    /* WARNING: Subroutine does not return */
  abort();
}

