
undefined8
FUN_1800137bc(char *param_1,uint param_2,int param_3,uint param_4,undefined8 param_5,uint *param_6,
             undefined4 *param_7)

{
  char *pcVar1;
  uint uVar2;
  uint uVar3;
  undefined8 uVar4;
  uint uVar5;
  
  uVar4 = 7;
  *param_7 = 0;
  uVar5 = (uint)((param_4 & 7) != 0) + (param_4 >> 3);
  if ((uVar5 < param_2) || (uVar5 < 0xb)) {
    uVar4 = 0x16;
  }
  else if ((*param_1 == '\0') && (param_1[1] == (char)param_3)) {
    uVar2 = 2;
    if (param_3 == 2) {
      if (2 < uVar5) {
        pcVar1 = param_1 + 2;
        do {
          if (*pcVar1 == '\0') break;
          uVar2 = uVar2 + 1;
          pcVar1 = pcVar1 + 1;
        } while (uVar2 < uVar5);
      }
      uVar3 = uVar2 - 2;
      if (uVar5 <= uVar2 + 1) {
        return 7;
      }
      if (uVar3 < 8) {
        return 7;
      }
    }
    else {
      if (2 < uVar5 - 1) {
        pcVar1 = param_1 + 2;
        do {
          if (*pcVar1 != -1) break;
          uVar2 = uVar2 + 1;
          pcVar1 = pcVar1 + 1;
        } while (uVar2 < uVar5 - 1);
      }
      if (param_1[uVar2] != '\0') {
        return 7;
      }
      uVar3 = uVar2 - 2;
    }
    uVar5 = (param_2 - uVar3) - 3;
    uVar2 = *param_6;
    *param_6 = uVar5;
    if (uVar2 < uVar5) {
      uVar4 = 6;
    }
    else {
      FUN_1800182c0(param_5,param_1 + (uVar3 + 3),uVar5);
      *param_7 = 1;
      uVar4 = 0;
    }
  }
  return uVar4;
}

