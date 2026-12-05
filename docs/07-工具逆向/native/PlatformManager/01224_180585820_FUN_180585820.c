
undefined8 *
FUN_180585820(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined *puStackX_20;
  undefined *apuStack_50 [3];
  undefined *apuStack_38 [4];
  
  if (((param_1[2] != 0) && (cVar1 = *(char *)(param_1[2] + 0x11), cVar1 != '\0')) && (cVar1 != 'p')
     ) {
    puStackX_20 = &UNK_1807c90b8;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_50,&puStackX_20,param_3,param_4,0xfffffffffffffffe);
    apuStack_50[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_38,apuStack_50);
    apuStack_38[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_38,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_50);
  }
  FUN_180585980(param_1,param_3);
  *param_2 = *param_1;
  return param_2;
}

