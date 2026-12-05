
void FUN_18064f120(undefined4 *param_1)

{
  ulonglong uVar1;
  undefined *puStackX_20;
  undefined *apuStack_38 [3];
  undefined *apuStack_20 [3];
  
  uVar1 = FUN_18064fa10();
  if (0x7fffffff < uVar1) {
    puStackX_20 = &UNK_1807ca1b8;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_38,&puStackX_20);
    apuStack_38[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_20,apuStack_38);
    apuStack_20[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_20,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_38);
  }
  *param_1 = (int)uVar1;
  return;
}

