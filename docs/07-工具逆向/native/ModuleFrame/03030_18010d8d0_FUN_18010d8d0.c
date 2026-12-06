
void FUN_18010d8d0(longlong param_1)

{
  undefined1 local_res8 [32];
  
  FUN_18006f0c0((undefined8 *)(param_1 + 8),local_res8,**(undefined8 **)(param_1 + 8),
                *(undefined8 **)(param_1 + 8));
                    /* WARNING: Could not recover jumptable at 0x00018010d8f9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 8));
  return;
}

