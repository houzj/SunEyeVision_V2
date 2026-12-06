
longlong FUN_1801e37f0(undefined8 *param_1,void *param_2,ulonglong param_3,size_t param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  void *pvVar3;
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
      if ((param_4 != 0) && (pvVar3 = memchr(param_2,(int)*pcVar5,param_4), pvVar3 != (void *)0x0))
      {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar5 - (longlong)param_1;
      }
      pcVar4 = (char *)FUN_180006450(param_1);
      if (pcVar5 == pcVar4) break;
      pcVar5 = pcVar5 + -1;
    }
  }
  return -1;
}

