
undefined8 VM_M_SetEventCalBack(code *param_1,undefined8 param_2)

{
                    /* 0x141260  187  VM_M_SetEventCalBack */
  DAT_1802b2180 = param_2;
  PTR_FUN_1802a6258 = FUN_180001c30;
  if (param_1 != (code *)0x0) {
    PTR_FUN_1802a6258 = param_1;
  }
  return 0;
}

