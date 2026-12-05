
ulonglong FUN_180163c20(longlong param_1)

{
  uint uVar1;
  ulonglong uVar2;
  
  if (*(longlong *)(param_1 + 0x20) != 0) {
                    /* WARNING: Could not recover jumptable at 0x000180163c36. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar2 = (**(code **)(param_1 + 0x18))();
    return uVar2;
  }
  uVar1 = (**(code **)(param_1 + 0x48))(*(undefined8 *)(param_1 + 0x38));
  if (uVar1 == 0xffffffff) {
    return 0xffffffffffffffff;
  }
  return (ulonglong)uVar1;
}

