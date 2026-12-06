
uint FUN_18064bd80(undefined8 *param_1,ushort *param_2,undefined8 param_3)

{
  ushort *puVar1;
  uint uVar2;
  undefined *puStackX_8;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  if (*(short *)*param_1 == 0x30) {
    *param_1 = (short *)*param_1 + 1;
    uVar2 = 0;
  }
  else {
    uVar2 = 0;
    do {
      if (0xccccccc < uVar2) {
        uVar2 = 0x80000000;
        goto code_r0x00018064bdf3;
      }
      uVar2 = (uint)*(ushort *)*param_1 + (uVar2 * 5 + -0x18) * 2;
      puVar1 = (ushort *)*param_1 + 1;
      *param_1 = puVar1;
    } while ((puVar1 != param_2) && ((ushort)(*puVar1 - 0x30) < 10));
    if (0x7fffffff < uVar2) {
code_r0x00018064bdf3:
      puStackX_8 = &UNK_1807ca1b8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStackX_8,param_3,param_2,0xfffffffffffffffe);
      apuStack_40[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
      apuStack_28[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_40);
    }
  }
  return uVar2;
}

