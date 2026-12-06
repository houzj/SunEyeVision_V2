
longlong FUN_1805fb530(undefined8 *param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined8 *puVar4;
  char *pcVar5;
  
  if ((param_4 != 0) && (uVar1 = param_1[2], param_3 < uVar1)) {
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    for (pcVar5 = (char *)((longlong)puVar2 + param_3); pcVar5 < (char *)(uVar1 + (longlong)puVar4);
        pcVar5 = pcVar5 + 1) {
      if ((param_4 != 0) && (lVar3 = memchr(param_2,(int)*pcVar5,param_4), lVar3 != 0)) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar5 - (longlong)param_1;
      }
    }
  }
  return -1;
}

