
undefined8 VM_M_SetCustomDataCallBack(code *param_1,undefined8 param_2)

{
                    /* 0x141280  184  VM_M_SetCustomDataCallBack */
  DAT_1802b2170 = param_2;
  PTR_FUN_1802a6250 = FUN_180001c30;
  if (param_1 != (code *)0x0) {
    PTR_FUN_1802a6250 = param_1;
  }
  return 0;
}

