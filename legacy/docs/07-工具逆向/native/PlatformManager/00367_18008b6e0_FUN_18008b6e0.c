
undefined8 FUN_18008b6e0(int param_1,int param_2,undefined4 param_3,longlong param_4,int param_5)

{
  bool bStack_1b1;
  int iStack_184;
  undefined1 auStack_178 [144];
  undefined1 auStack_e8 [156];
  int iStack_4c;
  int iStack_48;
  int iStack_44;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  int iStack_24;
  int iStack_20;
  undefined4 uStack_1c;
  longlong lStack_18;
  int iStack_c;
  undefined8 uStack_8;
  
  iStack_c = param_5;
  uStack_30 = 0;
  uStack_38 = 0;
  uStack_40 = 0;
  iStack_44 = 0;
  iStack_4c = 0;
  iStack_24 = param_1;
  iStack_20 = param_2;
  uStack_1c = param_3;
  lStack_18 = param_4;
  if (param_5 == 0) {
    uStack_30 = FUN_180001d20();
    uStack_40 = func_0x0001800024dc(uStack_30);
    FUN_180001158(uStack_30);
    uStack_8 = uStack_40;
  }
  else {
    if (param_2 == 3) {
      if (param_1 == 2) {
        iStack_44 = 0x90;
        iStack_184 = 0;
      }
      else {
        if (((param_1 == 4) || (param_1 == 3)) || (param_1 == 5)) {
          iStack_44 = 0x56;
        }
        else {
          if ((param_1 != 0) && (param_1 != 1)) {
            return 0;
          }
          iStack_44 = 0x4a;
        }
        iStack_184 = 0x1a;
      }
    }
    else if (param_1 == 2) {
      iStack_44 = 0x48;
      iStack_184 = 0;
    }
    else {
      if ((param_1 != 0) && (param_1 != 1)) {
        return 0;
      }
      iStack_44 = 0x2c;
      iStack_184 = 4;
    }
    if (param_5 % iStack_44 == 0) {
      iStack_4c = param_5 / iStack_44;
      for (iStack_48 = 0; iStack_48 != iStack_4c; iStack_48 = iStack_48 + 1) {
        if (*(int *)(param_4 + iStack_48 * iStack_44 + (longlong)iStack_184) == 0) {
          func_0x000180746604(auStack_178,param_4 + iStack_48 * iStack_44,iStack_44);
          break;
        }
      }
      if (iStack_48 == iStack_4c) {
        uStack_8 = 0;
      }
      else {
        if (iStack_24 == 2) {
          if (iStack_20 == 3) {
            FUN_18008bca0(auStack_178,auStack_e8);
            func_0x000180746604(auStack_178,auStack_e8,0x4a);
          }
          else {
            FUN_18008bdb0(auStack_178,auStack_e8);
            func_0x000180746604(auStack_178,auStack_e8,0x2c);
          }
        }
        uStack_30 = FUN_180001d20();
        for (iStack_48 = 0; iStack_48 != iStack_4c; iStack_48 = iStack_48 + 1) {
          if (iStack_24 == 2) {
            if (iStack_20 == 3) {
              FUN_18008bca0(lStack_18 + iStack_48 * iStack_44,auStack_e8);
            }
            else {
              FUN_18008bdb0(lStack_18 + iStack_48 * iStack_44,auStack_e8);
            }
          }
          else {
            func_0x000180746604(auStack_e8,lStack_18 + iStack_48 * iStack_44,(longlong)iStack_44);
          }
          if (iStack_20 == 3) {
            bStack_1b1 = true;
            if ((iStack_24 != 4) && (bStack_1b1 = true, iStack_24 != 3)) {
              bStack_1b1 = iStack_24 == 5;
            }
            uStack_38 = FUN_18008be80(bStack_1b1,uStack_1c,auStack_178,auStack_e8);
          }
          else {
            uStack_38 = FUN_18008bf90(auStack_178,auStack_e8);
          }
          FUN_180001c00(uStack_30,uStack_38);
        }
        uStack_40 = func_0x0001800024dc(uStack_30);
        FUN_180001158(uStack_30);
        uStack_8 = uStack_40;
      }
    }
    else {
      uStack_8 = 0;
    }
  }
  return uStack_8;
}

