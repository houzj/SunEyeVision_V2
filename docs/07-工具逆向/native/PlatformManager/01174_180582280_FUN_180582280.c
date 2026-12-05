
longlong FUN_180582280(undefined8 *param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  char *pcVar4;
  char *pcVar5;
  
  if ((param_4 != 0) && (uVar1 = param_1[2], uVar1 != 0)) {
    if (uVar1 <= param_3) {
      param_3 = uVar1 - 1;
    }
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    pcVar5 = (char *)((longlong)puVar2 + param_3);
    while( true ) {
      if ((param_4 != 0) && (lVar3 = memchr(param_2,(int)*pcVar5,param_4), lVar3 != 0)) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar5 - (longlong)param_1;
      }
      pcVar4 = (char *)func_0x000180577f10(param_1);
      if (pcVar5 == pcVar4) break;
      pcVar5 = pcVar5 + -1;
    }
  }
  return -1;
}

