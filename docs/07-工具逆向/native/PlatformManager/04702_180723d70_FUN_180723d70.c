
undefined1 FUN_180723d70(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  ulonglong *puVar1;
  undefined1 uVar2;
  undefined1 auStack_30 [40];
  
  puVar1 = param_2 + 2;
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  func_0x00018072abb0(auStack_30,param_2,*puVar1 & 0xffffffff,0xffffffff,0xfffffffffffffffe);
  uVar2 = FUN_180723c40(param_1,auStack_30,param_3);
  func_0x00018072ac30(auStack_30);
  return uVar2;
}

