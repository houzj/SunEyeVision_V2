
void FUN_1807330d0(longlong param_1)

{
  *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + -1;
                    /* WARNING: Could not recover jumptable at 0x0001807330f3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(**(longlong **)
                 (*(longlong *)(param_1 + 0x10) + 8 + (longlong)*(int *)(param_1 + 8) * 8) + 0x30))
            ();
  return;
}

