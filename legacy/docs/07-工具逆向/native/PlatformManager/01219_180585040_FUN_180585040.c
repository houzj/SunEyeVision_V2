
int FUN_180585040(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined *apuStackX_10 [3];
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  iVar1 = *(int *)(param_1 + 0x10);
  if (iVar1 < 0) {
    apuStackX_10[0] = &UNK_1807ca070;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,apuStackX_10,param_3,param_4,0xfffffffffffffffe);
    apuStack_40[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
    apuStack_28[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_40);
    iVar1 = 0;
  }
  else {
    *(int *)(param_1 + 0x10) = iVar1 + 1;
  }
  return iVar1;
}

