
longlong * FUN_1806fa360(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  undefined4 uVar4;
  
  uVar4 = 0;
  if (*(longlong *)(*param_1 + 0x18) != 0) {
    *param_1 = *(longlong *)(*param_1 + 0x18);
    return param_1;
  }
  cVar2 = FUN_1807001e0(param_1);
  if (cVar2 != '\0') {
    FUN_1806fd010(param_1,param_1[2] + 1,param_3,param_4,uVar4);
    return param_1;
  }
  lVar1 = **(longlong **)(*(longlong *)(param_1[1] + 0x20) + param_1[2] * 8);
  plVar3 = (longlong *)func_0x0001806fa300(param_1 + 3);
  if (*plVar3 == lVar1) {
    FUN_1806fd010(param_1,param_1[2] + 2,param_3,param_4,uVar4);
    return param_1;
  }
  *param_1 = *(longlong *)(param_1[3] + 0x20);
  return param_1;
}

