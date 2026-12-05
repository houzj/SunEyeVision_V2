
void FUN_1801520f0(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x30) != 0) {
    FUN_180152030(param_1,*(longlong *)(param_1 + 0x30),*(undefined8 *)(param_1 + 0x38));
    operator_delete(*(void **)(param_1 + 0x30));
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
  }
  _Cnd_destroy(param_1 + 0x10);
  _Cnd_destroy(param_1 + 8);
                    /* WARNING: Could not recover jumptable at 0x00018015213f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(param_1);
  return;
}

