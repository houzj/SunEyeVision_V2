
longlong FUN_1806e3790(undefined8 *param_1,char param_2,ulonglong param_3)

{
  undefined8 *puVar1;
  char *pcVar2;
  char *pcVar3;
  char *pcVar4;
  
  if ((param_3 < (ulonglong)param_1[2]) &&
     (pcVar3 = (char *)(param_1[2] - param_3), pcVar3 != (char *)0x0)) {
    puVar1 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar1 = (undefined8 *)*param_1;
    }
    pcVar4 = (char *)((longlong)puVar1 + param_3);
    while ((pcVar3 != (char *)0x0 &&
           (pcVar2 = (char *)memchr(pcVar4,(int)param_2,pcVar3), pcVar2 != (char *)0x0))) {
      if (*pcVar2 == param_2) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar2 - (longlong)param_1;
      }
      pcVar3 = pcVar4 + (longlong)(pcVar3 + (-1 - (longlong)pcVar2));
      pcVar4 = pcVar2 + 1;
    }
  }
  return -1;
}

