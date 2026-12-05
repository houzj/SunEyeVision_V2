
void FUN_1805858f0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined *apuStackX_10 [3];
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  if ((*(int *)(param_1 + 0x10) - 1U < 7) || (*(int *)(param_1 + 0x10) == 0xc)) {
    apuStackX_10[0] = &UNK_1807ca0d0;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,apuStackX_10,param_3,param_4,0xfffffffffffffffe);
    apuStack_40[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
    apuStack_28[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_40);
  }
  return;
}

