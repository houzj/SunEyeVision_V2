
char * FUN_180586430(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined4 *puVar4;
  char *pcVar5;
  undefined1 *puVar6;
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
    param_3 = (longlong *)*param_3;
    lVar3 = param_3[1];
    uVar2 = FUN_180585040(lVar3);
    FUN_180584bf0(lVar3,&uStack_78,uVar2);
    uStack_48 = uStack_78;
    uStack_44 = uStack_74;
    uStack_40 = uStack_70;
    uStack_3c = uStack_6c;
    uStack_38 = uStack_68;
    lVar3 = *param_3;
    puVar6 = &uStack_148;
    puVar4 = &uStack_48;
  }
  else {
    if (9 < (byte)(cVar1 - 0x30U)) {
      if ((0x39 < (byte)(cVar1 + 0xbfU)) ||
         (pcVar5 = param_1,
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
      while (pcVar5 = pcVar5 + 1, pcVar5 != param_2) {
        cVar1 = *pcVar5;
        if (((0x39 < (byte)(cVar1 + 0xbfU)) ||
            ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) &&
           ((cVar1 < '0' || ('9' < cVar1)))) break;
      }
      lStack_130 = (longlong)pcVar5 - (longlong)param_1;
      uStack_138._0_4_ = SUB84(param_1,0);
      uStack_138._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_88 = (undefined4)uStack_138;
      uStack_84 = uStack_138._4_4_;
      uStack_138 = param_1;
      lStack_80 = lStack_130;
      FUN_1805874c0(*param_3,&uStack_88);
      return pcVar5;
    }
    uVar2 = FUN_180585ea0(&pcStackX_8);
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
    param_3 = (longlong *)*param_3;
    FUN_180585e00(param_3[1]);
    FUN_180584bf0(param_3[1],&uStack_60,uVar2);
    uStack_e8 = uStack_60;
    uStack_e4 = uStack_5c;
    uStack_e0 = uStack_58;
    uStack_dc = uStack_54;
    uStack_d8 = uStack_50;
    lVar3 = *param_3;
    puVar6 = auStack_147;
    puVar4 = &uStack_e8;
  }
  FUN_180588270(lVar3 + 0xc,puVar4,puVar6);
  return param_1;
}

