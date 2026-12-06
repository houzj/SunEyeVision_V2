
ulonglong FUN_1805821c0(undefined8 *param_1,char *param_2,ulonglong param_3,ulonglong param_4)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  char *pcVar5;
  undefined8 *puVar6;
  char *pcVar7;
  
  uVar3 = param_1[2];
  if (param_4 == 0) {
    if (param_3 < uVar3) {
      uVar3 = param_3;
    }
    return uVar3;
  }
  if (param_4 <= uVar3) {
    uVar4 = uVar3 - param_4;
    if (param_3 < uVar3 - param_4) {
      uVar4 = param_3;
    }
    puVar6 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar6 = (undefined8 *)*param_1;
    }
    cVar1 = *param_2;
    pcVar7 = (char *)((longlong)puVar6 + uVar4);
    while( true ) {
      if ((*pcVar7 == cVar1) && (iVar2 = func_0x00018074660a(pcVar7,param_2,param_4), iVar2 == 0)) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)pcVar7 - (longlong)param_1;
      }
      pcVar5 = (char *)func_0x000180577f10(param_1);
      if (pcVar7 == pcVar5) break;
      pcVar7 = pcVar7 + -1;
    }
  }
  return 0xffffffffffffffff;
}

