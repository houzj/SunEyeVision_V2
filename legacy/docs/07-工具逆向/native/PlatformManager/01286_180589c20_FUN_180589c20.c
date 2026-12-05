
ulonglong FUN_180589c20(undefined8 param_1,ulonglong *param_2)

{
  uint uVar1;
  ulonglong uVar2;
  undefined *puStackX_10;
  undefined *apuStackX_18 [2];
  undefined *apuStack_78 [3];
  undefined *apuStack_60 [3];
  undefined8 uStack_48;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  uStack_48 = 0xfffffffffffffffe;
  uVar1 = (uint)param_2[2] - 2;
  if (uVar1 < 0xc) {
    switch((uint)param_2[2]) {
    case 2:
      uVar2 = FUN_18058a930((ulonglong)*(uint *)(&UNK_180589dc0 + (longlong)(int)uVar1 * 4) +
                            0x180000000,(uint)*param_2);
      break;
    case 3:
      uVar2 = (ulonglong)(uint)*param_2;
      break;
    case 4:
      uVar2 = FUN_18058a9d0((ulonglong)*(uint *)(&UNK_180589dc0 + (longlong)(int)uVar1 * 4) +
                            0x180000000,*param_2);
      break;
    case 5:
      uVar2 = *param_2;
      break;
    case 6:
      uVar2 = FUN_18058aa70();
      break;
    case 7:
      uVar2 = FUN_18058aa70();
      break;
    case 8:
      uVar2 = FUN_18058ab00();
      break;
    case 9:
      uVar2 = FUN_18058ab00();
      break;
    case 10:
      uVar2 = FUN_18058ab90();
      break;
    case 0xb:
      puStackX_10 = &UNK_1807ca288;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_60,&puStackX_10);
      apuStack_60[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_40,apuStack_60);
      apuStack_40[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_40,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_60);
      uVar2 = 0;
      break;
    case 0xc:
      uVar2 = FUN_18058ab90();
      break;
    case 0xd:
      apuStackX_18[0] = &UNK_1807ca288;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_78,apuStackX_18);
      apuStack_78[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_78);
      apuStack_28[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_78);
      uVar2 = 0;
    }
  }
  else {
    uVar2 = FUN_18058aa70();
  }
  return uVar2;
}

