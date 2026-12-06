
ushort * FUN_18064aae0(ushort *param_1,ushort *param_2,longlong *param_3)

{
  ushort uVar1;
  undefined4 uVar2;
  longlong lVar3;
  ushort *puVar4;
  ushort *puStackX_8;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined *puStack_e8;
  undefined *apuStack_e0 [3];
  undefined *apuStack_c8 [3];
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined8 uStack_a0;
  undefined *apuStack_98 [3];
  undefined8 uStack_80;
  undefined *apuStack_78 [4];
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  int iStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  uVar1 = *param_1;
  puStackX_8 = param_1;
  if ((uVar1 == 0x7d) || (uVar1 == 0x3a)) {
    lVar3 = *param_3;
    uVar2 = FUN_180585040(lVar3);
    FUN_180584bf0(lVar3,&uStack_48,uVar2);
    uStack_b0 = uStack_48;
    uStack_ac = uStack_44;
    uStack_a8 = uStack_40;
    uStack_a4 = uStack_3c;
    uStack_a0 = uStack_38;
  }
  else {
    if (9 < (ushort)(uVar1 - 0x30)) {
      if ((0x39 < (ushort)(uVar1 - 0x41)) ||
         (puVar4 = param_1,
         (0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) {
        uStack_f8 = (ushort *)&UNK_1807c9fd8;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_c8,&uStack_f8);
        apuStack_c8[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_78,apuStack_c8);
        apuStack_78[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_78,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_c8);
        return puStackX_8;
      }
      while (puVar4 = puVar4 + 1, puVar4 != param_2) {
        uVar1 = *puVar4;
        if (((0x39 < (ushort)(uVar1 - 0x41)) ||
            ((0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) &&
           ((uVar1 < 0x30 || (0x39 < uVar1)))) break;
      }
      lVar3 = (longlong)puVar4 - (longlong)param_1 >> 1;
      uStack_f8._0_4_ = SUB84(param_1,0);
      uStack_f8._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_f0._0_4_ = (undefined4)lVar3;
      uStack_f0._4_4_ = (int)((longlong)puVar4 - (longlong)param_1 >> 0x21);
      uStack_58 = (undefined4)uStack_f8;
      uStack_54 = uStack_f8._4_4_;
      uStack_50 = (undefined4)uStack_f0;
      iStack_4c = uStack_f0._4_4_;
      uStack_f8 = param_1;
      uStack_f0 = lVar3;
      FUN_18064bc30(*param_3,&uStack_58);
      return puVar4;
    }
    uVar2 = FUN_18064bd80(&puStackX_8);
    param_1 = puStackX_8;
    if ((puStackX_8 == param_2) || ((*puStackX_8 != 0x7d && (*puStackX_8 != 0x3a)))) {
      puStack_e8 = &UNK_1807c9fd8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_e0,&puStack_e8);
      apuStack_e0[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_98,apuStack_e0);
      apuStack_98[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_98,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_e0);
      return puStackX_8;
    }
    lVar3 = *param_3;
    FUN_180585e00(lVar3);
    FUN_180584bf0(lVar3,&uStack_b0,uVar2);
  }
  *(undefined4 *)(lVar3 + 0x48) = uStack_b0;
  *(undefined4 *)(lVar3 + 0x4c) = uStack_ac;
  *(undefined4 *)(lVar3 + 0x50) = uStack_a8;
  *(undefined4 *)(lVar3 + 0x54) = uStack_a4;
  *(undefined8 *)(lVar3 + 0x58) = uStack_a0;
  return param_1;
}

