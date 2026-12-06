
undefined8 VM_M_SetNotifyEventCallback(longlong param_1)

{
  undefined8 uVar1;
  
                    /* 0x135ef0  221  VM_M_SetNotifyEventCallback */
  if (param_1 == 0) {
    return 0xe0000001;
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar1 = FUN_180129350();
  return uVar1;
}

