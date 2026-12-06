
undefined4 VM_M_GetFreePort(longlong param_1,int *param_2)

{
  undefined4 uVar1;
  undefined *puVar2;
  
                    /* 0x136ff0  91  VM_M_GetFreePort */
  if (param_1 == 0) {
    return 0xe0000001;
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  puVar2 = PTR_FUN_1802a6258;
  *param_2 = 0;
  if (puVar2 != (undefined *)0x0) {
    (*(code *)puVar2)(0x11,param_2,DAT_1802b2180);
  }
  uVar1 = 0;
  if (*param_2 == 0) {
    uVar1 = 0xe0000104;
  }
  return uVar1;
}

