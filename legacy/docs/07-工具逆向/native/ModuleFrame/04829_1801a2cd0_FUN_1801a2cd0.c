
undefined8 * FUN_1801a2cd0(undefined8 *param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  lVar3 = *(longlong *)(param_2 + 0x10) + *(longlong *)(param_3 + 0x10);
  if ((param_1[3] != lVar3) &&
     (cVar1 = FUN_1800065c0(param_1,lVar3,1,param_4,1,0xfffffffffffffffe), cVar1 != '\0')) {
    param_1[2] = 0;
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    *(undefined1 *)puVar2 = 0;
  }
  FUN_18001f7a0(param_1,param_2,0,0xffffffffffffffff);
  FUN_18001f7a0(param_1,param_3,0,0xffffffffffffffff);
  return param_1;
}

