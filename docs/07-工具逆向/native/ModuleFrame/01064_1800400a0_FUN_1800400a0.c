
void FUN_1800400a0(longlong param_1)

{
  undefined1 local_res8 [32];
  
  if (0xf < *(ulonglong *)(param_1 + 0x50)) {
    operator_delete(*(void **)(param_1 + 0x38));
  }
  *(undefined8 *)(param_1 + 0x50) = 0xf;
  *(undefined8 *)(param_1 + 0x48) = 0;
  *(undefined1 *)(param_1 + 0x38) = 0;
  _Mtx_destroy(param_1 + 0x18);
  FUN_18006ec20(param_1 + 8,local_res8,**(undefined8 **)(param_1 + 8),*(undefined8 **)(param_1 + 8))
  ;
                    /* WARNING: Could not recover jumptable at 0x0001800400f9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 8));
  return;
}

