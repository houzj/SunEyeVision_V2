
ushort * FUN_18064cea0(ushort *param_1,ushort *param_2,longlong *param_3)

{
  ushort uVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined4 *puVar6;
  ushort *puVar7;
  undefined1 *puVar8;
  ushort *puStackX_8;
  undefined1 uStack_148;
  undefined1 auStack_147 [15];
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined *puStack_128;
  undefined *apuStack_120 [3];
  undefined *apuStack_108 [4];
  undefined4 uStack_e8;
  undefined4 uStack_e4;
  undefined4 uStack_e0;
  undefined4 uStack_dc;
  undefined8 uStack_d8;
  undefined *apuStack_c8 [3];
  undefined8 uStack_b0;
  undefined *apuStack_a8 [4];
  undefined4 uStack_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  int iStack_7c;
  undefined4 uStack_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined8 uStack_68;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 uStack_38;
  
  uStack_b0 = 0xfffffffffffffffe;
  uVar1 = *param_1;
  puStackX_8 = param_1;
  if ((uVar1 == 0x7d) || (uVar1 == 0x3a)) {
    puVar2 = (undefined8 *)*param_3;
    uVar5 = puVar2[1];
    uVar3 = FUN_180585040(uVar5);
    FUN_180584bf0(uVar5,&uStack_78,uVar3);
    uStack_48 = uStack_78;
    uStack_44 = uStack_74;
    uStack_40 = uStack_70;
    uStack_3c = uStack_6c;
    uStack_38 = uStack_68;
    puVar8 = &uStack_148;
    puVar6 = &uStack_48;
    uVar5 = *puVar2;
  }
  else {
    if (9 < (ushort)(uVar1 - 0x30)) {
      if ((0x39 < (ushort)(uVar1 - 0x41)) ||
         (puVar7 = param_1,
         (0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) {
        uStack_138 = (ushort *)&UNK_1807c9fd8;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_108,&uStack_138);
        apuStack_108[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_a8,apuStack_108);
        apuStack_a8[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_a8,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_108);
        return puStackX_8;
      }
      while (puVar7 = puVar7 + 1, puVar7 != param_2) {
        uVar1 = *puVar7;
        if (((0x39 < (ushort)(uVar1 - 0x41)) ||
            ((0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) &&
           ((uVar1 < 0x30 || (0x39 < uVar1)))) break;
      }
      lVar4 = (longlong)puVar7 - (longlong)param_1 >> 1;
      uStack_138._0_4_ = SUB84(param_1,0);
      uStack_138._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_130._0_4_ = (undefined4)lVar4;
      uStack_130._4_4_ = (int)((longlong)puVar7 - (longlong)param_1 >> 0x21);
      uStack_88 = (undefined4)uStack_138;
      uStack_84 = uStack_138._4_4_;
      uStack_80 = (undefined4)uStack_130;
      iStack_7c = uStack_130._4_4_;
      uStack_138 = param_1;
      uStack_130 = lVar4;
      FUN_18064e210(*param_3,&uStack_88);
      return puVar7;
    }
    uVar3 = FUN_18064bd80(&puStackX_8);
    param_1 = puStackX_8;
    if ((puStackX_8 == param_2) || ((*puStackX_8 != 0x7d && (*puStackX_8 != 0x3a)))) {
      puStack_128 = &UNK_1807c9fd8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_120,&puStack_128);
      apuStack_120[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_c8,apuStack_120);
      apuStack_c8[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_c8,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_120);
      return puStackX_8;
    }
    puVar2 = (undefined8 *)*param_3;
    FUN_180585e00(puVar2[1]);
    FUN_180584bf0(puVar2[1],&uStack_60,uVar3);
    uStack_e8 = uStack_60;
    uStack_e4 = uStack_5c;
    uStack_e0 = uStack_58;
    uStack_dc = uStack_54;
    uStack_d8 = uStack_50;
    puVar8 = auStack_147;
    puVar6 = &uStack_e8;
    uVar5 = *puVar2;
  }
  FUN_18064f120(uVar5,puVar6,puVar8);
  return param_1;
}

