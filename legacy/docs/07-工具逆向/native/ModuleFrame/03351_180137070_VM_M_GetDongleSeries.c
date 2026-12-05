
undefined8 VM_M_GetDongleSeries(undefined4 *param_1)

{
                    /* 0x137070  88  VM_M_GetDongleSeries */
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
    *param_1 = DAT_1802a6698;
    return 0;
  }
  *param_1 = DAT_1802a6698;
  return 0;
}

