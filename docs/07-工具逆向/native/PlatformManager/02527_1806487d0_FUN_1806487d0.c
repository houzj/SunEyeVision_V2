
void FUN_1806487d0(longlong param_1)

{
  undefined8 *puVar1;
  
  _Mtx_destroy(param_1 + 0x18);
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0001806487f9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)*puVar1)(puVar1,1);
    return;
  }
  return;
}

