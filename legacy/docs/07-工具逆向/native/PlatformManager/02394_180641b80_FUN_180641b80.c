
void FUN_180641b80(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x30) != 0) {
    FUN_1806465c0(param_1,*(longlong *)(param_1 + 0x30),*(undefined8 *)(param_1 + 0x38));
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x30));
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
  }
  _Cnd_destroy(param_1 + 0x10);
  _Cnd_destroy(param_1 + 8);
                    /* WARNING: Could not recover jumptable at 0x000180641bcf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(param_1);
  return;
}

