
void FUN_18064bc30(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined *puStackX_10;
  undefined8 uStack_88;
  undefined8 uStack_80;
  int iStack_78;
  undefined4 uStack_74;
  undefined *apuStack_70 [3];
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined *apuStack_30 [5];
  
  uStack_48 = 0xfffffffffffffffe;
  uVar1 = *param_2;
  uVar2 = param_2[1];
  uStack_40 = *(undefined4 *)(param_1 + 0x20);
  uStack_3c = *(undefined4 *)(param_1 + 0x24);
  uStack_38 = *(undefined4 *)(param_1 + 0x28);
  uStack_34 = *(undefined4 *)(param_1 + 0x2c);
  FUN_180587150(param_1 + 0x38,&uStack_40);
  uStack_58 = uVar1;
  uStack_50 = uVar2;
  FUN_18064c670(param_1 + 0x38,&uStack_88,&uStack_58);
  if (iStack_78 == 0) {
    puStackX_10 = &UNK_1807ca1f0;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_70,&puStackX_10);
    apuStack_70[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_30,apuStack_70);
    apuStack_30[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_30,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_70);
  }
  *(undefined8 *)(param_1 + 0x48) = uStack_88;
  *(undefined8 *)(param_1 + 0x50) = uStack_80;
  *(ulonglong *)(param_1 + 0x58) = CONCAT44(uStack_74,iStack_78);
  return;
}

