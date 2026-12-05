
void FUN_1801aaaa0(longlong *param_1,undefined8 *param_2)

{
  int *piVar1;
  
  piVar1 = (int *)*param_2;
  if (*piVar1 == 1) {
    *(undefined8 *)(piVar1 + 10) = **(undefined8 **)(piVar1 + 10);
  }
  else {
    FUN_1801a89c0(piVar1 + 2);
  }
                    /* WARNING: Could not recover jumptable at 0x0001801aaae9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x88))(param_1,param_2);
  return;
}

