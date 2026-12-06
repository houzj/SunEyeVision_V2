
ulonglong FUN_1805820d0(undefined8 *param_1,char *param_2,ulonglong param_3,ulonglong param_4)

{
  int iVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  
  if ((param_4 == 0) && (param_3 <= (ulonglong)param_1[2])) {
    return param_3;
  }
  if ((param_3 < (ulonglong)param_1[2]) && (uVar4 = param_1[2] - param_3, param_4 <= uVar4)) {
    lVar5 = uVar4 + (1 - param_4);
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    lVar6 = (longlong)puVar2 + param_3;
    while ((lVar5 != 0 && (lVar3 = memchr(lVar6,(int)*param_2,lVar5), lVar3 != 0))) {
      if ((param_4 == 0) || (iVar1 = func_0x00018074660a(lVar3,param_2,param_4), iVar1 == 0)) {
        if (0xf < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return lVar3 - (longlong)param_1;
      }
      lVar5 = lVar5 + (lVar6 - lVar3) + -1;
      lVar6 = lVar3 + 1;
    }
  }
  return 0xffffffffffffffff;
}

