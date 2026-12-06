
longlong * FUN_180584bf0(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined *puStackX_10;
  undefined8 uVar2;
  undefined *apuStack_50 [3];
  undefined *apuStack_38 [3];
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  longlong lStack_10;
  
  uVar2 = 0xfffffffffffffffe;
  func_0x000180584cd0(param_1 + 0x20);
  if ((int)param_2[2] == 1) {
    lVar1 = *param_2;
    uStack_20 = *(undefined4 *)(lVar1 + 0x10);
    uStack_1c = *(undefined4 *)(lVar1 + 0x14);
    uStack_18 = *(undefined4 *)(lVar1 + 0x18);
    uStack_14 = *(undefined4 *)(lVar1 + 0x1c);
    lStack_10 = *(longlong *)(lVar1 + 0x20);
    *(undefined4 *)param_2 = uStack_20;
    *(undefined4 *)((longlong)param_2 + 4) = uStack_1c;
    *(undefined4 *)(param_2 + 1) = uStack_18;
    *(undefined4 *)((longlong)param_2 + 0xc) = uStack_14;
    param_2[2] = lStack_10;
  }
  if ((int)param_2[2] == 0) {
    puStackX_10 = &UNK_1807ca050;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_50,&puStackX_10,param_3,param_4,uVar2);
    apuStack_50[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_38,apuStack_50);
    apuStack_38[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_38,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_50);
  }
  return param_2;
}

