
undefined8
FUN_1800138c0(undefined8 param_1,int param_2,int param_3,ulonglong param_4,undefined1 *param_5,
             uint *param_6)

{
  undefined8 uVar1;
  char *pcVar2;
  uint uVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  ulonglong uVar7;
  char *pcVar8;
  
  if ((param_3 == 1) || (param_3 == 2)) {
    uVar1 = 0;
    uVar5 = (uint)((param_4 & 7) != 0) + ((uint)(param_4 >> 3) & 0x1fffffff);
    if (uVar5 < param_2 + 0xbU) {
      uVar1 = 0x16;
    }
    else {
      if (*param_6 < uVar5) {
        uVar1 = 6;
      }
      else {
        uVar3 = uVar5 - param_2;
        pcVar8 = param_5 + 2;
        uVar4 = uVar3 - 3;
        if (param_3 == 2) {
          FUN_180016420(pcVar8,uVar4);
          uVar7 = 0;
          pcVar2 = pcVar8;
          if (uVar4 != 0) {
            do {
              if (*pcVar2 == '\0') {
                do {
                  FUN_180016420(pcVar8 + uVar7,1);
                } while (*pcVar2 == '\0');
              }
              uVar6 = (int)uVar7 + 1;
              uVar7 = (ulonglong)uVar6;
              pcVar2 = pcVar2 + 1;
            } while (uVar6 < uVar4);
          }
        }
        else {
          FUN_1800178b0(pcVar8,0xff,uVar4);
        }
        *param_5 = 0;
        param_5[1] = (char)param_3;
        param_5[uVar3 - 1] = 0;
        FUN_1800182c0(param_5 + uVar3,param_1,param_2);
      }
      *param_6 = uVar5;
    }
  }
  else {
    uVar1 = 0x18;
  }
  return uVar1;
}

