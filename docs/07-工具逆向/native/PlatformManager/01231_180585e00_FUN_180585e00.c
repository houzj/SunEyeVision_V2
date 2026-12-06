
bool FUN_180585e00(longlong param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  bool bVar1;
  undefined *puStackX_8;
  undefined4 uStackX_10;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  bVar1 = *(int *)(param_1 + 0x10) < 1;
  if (bVar1) {
    *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
  }
  else {
    puStackX_8 = &UNK_1807ca178;
    uStackX_10 = param_2;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStackX_8,param_3,param_4,0xfffffffffffffffe);
    apuStack_40[0] = &UNK_1807c9090;
    uStackX_10 = CONCAT31(uStackX_10._1_3_,1);
    __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
    apuStack_28[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_40);
  }
  return bVar1;
}

