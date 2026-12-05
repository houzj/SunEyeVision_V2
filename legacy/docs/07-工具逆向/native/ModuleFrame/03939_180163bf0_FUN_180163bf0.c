
undefined8 FUN_180163bf0(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  undefined8 uVar1;
  
  if (*(code **)(param_1 + 0x20) != (code *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x000180163c00. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar1 = (**(code **)(param_1 + 0x20))(*(undefined8 *)(param_1 + 0x38));
    return uVar1;
  }
  if ((param_3 & 0xffffffff) != param_3) {
    return 0xffffffff;
  }
                    /* WARNING: Could not recover jumptable at 0x000180163c13. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar1 = (**(code **)(param_1 + 0x50))(*(undefined8 *)(param_1 + 0x38));
  return uVar1;
}

