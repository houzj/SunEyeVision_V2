
undefined8 * FUN_180108270(undefined8 *param_1,longlong param_2,char *param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  lVar4 = 0;
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  lVar2 = lVar4;
  if (*param_3 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_3[lVar2] != '\0');
  }
  lVar2 = lVar2 + *(longlong *)(param_2 + 0x10);
  if ((param_1[3] != lVar2) &&
     (cVar1 = FUN_1800065c0(param_1,lVar2,1,param_4,1,0xfffffffffffffffe), cVar1 != '\0')) {
    param_1[2] = 0;
    puVar3 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar3 = (undefined8 *)*param_1;
    }
    *(undefined1 *)puVar3 = 0;
  }
  FUN_18001f7a0(param_1,param_2,0,0xffffffffffffffff);
  if (*param_3 != '\0') {
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (param_3[lVar4] != '\0');
  }
  FUN_18001f5e0(param_1,param_3,lVar4);
  return param_1;
}

