
undefined8 *
FUN_1805855d0(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined *puStackX_20;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  if (((param_1[2] == 0) || (cVar1 = *(char *)(param_1[2] + 0x11), cVar1 == '\0')) || (cVar1 == 's')
     ) {
    FUN_180585a30(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  }
  else if (cVar1 == 'p') {
    FUN_180585980(param_1,param_3);
  }
  else {
    puStackX_20 = &UNK_1807c90b8;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStackX_20);
    apuStack_40[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
    apuStack_28[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_40);
  }
  *param_2 = *param_1;
  return param_2;
}

