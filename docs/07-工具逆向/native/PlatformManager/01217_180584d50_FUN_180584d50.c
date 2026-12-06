
char * FUN_180584d50(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined4 uVar2;
  char *pcVar3;
  longlong lVar4;
  char *pcStackX_8;
  undefined8 uStack_f8;
  longlong lStack_f0;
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
  longlong lStack_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  cVar1 = *param_1;
  pcStackX_8 = param_1;
  if ((cVar1 == '}') || (cVar1 == ':')) {
    lVar4 = *param_3;
    uVar2 = FUN_180585040(lVar4);
    FUN_180584bf0(lVar4,&uStack_48,uVar2);
    uStack_b0 = uStack_48;
    uStack_ac = uStack_44;
    uStack_a8 = uStack_40;
    uStack_a4 = uStack_3c;
    uStack_a0 = uStack_38;
  }
  else {
    if (9 < (byte)(cVar1 - 0x30U)) {
      if ((0x39 < (byte)(cVar1 + 0xbfU)) ||
         (pcVar3 = param_1,
         (0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) {
        uStack_f8 = &UNK_1807c9fd8;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_c8,&uStack_f8);
        apuStack_c8[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_78,apuStack_c8);
        apuStack_78[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_78,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_c8);
        return pcStackX_8;
      }
      while (pcVar3 = pcVar3 + 1, pcVar3 != param_2) {
        cVar1 = *pcVar3;
        if (((0x39 < (byte)(cVar1 + 0xbfU)) ||
            ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) &&
           ((cVar1 < '0' || ('9' < cVar1)))) break;
      }
      lStack_f0 = (longlong)pcVar3 - (longlong)param_1;
      uStack_f8._0_4_ = SUB84(param_1,0);
      uStack_f8._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_58 = (undefined4)uStack_f8;
      uStack_54 = uStack_f8._4_4_;
      uStack_f8 = param_1;
      lStack_50 = lStack_f0;
      FUN_180585b60(*param_3,&uStack_58);
      return pcVar3;
    }
    uVar2 = FUN_180585ea0(&pcStackX_8);
    param_1 = pcStackX_8;
    if ((pcStackX_8 == param_2) || ((*pcStackX_8 != '}' && (*pcStackX_8 != ':')))) {
      puStack_e8 = &UNK_1807c9fd8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_e0,&puStack_e8);
      apuStack_e0[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_98,apuStack_e0);
      apuStack_98[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_98,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_e0);
      return pcStackX_8;
    }
    lVar4 = *param_3;
    FUN_180585e00(lVar4);
    FUN_180584bf0(lVar4,&uStack_b0,uVar2);
  }
  *(undefined4 *)(lVar4 + 0x48) = uStack_b0;
  *(undefined4 *)(lVar4 + 0x4c) = uStack_ac;
  *(undefined4 *)(lVar4 + 0x50) = uStack_a8;
  *(undefined4 *)(lVar4 + 0x54) = uStack_a4;
  *(undefined8 *)(lVar4 + 0x58) = uStack_a0;
  return param_1;
}

