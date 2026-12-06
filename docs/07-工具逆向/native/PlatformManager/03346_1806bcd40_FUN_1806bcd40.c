
void FUN_1806bcd40(undefined8 param_1,undefined8 param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_1806fcda0(param_2);
  *(int *)(lVar1 + 8) = *(int *)(lVar1 + 8) + -1;
                    /* WARNING: Could not recover jumptable at 0x0001806bcd6b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(**(longlong **)(*(longlong *)(lVar1 + 0x10) + 8 + (longlong)*(int *)(lVar1 + 8) * 8)
              + 0x30))();
  return;
}

