
void FUN_1801486b0(longlong param_1)

{
  undefined8 *puVar1;
  
  if (*(FILE **)(param_1 + 0x60) != (FILE *)0x0) {
    fclose(*(FILE **)(param_1 + 0x60));
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  if (7 < *(ulonglong *)(param_1 + 0x80)) {
    operator_delete(*(void **)(param_1 + 0x68));
  }
  *(undefined8 *)(param_1 + 0x80) = 7;
  *(undefined8 *)(param_1 + 0x78) = 0;
  *(undefined2 *)(param_1 + 0x68) = 0;
  if (7 < *(ulonglong *)(param_1 + 0x38)) {
    operator_delete(*(void **)(param_1 + 0x20));
  }
  *(undefined8 *)(param_1 + 0x38) = 7;
  *(undefined8 *)(param_1 + 0x30) = 0;
  *(undefined2 *)(param_1 + 0x20) = 0;
  _Mtx_destroy(param_1 + 0x18);
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  return;
}

