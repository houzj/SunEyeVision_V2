
void FUN_18064d4e0(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStackX_10 [8];
  undefined *apuStackX_18 [2];
  undefined *apuStack_c8 [3];
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  int iStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined *apuStack_78 [3];
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  
  uStack_98 = 0xfffffffffffffffe;
  uVar2 = *param_2;
  uVar3 = param_2[1];
  lVar1 = param_1[1];
  uStack_60 = *(undefined4 *)(lVar1 + 0x20);
  uStack_5c = *(undefined4 *)(lVar1 + 0x24);
  uStack_58 = *(undefined4 *)(lVar1 + 0x28);
  uStack_54 = *(undefined4 *)(lVar1 + 0x2c);
  FUN_180587150(lVar1 + 0x38,&uStack_60);
  uStack_88 = uVar2;
  uStack_80 = uVar3;
  FUN_18064c670(lVar1 + 0x38,&uStack_b0,&uStack_88);
  if (iStack_a0 == 0) {
    apuStackX_18[0] = &UNK_1807ca1f0;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_c8,apuStackX_18);
    apuStack_c8[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_78,apuStack_c8);
    apuStack_78[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_78,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_c8);
  }
  uStack_48 = uStack_b0;
  uStack_44 = uStack_ac;
  uStack_40 = uStack_a8;
  uStack_3c = uStack_a4;
  FUN_18064dfb0(*param_1 + 0xc,&uStack_48,auStackX_10);
  return;
}

