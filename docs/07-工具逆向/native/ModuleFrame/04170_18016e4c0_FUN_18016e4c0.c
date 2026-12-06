
undefined8 * FUN_18016e4c0(undefined8 *param_1,char *param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar4 = 0;
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  lVar3 = lVar4;
  if (*param_2 != '\0') {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (param_2[lVar3] != '\0');
  }
  lVar3 = *(longlong *)(param_3 + 0x10) + lVar3;
  if ((param_1[3] != lVar3) &&
     (cVar1 = FUN_1800065c0(param_1,lVar3,1,param_4,1,0xfffffffffffffffe), cVar1 != '\0')) {
    param_1[2] = 0;
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    *(undefined1 *)puVar2 = 0;
  }
  if (*param_2 != '\0') {
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (param_2[lVar4] != '\0');
  }
  FUN_18001f5e0(param_1,param_2,lVar4);
  FUN_18001f7a0(param_1,param_3,0,0xffffffffffffffff);
  return param_1;
}

