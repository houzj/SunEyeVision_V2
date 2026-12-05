
undefined8 VM_M_SetResultCallback(code *param_1,undefined8 param_2)

{
                    /* 0x1409f0  228  VM_M_SetResultCallback */
  DAT_1802b2188 = param_2;
  PTR_FUN_1802a6260 = FUN_180001c30;
  if (param_1 != (code *)0x0) {
    PTR_FUN_1802a6260 = param_1;
  }
  return 0;
}

