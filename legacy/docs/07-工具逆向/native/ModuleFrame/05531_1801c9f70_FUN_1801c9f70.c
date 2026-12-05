
undefined8 FUN_1801c9f70(longlong *param_1,longlong param_2)

{
  undefined8 uVar1;
  
  if (param_2 != 0) {
    uVar1 = (**(code **)(*param_1 + 0x18))();
    FUN_180006920(param_2,uVar1);
    return uVar1;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801c9faa. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar1 = (**(code **)(*param_1 + 0x18))();
  return uVar1;
}

