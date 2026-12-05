
undefined1 FUN_1801d2280(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  ulonglong *puVar1;
  undefined1 uVar2;
  undefined1 local_30 [40];
  
  puVar1 = param_2 + 2;
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  FUN_1801d8f80(local_30,param_2,*puVar1 & 0xffffffff,0xffffffff,0xfffffffffffffffe);
  uVar2 = FUN_1801d2150(param_1,local_30,param_3);
  FUN_1801d9000(local_30);
  return uVar2;
}

