
undefined8 FUN_18071bb30(longlong *param_1,longlong param_2)

{
  undefined8 uVar1;
  
  if (param_2 != 0) {
    uVar1 = (**(code **)(*param_1 + 0x18))();
    func_0x0001805783e0(param_2,uVar1);
    return uVar1;
  }
                    /* WARNING: Could not recover jumptable at 0x00018071bb6a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar1 = (**(code **)(*param_1 + 0x18))();
  return uVar1;
}

