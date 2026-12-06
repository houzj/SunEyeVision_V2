
longlong FUN_18058a930(undefined8 param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  undefined *puStackX_8;
  undefined1 uStackX_10;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  if (param_2 < 0) {
    puStackX_8 = &UNK_1807ca278;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStackX_8,param_3,param_4,0xfffffffffffffffe);
    apuStack_40[0] = &UNK_1807c9090;
    uStackX_10 = 1;
    __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
    apuStack_28[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_40);
  }
  return (longlong)param_2;
}

