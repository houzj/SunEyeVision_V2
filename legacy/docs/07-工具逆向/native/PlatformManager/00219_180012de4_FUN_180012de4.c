
undefined8 FUN_180012de4(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined4 auStackX_20 [2];
  
  uVar1 = func_0x00018000fed0(param_1,param_2,auStackX_20);
  uVar2 = func_0x000180012b28(uVar1);
  if ((int)uVar2 == 0) {
    *param_3 = auStackX_20[0];
    uVar2 = 0;
  }
  return uVar2;
}

