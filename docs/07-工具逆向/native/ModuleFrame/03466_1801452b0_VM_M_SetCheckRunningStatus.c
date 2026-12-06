
undefined8 VM_M_SetCheckRunningStatus(undefined4 *param_1)

{
                    /* 0x1452b0  183  VM_M_SetCheckRunningStatus */
  if (param_1 == (undefined4 *)0x0) {
    return 0xe0000001;
  }
  DAT_1802a6690 = *param_1;
  DAT_1802a6694 = param_1[1];
  DAT_1802a6698 = param_1[2];
  return 0;
}

