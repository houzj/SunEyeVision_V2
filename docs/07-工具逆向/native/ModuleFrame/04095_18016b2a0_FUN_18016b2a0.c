
void FUN_18016b2a0(undefined8 param_1,longlong param_2)

{
  *(int *)(param_2 + 8) = *(int *)(param_2 + 8) + -1;
                    /* WARNING: Could not recover jumptable at 0x00018016b2c3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(**(longlong **)
                 (*(longlong *)(param_2 + 0x10) + 8 + (longlong)*(int *)(param_2 + 8) * 8) + 0x30))
            ();
  return;
}

