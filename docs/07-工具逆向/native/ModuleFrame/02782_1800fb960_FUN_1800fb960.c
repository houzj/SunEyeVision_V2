
void FUN_1800fb960(longlong param_1)

{
  _Mtx_destroy(param_1 + 0x70);
  if (*(longlong *)(param_1 + 0x58) != 0) {
    FUN_180093600();
    operator_delete(*(void **)(param_1 + 0x58));
    *(undefined8 *)(param_1 + 0x58) = 0;
    *(undefined8 *)(param_1 + 0x60) = 0;
    *(undefined8 *)(param_1 + 0x68) = 0;
  }
  FUN_1800f3e90(param_1 + 0x20);
  operator_delete(*(void **)(param_1 + 0x20));
  *(undefined8 *)(param_1 + 0x20) = 0;
  _Mtx_destroy(param_1 + 0x10);
  _Mtx_destroy(param_1 + 8);
                    /* WARNING: Could not recover jumptable at 0x0001800fb9e3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(param_1);
  return;
}

