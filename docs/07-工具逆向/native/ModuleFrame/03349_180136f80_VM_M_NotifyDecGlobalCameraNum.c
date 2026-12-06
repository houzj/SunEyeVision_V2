
undefined8 VM_M_NotifyDecGlobalCameraNum(longlong param_1,undefined8 param_2,int param_3)

{
  undefined8 uVar1;
  
                    /* 0x136f80  150  VM_M_NotifyDecGlobalCameraNum */
  if ((param_1 != 0) && (param_3 == -0x35353536)) {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar1 = FUN_18012db30();
    return uVar1;
  }
  return 0xe0000001;
}

