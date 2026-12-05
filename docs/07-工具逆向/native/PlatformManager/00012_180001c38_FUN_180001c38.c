
void FUN_180001c38(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  undefined8 uVar1;
  
  if (param_3 != 0) {
    if (*(longlong *)(param_3 + 0x38) != 0) {
      (*pcRam0000000180852200)();
    }
    uVar1 = FUN_1800010d8(param_2);
    *(undefined8 *)(param_3 + 0x38) = uVar1;
    FUN_180001c00(param_1,param_3);
  }
  return;
}

