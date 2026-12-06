
short * FUN_18064c260(short *param_1,short *param_2,undefined8 *param_3)

{
  undefined4 uVar1;
  short *psStackX_8;
  undefined8 *puStack_58;
  undefined *puStack_50;
  undefined8 uStack_48;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  uStack_48 = 0xfffffffffffffffe;
  psStackX_8 = param_1;
  if ((ushort)(*param_1 - 0x30U) < 10) {
    uVar1 = FUN_18064bd80(&psStackX_8,param_2);
    *(undefined4 *)*param_3 = uVar1;
  }
  else if (*param_1 == 0x7b) {
    psStackX_8 = param_1 + 1;
    if (((psStackX_8 == param_2) ||
        (puStack_58 = param_3, psStackX_8 = (short *)FUN_18064cea0(psStackX_8,param_2,&puStack_58),
        psStackX_8 == param_2)) || (*psStackX_8 != 0x7d)) {
      puStack_50 = &UNK_1807c9fd8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStack_50);
      apuStack_40[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
      apuStack_28[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_40);
    }
    else {
      psStackX_8 = psStackX_8 + 1;
    }
  }
  return psStackX_8;
}

