
ushort * FUN_18064b370(ushort *param_1,ushort *param_2,longlong *param_3)

{
  char cVar1;
  ushort uVar2;
  undefined4 uVar3;
  ushort *puVar4;
  ushort *puStackX_8;
  undefined *puStack_98;
  longlong *plStack_90;
  undefined *puStack_88;
  undefined *apuStack_80 [3];
  undefined *apuStack_68 [3];
  undefined8 uStack_50;
  undefined *apuStack_48 [3];
  undefined *apuStack_30 [3];
  
  uStack_50 = 0xfffffffffffffffe;
  if (*param_1 == 0x7d) {
    return param_1;
  }
  puVar4 = (ushort *)FUN_18064c130();
  if (puVar4 == param_2) {
    return puVar4;
  }
  cVar1 = (char)*puVar4;
  if (cVar1 == ' ') {
    FUN_180585d60(param_3);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 1;
code_r0x00018064b3f5:
    puVar4 = puVar4 + 1;
  }
  else {
    if (cVar1 == '+') {
      FUN_180585d60(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 3;
      goto code_r0x00018064b3f5;
    }
    if (cVar1 == '-') {
      FUN_180585d60(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 4;
      goto code_r0x00018064b3f5;
    }
  }
  if (puVar4 == param_2) {
    return puVar4;
  }
  if (*puVar4 == 0x23) {
    FUN_180585cd0(param_3);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 8;
    puVar4 = puVar4 + 1;
    if (puVar4 == param_2) {
      return puVar4;
    }
  }
  if (*puVar4 == 0x30) {
    FUN_180585cd0(param_3);
    *(undefined4 *)(*param_3 + 8) = 4;
    *(undefined2 *)(*param_3 + 4) = 0x30;
    puVar4 = puVar4 + 1;
    if (puVar4 == param_2) {
      return puVar4;
    }
  }
  puVar4 = (ushort *)FUN_18064c260(puVar4,param_2,param_3);
  if (puVar4 == param_2) {
    return puVar4;
  }
  if (*puVar4 == 0x2e) {
    puStackX_8 = puVar4 + 1;
    if (puStackX_8 == param_2) {
code_r0x00018064b563:
      puStack_98 = &UNK_1807ca0b0;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_80,&puStack_98);
      apuStack_80[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_30,apuStack_80);
      apuStack_30[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_30,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_80);
      return puStackX_8;
    }
    if (*puStackX_8 - 0x30 < 10) {
      uVar3 = FUN_18064bd80(&puStackX_8,param_2);
      *(undefined4 *)(*param_3 + 0xc) = uVar3;
    }
    else {
      if (*puStackX_8 != 0x7b) goto code_r0x00018064b563;
      puStackX_8 = puVar4 + 2;
      if (((puStackX_8 == param_2) ||
          (plStack_90 = param_3,
          puStackX_8 = (ushort *)FUN_18064c380(puStackX_8,param_2,&plStack_90),
          puStackX_8 == param_2)) ||
         (uVar2 = *puStackX_8, puStackX_8 = puStackX_8 + 1, uVar2 != 0x7d)) {
        puStack_88 = &UNK_1807c9fd8;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_68,&puStack_88);
        apuStack_68[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_48,apuStack_68);
        apuStack_48[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_48,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_68);
        return puStackX_8;
      }
    }
    puVar4 = puStackX_8;
    FUN_1805858f0(param_3);
  }
  if ((puVar4 != param_2) && (uVar2 = *puVar4, uVar2 != 0x7d)) {
    puVar4 = puVar4 + 1;
    *(char *)(*param_3 + 0x11) = (char)uVar2;
  }
  return puVar4;
}

