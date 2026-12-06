
char * FUN_180586df0(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined4 *puVar5;
  char *pcVar6;
  undefined1 *puVar7;
  char *pcStackX_8;
  undefined1 uStack_148;
  undefined1 auStack_147 [15];
  undefined8 uStack_138;
  longlong lStack_130;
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
  longlong lStack_80;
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
  cVar1 = *param_1;
  pcStackX_8 = param_1;
  if ((cVar1 == '}') || (cVar1 == ':')) {
    puVar2 = (undefined8 *)*param_3;
    uVar4 = puVar2[1];
    uVar3 = FUN_180585040(uVar4);
    FUN_180584bf0(uVar4,&uStack_78,uVar3);
    uStack_48 = uStack_78;
    uStack_44 = uStack_74;
    uStack_40 = uStack_70;
    uStack_3c = uStack_6c;
    uStack_38 = uStack_68;
    puVar7 = &uStack_148;
    puVar5 = &uStack_48;
    uVar4 = *puVar2;
  }
  else {
    if (9 < (byte)(cVar1 - 0x30U)) {
      if ((0x39 < (byte)(cVar1 + 0xbfU)) ||
         (pcVar6 = param_1,
         (0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) {
        uStack_138 = &UNK_1807c9fd8;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_108,&uStack_138);
        apuStack_108[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_a8,apuStack_108);
        apuStack_a8[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_a8,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_108);
        return pcStackX_8;
      }
      while (pcVar6 = pcVar6 + 1, pcVar6 != param_2) {
        cVar1 = *pcVar6;
        if (((0x39 < (byte)(cVar1 + 0xbfU)) ||
            ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) &&
           ((cVar1 < '0' || ('9' < cVar1)))) break;
      }
      lStack_130 = (longlong)pcVar6 - (longlong)param_1;
      uStack_138._0_4_ = SUB84(param_1,0);
      uStack_138._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_88 = (undefined4)uStack_138;
      uStack_84 = uStack_138._4_4_;
      uStack_138 = param_1;
      lStack_80 = lStack_130;
      FUN_1805884b0(*param_3,&uStack_88);
      return pcVar6;
    }
    uVar3 = FUN_180585ea0(&pcStackX_8);
    param_1 = pcStackX_8;
    if ((pcStackX_8 == param_2) || ((*pcStackX_8 != '}' && (*pcStackX_8 != ':')))) {
      puStack_128 = &UNK_1807c9fd8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_120,&puStack_128);
      apuStack_120[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_c8,apuStack_120);
      apuStack_c8[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_c8,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_120);
      return pcStackX_8;
    }
    puVar2 = (undefined8 *)*param_3;
    FUN_180585e00(puVar2[1]);
    FUN_180584bf0(puVar2[1],&uStack_60,uVar3);
    uStack_e8 = uStack_60;
    uStack_e4 = uStack_5c;
    uStack_e0 = uStack_58;
    uStack_dc = uStack_54;
    uStack_d8 = uStack_50;
    puVar7 = auStack_147;
    puVar5 = &uStack_e8;
    uVar4 = *puVar2;
  }
  FUN_180589090(uVar4,puVar5,puVar7);
  return param_1;
}

