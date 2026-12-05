
void FUN_180585d60(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  uint uVar1;
  undefined *apuStackX_10 [3];
  undefined8 uVar2;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  uVar2 = 0xfffffffffffffffe;
  FUN_180585cd0();
  uVar1 = *(uint *)(param_1 + 0x10);
  if ((uVar1 - 1 < 7) && ((7 < uVar1 || ((0x94U >> (uVar1 & 0x1f) & 1) == 0)))) {
    apuStackX_10[0] = &UNK_1807ca148;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,apuStackX_10,param_3,param_4,uVar2);
    apuStack_40[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
    apuStack_28[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_40);
  }
  return;
}

