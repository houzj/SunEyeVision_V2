
char * FUN_180585350(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined4 uVar2;
  char *pcVar3;
  char *pcStackX_8;
  undefined *puStack_98;
  longlong *plStack_90;
  undefined *puStack_88;
  undefined *apuStack_80 [3];
  undefined *apuStack_68 [3];
  undefined8 uStack_50;
  undefined *apuStack_48 [3];
  undefined *apuStack_30 [3];
  
  uStack_50 = 0xfffffffffffffffe;
  if (*param_1 == '}') {
    return param_1;
  }
  pcVar3 = (char *)FUN_1805861e0();
  if (pcVar3 == param_2) {
    return pcVar3;
  }
  cVar1 = *pcVar3;
  if (cVar1 == ' ') {
    FUN_180585d60(param_3);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 1;
code_r0x0001805853d4:
    pcVar3 = pcVar3 + 1;
  }
  else {
    if (cVar1 == '+') {
      FUN_180585d60(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 3;
      goto code_r0x0001805853d4;
    }
    if (cVar1 == '-') {
      FUN_180585d60(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 4;
      goto code_r0x0001805853d4;
    }
  }
  if (pcVar3 == param_2) {
    return pcVar3;
  }
  if (*pcVar3 == '#') {
    FUN_180585cd0(param_3);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 8;
    pcVar3 = pcVar3 + 1;
    if (pcVar3 == param_2) {
      return pcVar3;
    }
  }
  if (*pcVar3 == '0') {
    FUN_180585cd0(param_3);
    *(undefined4 *)(*param_3 + 8) = 4;
    *(undefined2 *)(*param_3 + 4) = 0x30;
    pcVar3 = pcVar3 + 1;
    if (pcVar3 == param_2) {
      return pcVar3;
    }
  }
  pcVar3 = (char *)FUN_180586310(pcVar3,param_2,param_3);
  if (pcVar3 == param_2) {
    return pcVar3;
  }
  if (*pcVar3 == '.') {
    pcStackX_8 = pcVar3 + 1;
    if (pcStackX_8 == param_2) {
code_r0x000180585537:
      puStack_98 = &UNK_1807ca0b0;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_80,&puStack_98);
      apuStack_80[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_30,apuStack_80);
      apuStack_30[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_30,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_80);
      return pcStackX_8;
    }
    if ((int)*pcStackX_8 - 0x30U < 10) {
      uVar2 = FUN_180585ea0(&pcStackX_8,param_2);
      *(undefined4 *)(*param_3 + 0xc) = uVar2;
    }
    else {
      if (*pcStackX_8 != 0x7b) goto code_r0x000180585537;
      pcStackX_8 = pcVar3 + 2;
      if (((pcStackX_8 == param_2) ||
          (plStack_90 = param_3, pcStackX_8 = (char *)FUN_180586430(pcStackX_8,param_2,&plStack_90),
          pcStackX_8 == param_2)) ||
         (cVar1 = *pcStackX_8, pcStackX_8 = pcStackX_8 + 1, cVar1 != '}')) {
        puStack_88 = &UNK_1807c9fd8;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_68,&puStack_88);
        apuStack_68[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_48,apuStack_68);
        apuStack_48[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_48,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_68);
        return pcStackX_8;
      }
    }
    pcVar3 = pcStackX_8;
    FUN_1805858f0(param_3);
  }
  if ((pcVar3 != param_2) && (cVar1 = *pcVar3, cVar1 != '}')) {
    pcVar3 = pcVar3 + 1;
    *(char *)(*param_3 + 0x11) = cVar1;
  }
  return pcVar3;
}

