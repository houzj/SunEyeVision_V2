
longlong FUN_180581560(undefined8 *param_1,char param_2,ulonglong param_3)

{
  undefined8 *puVar1;
  char *pcVar2;
  ulonglong uVar3;
  char *pcVar4;
  
  if (param_1[2] != 0) {
    uVar3 = param_1[2] - 1;
    if (param_3 < uVar3) {
      uVar3 = param_3;
    }
    puVar1 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar1 = (undefined8 *)*param_1;
    }
    pcVar4 = (char *)((longlong)puVar1 + uVar3);
    while( true ) {
      if (*pcVar4 == param_2) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar4 - (longlong)param_1;
      }
      pcVar2 = (char *)func_0x000180577f10(param_1);
      if (pcVar4 == pcVar2) break;
      pcVar4 = pcVar4 + -1;
    }
  }
  return -1;
}

